using Serilog;

namespace AthleteHousing.Reports;

public abstract class Report(ILogger log)
{
    protected void SaveReport(string path, object parameters, Action<Stream> build)
    {
        string name = GetType().Name;
        log.Information("Формирование {Report} с параметрами {@Parameters}", name, parameters);
        try
        {
            // До завершения сборки документа старый файл пользователя остаётся нетронутым.
            using var buffer = new MemoryStream();
            build(buffer);
            File.WriteAllBytes(path, buffer.ToArray());
            log.Information("Отчёт {Report} сохранён, размер {Size} байт", name, buffer.Length);
        }
        catch (Exception ex)
        {
            log.Error(ex, "Ошибка формирования {Report} с параметрами {@Parameters}", name, parameters);
            throw;
        }
    }
}
