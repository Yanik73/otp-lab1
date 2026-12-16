namespace AthleteHousing.WinForms.Forms;

internal sealed class MainForm : Form
{
    public MainForm(Func<AthleteListForm> athletes, Func<SportTypeListForm> sports,
        Func<HotelListForm> hotels, Func<PlacementListForm> placements,
        Func<CatalogReportForm> catalogReport, Func<MovementReportForm> movements,
        Func<OccupancyReportForm> occupancy)
    {
        Text = "Учёт размещений спортсменов";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(840, 480);
        MinimumSize = new Size(580, 340);
        Font = new Font("Segoe UI", 10);

        var catalogs = new ToolStripMenuItem("Справочники");
        catalogs.DropDownItems.Add("Спортсмены", null, (_, _) => Open(athletes));
        catalogs.DropDownItems.Add("Виды спорта", null, (_, _) => Open(sports));
        catalogs.DropDownItems.Add("Гостиницы", null, (_, _) => Open(hotels));

        var operations = new ToolStripMenuItem("Операции");
        operations.DropDownItems.Add("Размещения", null, (_, _) => Open(placements));

        var reports = new ToolStripMenuItem("Отчёты");
        reports.DropDownItems.Add("Справочники в Word…", null, (_, _) => Open(catalogReport));
        reports.DropDownItems.Add("Заезды и выезды в Excel…", null, (_, _) => Open(movements));
        reports.DropDownItems.Add("Проживание на дату в PDF…", null, (_, _) => Open(occupancy));

        var menu = new MenuStrip();
        menu.Items.AddRange([catalogs, operations, reports]);
        MainMenuStrip = menu;

        var title = new Label
        {
            Text = "Учёт размещений спортсменов",
            Font = new Font(Font, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };
        Controls.Add(title);
        Controls.Add(menu);
    }

    private void Open<T>(Func<T> factory) where T : Form
    {
        using var dialog = factory();
        dialog.ShowDialog(this);
    }
}
