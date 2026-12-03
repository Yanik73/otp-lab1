using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;

namespace AthleteHousing.WinForms.Forms;

internal abstract class NameEditorForm<T> : EditorForm where T : class
{
    private readonly ICatalogRepository<T> _repository;
    private readonly Func<string, Guid?, T> _create;
    private readonly TextBox _recordName = new();
    private Guid? _editingId;

    protected NameEditorForm(string title, ICatalogRepository<T> repository, Func<string, Guid?, T> create)
        : base(title)
    {
        _repository = repository;
        _create = create;
        AddField("Название", _recordName);
    }

    public void Edit(string title, Guid id, string name)
    {
        Text = title;
        _editingId = id;
        _recordName.Text = name;
    }

    protected override void Save()
    {
        var item = _create(_recordName.Text, _editingId);
        if (_editingId.HasValue)
            _repository.Update(item);
        else
            _repository.Add(item);
    }
}

internal sealed class SportTypeEditorForm(ISportTypeRepository repository)
    : NameEditorForm<SportType>("Добавление вида спорта", repository, SportType.CreateEntity)
{
}

internal sealed class HotelTypeEditorForm(IHotelTypeRepository repository)
    : NameEditorForm<HotelType>("Добавление типа гостиницы", repository, HotelType.CreateEntity)
{
}

internal sealed class SportTypeListForm : CatalogListForm<SportType, SportTypeEditorForm>
{
    public SportTypeListForm(ISportTypeRepository repository, Func<SportTypeEditorForm> editor)
        : base("Виды спорта", repository, editor)
    {
        AddColumn(nameof(SportType.Name), "Название", 100);
    }

    protected override Guid GetId(SportType type) => type.Id;

    protected override void PrepareEditor(SportTypeEditorForm editor, SportType? type)
    {
        if (type is not null)
            editor.Edit("Редактирование вида спорта", type.Id, type.Name);
    }

    protected override void FillRows(IReadOnlyList<SportType> items)
    {
        foreach (var type in items)
            AddRow(type, type.Name);
    }
}

internal sealed class HotelTypeListForm : CatalogListForm<HotelType, HotelTypeEditorForm>
{
    public HotelTypeListForm(IHotelTypeRepository repository, Func<HotelTypeEditorForm> editor)
        : base("Типы гостиниц", repository, editor)
    {
        AddColumn(nameof(HotelType.Name), "Название", 100);
    }

    protected override Guid GetId(HotelType type) => type.Id;

    protected override void PrepareEditor(HotelTypeEditorForm editor, HotelType? type)
    {
        if (type is not null)
            editor.Edit("Редактирование типа гостиницы", type.Id, type.Name);
    }

    protected override void FillRows(IReadOnlyList<HotelType> items)
    {
        foreach (var type in items)
            AddRow(type, type.Name);
    }
}
