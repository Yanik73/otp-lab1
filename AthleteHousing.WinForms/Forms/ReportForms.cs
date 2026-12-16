using AthleteHousing.Reports;

namespace AthleteHousing.WinForms.Forms;

internal abstract class ReportForm(string title, string fileName, string extension) : EditorForm(title)
{
    private string _path = string.Empty;

    protected virtual void ValidateParameters() { }
    protected abstract void Generate(string path);

    protected override bool ConfirmSave()
    {
        ValidateParameters();
        using var dialog = new SaveFileDialog
        {
            Title = Text,
            FileName = $"{fileName}.{extension}",
            DefaultExt = extension,
            Filter = $"{fileName} (*.{extension})|*.{extension}",
            AddExtension = true,
            OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return false;
        if (!Path.GetExtension(dialog.FileName).Equals("." + extension, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Выберите файл с расширением .{extension}.");
        _path = dialog.FileName;
        return true;
    }

    protected override void Save()
    {
        try
        {
            UseWaitCursor = true;
            Generate(_path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Не удалось записать отчёт. Закройте открытый файл " +
                "или выберите другую папку.", ex);
        }
        catch (Exception ex) when (ex is not (ArgumentException or InvalidOperationException))
        {
            throw new InvalidOperationException("Не удалось сформировать отчёт. Подробности в журнале приложения.", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
        MessageBox.Show(this, $"Отчёт сохранён в файл «{_path}».", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}

internal sealed class CatalogReportForm : ReportForm
{
    private readonly CatalogReport _report;
    private readonly Dictionary<Catalog, CheckBox> _options = new();

    public CatalogReportForm(CatalogReport report) : base("Справочники в Word", "Справочники", "docx")
    {
        _report = report;
        AddOption(Catalog.Sports, "Виды спорта");
        AddOption(Catalog.Athletes, "Спортсмены");
        AddOption(Catalog.HotelTypes, "Типы гостиниц");
        AddOption(Catalog.Hotels, "Гостиницы");
        AddOption(Catalog.Rooms, "Номера");
    }

    private void AddOption(Catalog catalog, string label)
    {
        var option = new CheckBox { Checked = true, AutoSize = true };
        _options.Add(catalog, option);
        AddField(label, option);
    }

    protected override void ValidateParameters()
    {
        if (!_options.Values.Any(option => option.Checked))
            throw new ArgumentException("Выберите хотя бы один справочник.");
    }

    protected override void Generate(string path) =>
        _report.Save(path, _options.Where(pair => pair.Value.Checked).Select(pair => pair.Key).ToArray());
}

internal sealed class MovementReportForm : ReportForm
{
    private readonly MovementReport _report;
    private readonly DateTimePicker _start = DatePicker(DateTime.Today.AddDays(-6));
    private readonly DateTimePicker _end = DatePicker(DateTime.Today);

    public MovementReportForm(MovementReport report)
        : base("Заезды и выезды в Excel", "Заезды и выезды", "xlsx")
    {
        _report = report;
        AddField("С даты", _start);
        AddField("По дату включ.", _end);
    }

    protected override void ValidateParameters()
    {
        if (_start.Value.Date > _end.Value.Date)
            throw new ArgumentException("Начало периода не может быть позже его окончания.");
    }

    protected override void Generate(string path) =>
        _report.Save(path, DateOnly.FromDateTime(_start.Value), DateOnly.FromDateTime(_end.Value));
}

internal sealed class OccupancyReportForm : ReportForm
{
    private readonly OccupancyReport _report;
    private readonly DateTimePicker _date = DatePicker(DateTime.Today);

    public OccupancyReportForm(OccupancyReport report)
        : base("Проживание на дату в PDF", "Проживание спортсменов", "pdf")
    {
        _report = report;
        AddField("На дату", _date);
    }

    protected override void Generate(string path) => _report.Save(path, DateOnly.FromDateTime(_date.Value));
}
