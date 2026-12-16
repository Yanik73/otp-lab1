namespace AthleteHousing.WinForms.Forms;

internal abstract class EditorForm : Form
{
    private readonly TableLayoutPanel _fields = new()
    {
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        ColumnCount = 2,
        Margin = Padding.Empty
    };

    protected EditorForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        _fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 295));

        var save = new Button { Text = "Сохранить", AutoSize = true };
        save.Click += (_, _) => SaveAndClose();
        var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
        AcceptButton = save;
        CancelButton = cancel;

        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 12, 0, 0)
        };
        buttons.Controls.AddRange([cancel, save]);

        var layout = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(18)
        };
        layout.Controls.Add(_fields, 0, 0);
        layout.Controls.Add(buttons, 0, 1);
        Controls.Add(layout);
    }

    protected void AddField(string text, Control input)
    {
        int row = _fields.RowCount++;
        _fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TabIndex = row * 2
        };
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.AccessibleName = text;
        input.TabIndex = row * 2 + 1;
        input.Margin = new Padding(3, 5, 3, 5);
        _fields.Controls.Add(label, 0, row);
        _fields.Controls.Add(input, 1, row);
    }

    protected virtual bool ConfirmSave() => true;
    protected abstract void Save();

    private void SaveAndClose()
    {
        try
        {
            if (!ConfirmSave())
                return;
            Save();
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            MessageBox.Show(this, ex.Message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    protected static DateTimePicker DatePicker(DateTime date) => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy",
        Value = date
    };
}
