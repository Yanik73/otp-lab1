using AthleteHousing.Core.Repositories;
using AthleteHousing.Core.Repositories.Implementations;
using AthleteHousing.Core.Services;
using AthleteHousing.Data;
using AthleteHousing.Data.Repositories;
using AthleteHousing.Reports;
using AthleteHousing.WinForms.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Serilog;
using Unity;

namespace AthleteHousing.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Local.json", optional: true)
            .Build();
        using var logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();

        bool useStubs = args.Contains("--stubs");
        string connectionString = Environment.GetEnvironmentVariable(DataContext.ConnectionStringVariable)
            ?? config.GetConnectionString("AthleteHousing") ?? DataContext.DefaultConnectionString;
        using var container = CreateContainer(useStubs, connectionString, logger);

        if (!useStubs)
        {
            try
            {
                using var db = container.Resolve<DataContext>();
                db.Database.Migrate();
            }
            catch (Exception ex)
            {
                logger.Error("Миграция базы не выполнена; тип ошибки {ErrorType}; SQLSTATE {SqlState}",
                    ex.GetType().Name, (ex as PostgresException)?.SqlState);
                MessageBox.Show("Не удалось подготовить базу PostgreSQL. Проверьте запуск сервера, " +
                    "строку подключения и права пользователя. Настройка описана в README.md.",
                    "Подключение к базе", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            logger.Error("Ошибка интерфейса; тип ошибки {ErrorType}", e.Exception.GetType().Name);
            string message = e.Exception is InvalidOperationException
                ? e.Exception.Message
                : "Операция завершилась ошибкой. См. журнал приложения.";
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        using var main = container.Resolve<MainForm>();
        Application.Run(main);
    }

    private static IUnityContainer CreateContainer(bool useStubs, string connectionString, ILogger logger)
    {
        var container = new UnityContainer();
        container.RegisterInstance(logger);
        if (useStubs)
        {
            container.RegisterType<IAthleteRepository, AthleteRepositoryStub>();
            container.RegisterType<ISportTypeRepository, SportTypeRepositoryStub>();
            container.RegisterType<IHotelRepository, HotelRepositoryStub>();
            container.RegisterType<IHotelTypeRepository, HotelTypeRepositoryStub>();
            container.RegisterType<IRoomRepository, RoomRepositoryStub>();
            container.RegisterType<IPlacementRepository, PlacementRepositoryStub>();
            container.RegisterType<IMovementRepository, MovementRepositoryStub>();
        }
        else
        {
            container.RegisterFactory<DataContext>(_ => new DataContext(connectionString));
            container.RegisterFactory<Func<DataContext>>(scope => new Func<DataContext>(() => scope.Resolve<DataContext>()));
            container.RegisterType<IAthleteRepository, AthleteRepository>();
            container.RegisterType<ISportTypeRepository, SportTypeRepository>();
            container.RegisterType<IHotelRepository, HotelRepository>();
            container.RegisterType<IHotelTypeRepository, HotelTypeRepository>();
            container.RegisterType<IRoomRepository, RoomRepository>();
            container.RegisterType<IPlacementRepository, PlacementRepository>();
            container.RegisterType<IMovementRepository, MovementRepository>();
        }

        container.RegisterType<HotelOccupancy>();
        container.RegisterType<CatalogReport>();
        container.RegisterType<MovementReport>();
        container.RegisterType<OccupancyReport>();
        container.RegisterType<MainForm>();
        RegisterForm<CatalogReportForm>(container);
        RegisterForm<MovementReportForm>(container);
        RegisterForm<OccupancyReportForm>(container);
        RegisterForm<AthleteListForm>(container);
        RegisterForm<SportTypeListForm>(container);
        RegisterForm<HotelListForm>(container);
        RegisterForm<HotelTypeListForm>(container);
        RegisterForm<RoomListForm>(container);
        RegisterForm<PlacementListForm>(container);
        RegisterForm<AthleteEditorForm>(container);
        RegisterForm<SportTypeEditorForm>(container);
        RegisterForm<HotelEditorForm>(container);
        RegisterForm<HotelTypeEditorForm>(container);
        RegisterForm<RoomEditorForm>(container);
        RegisterForm<PlacementEditorForm>(container);
        return container;
    }

    private static void RegisterForm<T>(IUnityContainer container) where T : Form
    {
        container.RegisterType<T>();
        container.RegisterFactory<Func<T>>(scope => new Func<T>(() => scope.Resolve<T>()));
    }
}
