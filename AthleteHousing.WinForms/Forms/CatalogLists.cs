using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Entities.Enums;
using AthleteHousing.Core.Repositories;
using AthleteHousing.Core.Services;

namespace AthleteHousing.WinForms.Forms;

internal sealed class AthleteListForm : CatalogListForm<Athlete, AthleteEditorForm>
{
    private readonly ISportTypeRepository _sports;

    public AthleteListForm(IAthleteRepository repository, ISportTypeRepository sports, Func<AthleteEditorForm> editor)
        : base("Спортсмены", repository, editor)
    {
        _sports = sports;
        AddColumn(nameof(Athlete.FullName), "ФИО", 45);
        AddColumn(nameof(Athlete.SportTypeId), "Вид спорта", 28);
        AddColumn(nameof(Athlete.Classification), "Классификация", 27);
    }

    protected override Guid GetId(Athlete athlete) => athlete.Id;

    protected override void PrepareEditor(AthleteEditorForm editor, Athlete? athlete)
    {
        if (athlete is not null)
            editor.Edit(athlete);
    }

    protected override void FillRows(IReadOnlyList<Athlete> items)
    {
        var sportNames = _sports.GetAll().ToDictionary(s => s.Id, s => s.Name);
        foreach (var athlete in items)
            AddRow(athlete, athlete.FullName, sportNames[athlete.SportTypeId], athlete.Classification);
    }
}

internal sealed class HotelListForm : CatalogListForm<Hotel, HotelEditorForm>
{
    private readonly IHotelTypeRepository _types;
    private readonly HotelOccupancy _occupancy;
    private readonly Func<RoomListForm> _rooms;
    private readonly Func<HotelTypeListForm> _typeList;
    private readonly DateTimePicker _date = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy",
        Width = 112,
        AccessibleName = "Дата расчёта",
        Margin = new Padding(3, 5, 3, 3)
    };

    public HotelListForm(IHotelRepository repository, IHotelTypeRepository types, HotelOccupancy occupancy,
        Func<HotelEditorForm> editor, Func<RoomListForm> rooms, Func<HotelTypeListForm> typeList)
        : base("Гостиницы", repository, editor)
    {
        _types = types;
        _occupancy = occupancy;
        _rooms = rooms;
        _typeList = typeList;
        AddColumn(nameof(Hotel.Name), "Название", 23);
        AddColumn(nameof(Hotel.HotelTypeId), "Тип гостиницы", 16);
        AddColumn("Total", "Всего мест", 11);
        AddColumn("Occupied", "Размещено спортсменов", 15);
        AddColumn("Free", "Свободно мест", 11);
        AddColumn("RoomTypes", "Типы номеров", 24);

        var roomButton = AddButton("Номера", OpenRooms);
        roomButton.Enabled = false;
        SelectionUpdated += (_, _) => roomButton.Enabled = SelectedItem is not null;
        AddButton("Типы гостиниц", OpenHotelTypes);
        Toolbar.Controls.Add(new Label
        {
            Text = "Дата расчёта",
            AutoSize = true,
            Margin = new Padding(16, 8, 3, 0)
        });
        _date.ValueChanged += (_, _) => Reload();
        Toolbar.Controls.Add(_date);
    }

    protected override Guid GetId(Hotel hotel) => hotel.Id;

    protected override void PrepareEditor(HotelEditorForm editor, Hotel? hotel)
    {
        if (hotel is not null)
            editor.Edit(hotel);
    }

    protected override bool CanAdd()
    {
        if (_types.GetAll().Count > 0)
            return true;
        MessageBox.Show(this, "Сначала добавьте запись в разделе «Типы гостиниц».",
            "Добавление гостиницы", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    protected override void FillRows(IReadOnlyList<Hotel> items)
    {
        var counts = _occupancy.CountByHotel(DateOnly.FromDateTime(_date.Value));
        var typeNames = _types.GetAll().ToDictionary(t => t.Id, t => t.Name);
        foreach (var hotel in items)
        {
            var summary = counts.GetValueOrDefault(hotel.Id);
            var flags = summary?.Types ?? RoomTypes.None;
            var roomTypes = RoomTypeOption.All.Where(o => flags.HasFlag(o.Flag)).Select(o => o.Label);
            AddRow(hotel, hotel.Name, typeNames[hotel.HotelTypeId], summary?.TotalPlaces ?? 0,
                summary?.OccupiedPlaces ?? 0, summary?.FreePlaces ?? 0, string.Join(", ", roomTypes));
        }
    }

    private void OpenRooms()
    {
        if (SelectedItem is not Hotel hotel)
            return;
        using var dialog = _rooms();
        dialog.ForHotel(hotel);
        dialog.ShowDialog(this);
        Reload();
    }

    private void OpenHotelTypes()
    {
        using var dialog = _typeList();
        dialog.ShowDialog(this);
        Reload();
    }
}

internal sealed class RoomListForm : CatalogListForm<Room, RoomEditorForm>
{
    private readonly IRoomRepository _repository;
    private Hotel? _hotel;

    public RoomListForm(IRoomRepository repository, Func<RoomEditorForm> editor)
        : base("Номера", repository, editor)
    {
        _repository = repository;
        AddColumn(nameof(Room.Number), "Номер комнаты", 45);
        AddColumn(nameof(Room.Type), "Тип номера", 35);
        AddColumn(nameof(Room.Capacity), "Число мест", 20);
    }

    public void ForHotel(Hotel hotel)
    {
        _hotel = hotel;
        Text = $"Номера — {hotel.Name}";
    }

    private Hotel CurrentHotel => _hotel ?? throw new InvalidOperationException("Гостиница не выбрана.");

    protected override IReadOnlyList<Room> GetItems() => _repository.GetByHotel(CurrentHotel.Id);
    protected override Guid GetId(Room room) => room.Id;

    protected override void PrepareEditor(RoomEditorForm editor, Room? room) => editor.Prepare(CurrentHotel, room);

    protected override void FillRows(IReadOnlyList<Room> items)
    {
        foreach (var room in items)
            AddRow(room, room.Number, RoomTypeOption.GetLabel(room.Type), room.Capacity);
    }
}
