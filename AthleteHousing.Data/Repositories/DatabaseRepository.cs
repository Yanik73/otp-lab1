using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Serilog;

namespace AthleteHousing.Data.Repositories;

public abstract class DatabaseRepository(Func<DataContext> createContext, ILogger log)
{
    protected ILogger Log { get; } = log.ForContext("Repository", "PostgreSQL");

    protected TResult Read<TResult>(string operation, Func<DataContext, TResult> query, Guid? id = null)
    {
        try
        {
            using var context = createContext();
            Log.Information("Выполняется {Operation}; идентификатор {RecordId}", operation, id);
            var result = query(context);
            Log.Information("Выполнено {Operation}; идентификатор {RecordId}", operation, id);
            return result;
        }
        catch (NpgsqlException ex)
        {
            throw TranslateDatabaseError(ex, operation, id);
        }
        catch (TimeoutException ex)
        {
            throw TranslateDatabaseError(ex, operation, id);
        }
    }

    protected void Write(string operation, Guid id, Action<DataContext> change)
    {
        try
        {
            using var context = createContext();
            Log.Information("Начата {Operation}; идентификатор {RecordId}", operation, id);
            using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
            change(context);
            int affected = context.SaveChanges();
            transaction.Commit();
            Log.Information("Завершена {Operation}; идентификатор {RecordId}; изменено {Affected}",
                operation, id, affected);
        }
        catch (InvalidOperationException ex)
        {
            Log.Warning("Отменена {Operation}; идентификатор {RecordId}; причина: {Reason}",
                operation, id, ex.Message);
            throw;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            Log.Warning("Конфликт данных при {Operation}; идентификатор {RecordId}", operation, id);
            throw new InvalidOperationException("Запись изменилась. Обновите список и повторите действие.", ex);
        }
        catch (DbUpdateException ex)
        {
            throw TranslateDatabaseError(ex, operation, id);
        }
        catch (NpgsqlException ex)
        {
            throw TranslateDatabaseError(ex, operation, id);
        }
        catch (TimeoutException ex)
        {
            throw TranslateDatabaseError(ex, operation, id);
        }
    }

    private InvalidOperationException TranslateDatabaseError(Exception error, string operation, Guid? id)
    {
        var pg = error as PostgresException ?? error.InnerException as PostgresException;
        Log.Warning("Ошибка при {Operation}; идентификатор {RecordId}; тип {ErrorType}; SQLSTATE {SqlState}",
            operation, id, error.GetType().Name, pg?.SqlState);

        string message = pg?.SqlState switch
        {
            PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.DeadlockDetected =>
                "Данные одновременно изменились в другом окне или приложении. Повторите действие.",
            PostgresErrorCodes.ForeignKeyViolation =>
                "Запись используется в других данных или связанная запись уже удалена.",
            PostgresErrorCodes.UniqueViolation => "Запись с такими данными уже существует.",
            PostgresErrorCodes.CheckViolation => "Значения не прошли проверку базы данных.",
            _ => "Операция в PostgreSQL завершилась ошибкой. Проверьте подключение и журнал приложения."
        };
        return new InvalidOperationException(message, error);
    }
}
