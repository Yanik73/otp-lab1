using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;

namespace AthleteHousing.WinForms.Forms;

internal sealed class PlacementEditorForm : EditorForm
{
    private readonly IPlacementRepository _repository;
    private readonly IRoomRepository _rooms;
    private readonly ComboBox _athleteList = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _hotelList = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _roomList = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _checkIn = DatePicker(DateTime.Today);
    private readonly DateTimePicker _checkOut = DatePicker(DateTime.Today.AddDays(1));

    public PlacementEditorForm(IAthleteRepository athletes, ISportTypeRepository sports, IHotelRepository hotels,
        IRoomRepository rooms, IPlacementRepository repository) : base("Добавление размещения")
    {
        _repository = repository;
        _rooms = rooms;

        var sportNames = sports.GetAll().ToDictionary(s => s.Id, s => s.Name);
        _athleteList.Items.AddRange(athletes.GetAll().Select(a =>
            new AthleteOption(a, $"{a.FullName} • {sportNames[a.SportTypeId]} • {a.Classification}")).ToArray());

        var hotelIds = rooms.GetAll().Select(r => r.HotelId).ToHashSet();
        _hotelList.DisplayMember = nameof(Hotel.Name);
        _hotelList.Items.AddRange(hotels.GetAll().Where(h => hotelIds.Contains(h.Id)).ToArray());
        _hotelList.SelectedIndexChanged += (_, _) => LoadRooms();
        LoadRooms();

        AddField("Спортсмен", _athleteList);
        AddField("Гостиница", _hotelList);
        AddField("Номер и тип номера", _roomList);
        AddField("Дата заезда", _checkIn);
        AddField("Дата выезда", _checkOut);
    }

    private void LoadRooms()
    {
        _roomList.Items.Clear();
        var hotel = _hotelList.SelectedItem as Hotel;
        _roomList.Enabled = hotel is not null;
        if (hotel is not null)
        {
            _roomList.Items.AddRange(_rooms.GetByHotel(hotel.Id).Select(room => new RoomOption(room)).ToArray());
            if (_roomList.Items.Count == 1)
                _roomList.SelectedIndex = 0;
        }
    }

    protected override void Save()
    {
        if (_athleteList.SelectedItem is not AthleteOption athlete)
            throw new ArgumentException("Выберите спортсмена.");
        if (_hotelList.SelectedItem is not Hotel)
            throw new ArgumentException("Выберите гостиницу.");
        if (_roomList.SelectedItem is not RoomOption room)
            throw new ArgumentException("Выберите номер.");

        var placement = Placement.CreateEntity(athlete.Athlete, room.Room,
            DateOnly.FromDateTime(_checkIn.Value), DateOnly.FromDateTime(_checkOut.Value));
        _repository.Add(placement);
    }

    private sealed record AthleteOption(Athlete Athlete, string Label)
    {
        public override string ToString() => Label;
    }

    private sealed record RoomOption(Room Room)
    {
        public override string ToString() => $"{Room.Number} ({RoomTypeOption.GetLabel(Room.Type)})";
    }
}
