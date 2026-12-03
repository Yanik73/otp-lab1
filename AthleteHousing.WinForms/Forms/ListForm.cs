using AthleteHousing.Core.Repositories;

namespace AthleteHousing.WinForms.Forms;

internal abstract class ListForm : Form
{
    protected readonly DataGridView Grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        MultiSelect = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = SystemColors.Window
    };

    protected readonly FlowLayoutPanel Toolbar = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = true,
        WrapContents = true,
        Margin = new Padding(0, 0, 0, 10)
    };

    protected ListForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(920, 480);
        MinimumSize = new Size(690, 350);
        ShowInTaskbar = false;
        Grid.AccessibleName = title;
        Grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14),
            Dock = DockStyle.Fill
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(Toolbar, 0, 0);
        layout.Controls.Add(Grid, 0, 1);
        Controls.Add(layout);

        Shown += (_, _) => Reload();
    }

    protected void AddColumn(string key, string caption, float width, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = key,
            HeaderText = caption,
            FillWeight = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format is not null)
            column.DefaultCellStyle.Format = format;
        Grid.Columns.Add(column);
    }

    protected Button AddButton(string caption, Action action)
    {
        var button = new Button { Text = caption, AutoSize = true };
        button.Click += (_, _) => action();
        Toolbar.Controls.Add(button);
        return button;
    }

    protected abstract void Reload();
}

internal abstract class CatalogListForm<T, TEditor> : ListForm
    where T : class
    where TEditor : EditorForm
{
    private readonly ICatalogRepository<T> _repository;
    private readonly Func<TEditor> _editorFactory;
    private readonly Button _editButton;
    private readonly Button _deleteButton;

    protected CatalogListForm(string title, ICatalogRepository<T> repository, Func<TEditor> editorFactory)
        : base(title)
    {
        _repository = repository;
        _editorFactory = editorFactory;
        AddButton("Добавить", () => OpenEditor(null));
        _editButton = AddButton("Редактировать", EditSelected);
        _deleteButton = AddButton("Удалить", DeleteSelected);
        Grid.SelectionChanged += (_, _) => SetSelectionActions();
        Grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                EditSelected();
        };
        SetSelectionActions();
    }

    private Guid? SelectedId => Grid.SelectedRows.Count == 1
        ? Grid.SelectedRows[0].Tag as Guid?
        : null;

    protected event EventHandler? SelectionUpdated;

    protected T? SelectedItem => SelectedId is Guid id ? _repository.Get(id) : null;

    protected virtual IReadOnlyList<T> GetItems() => _repository.GetAll();

    protected abstract Guid GetId(T item);
    protected abstract void PrepareEditor(TEditor editor, T? item);
    protected virtual bool CanAdd() => true;
    protected abstract void FillRows(IReadOnlyList<T> items);

    protected void AddRow(T item, params object[] values)
    {
        int rowIndex = Grid.Rows.Add(values);
        Grid.Rows[rowIndex].Tag = GetId(item);
    }

    protected override void Reload()
    {
        Guid? selectedId = SelectedId;
        Grid.Rows.Clear();
        FillRows(GetItems());

        var selectedRow = Grid.Rows.Cast<DataGridViewRow>()
            .FirstOrDefault(row => row.Tag as Guid? == selectedId);
        if (selectedRow is null && Grid.Rows.Count > 0)
            selectedRow = Grid.Rows[0];
        if (selectedRow is not null)
        {
            Grid.CurrentCell = selectedRow.Cells[0];
            selectedRow.Selected = true;
        }

        SetSelectionActions();
    }

    private void SetSelectionActions()
    {
        _editButton.Enabled = SelectedId.HasValue;
        _deleteButton.Enabled = SelectedId.HasValue;
        SelectionUpdated?.Invoke(this, EventArgs.Empty);
    }

    private void OpenEditor(T? item)
    {
        if (item is null && !CanAdd())
            return;

        using var editor = _editorFactory();
        PrepareEditor(editor, item);
        if (editor.ShowDialog(this) == DialogResult.OK)
            Reload();
    }

    private void EditSelected()
    {
        if (SelectedId is Guid id && _repository.Get(id) is T item)
            OpenEditor(item);
    }

    private void DeleteSelected()
    {
        if (SelectedId is not Guid id ||
            MessageBox.Show(this, "Удалить выбранную запись?", "Удаление записи",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
            != DialogResult.Yes)
            return;

        try
        {
            _repository.Delete(id);
            Reload();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message, "Удаление записи", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
