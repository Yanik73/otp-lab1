using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;

namespace AthleteHousing.WinForms.Forms;

internal sealed class AthleteEditorForm : EditorForm
{
    private readonly IAthleteRepository _repository;
    private readonly TextBox _fullName = new();
    private readonly ComboBox _sport = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _classification = new();
    private Guid? _editingId;

    public AthleteEditorForm(IAthleteRepository repository, ISportTypeRepository sports)
        : base("Добавление спортсмена")
    {
        _repository = repository;
        _sport.DisplayMember = nameof(SportType.Name);
        _sport.Items.AddRange(sports.GetAll().ToArray());
        _sport.SelectedIndex = -1;

        AddField("ФИО", _fullName);
        AddField("Вид спорта", _sport);
        AddField("Классификация", _classification);
    }

    public void Edit(Athlete athlete)
    {
        _editingId = athlete.Id;
        Text = "Редактирование спортсмена";
        _fullName.Text = athlete.FullName;
        _sport.SelectedItem = _sport.Items.OfType<SportType>().FirstOrDefault(s => s.Id == athlete.SportTypeId);
        _classification.Text = athlete.Classification;
    }

    protected override void Save()
    {
        if (_sport.SelectedItem is not SportType sport)
            throw new ArgumentException("Выберите вид спорта.");

        var athlete = Athlete.CreateEntity(_fullName.Text, sport, _classification.Text, _editingId);
        if (_editingId.HasValue)
            _repository.Update(athlete);
        else
            _repository.Add(athlete);
    }
}

internal sealed class HotelEditorForm : EditorForm
{
    private readonly IHotelRepository _repository;
    private readonly TextBox _hotelName = new();
    private readonly ComboBox _hotelType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private Guid? _editingId;

    public HotelEditorForm(IHotelRepository repository, IHotelTypeRepository types) : base("Добавление гостиницы")
    {
        _repository = repository;
        _hotelType.DisplayMember = nameof(HotelType.Name);
        _hotelType.Items.AddRange(types.GetAll().ToArray());
        _hotelType.SelectedIndex = -1;

        AddField("Название", _hotelName);
        AddField("Тип гостиницы", _hotelType);
    }

    public void Edit(Hotel hotel)
    {
        _editingId = hotel.Id;
        Text = "Редактирование гостиницы";
        _hotelName.Text = hotel.Name;
        _hotelType.SelectedItem = _hotelType.Items.OfType<HotelType>().FirstOrDefault(t => t.Id == hotel.HotelTypeId);
    }

    protected override void Save()
    {
        if (_hotelType.SelectedItem is not HotelType type)
            throw new ArgumentException("Выберите тип гостиницы.");

        var hotel = Hotel.CreateEntity(_hotelName.Text, type, _editingId);
        if (_editingId.HasValue)
            _repository.Update(hotel);
        else
            _repository.Add(hotel);
    }
}

internal sealed class RoomEditorForm : EditorForm
{
    private readonly IRoomRepository _repository;
    private readonly TextBox _number = new();
    private readonly ComboBox _roomType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private Hotel? _hotel;
    private Guid? _editingId;

    public RoomEditorForm(IRoomRepository repository) : base("Добавление номера")
    {
        _repository = repository;
        _roomType.Items.AddRange(RoomTypeOption.All.ToArray());
        _roomType.SelectedIndex = -1;
        AddField("Номер комнаты", _number);
        AddField("Тип номера", _roomType);
    }

    public void Prepare(Hotel hotel, Room? room)
    {
        _hotel = hotel;
        if (room is null)
            return;

        _editingId = room.Id;
        Text = "Редактирование номера";
        _number.Text = room.Number;
        _roomType.SelectedItem = RoomTypeOption.All.Single(option => option.Type == room.Type);
    }

    protected override void Save()
    {
        if (_roomType.SelectedItem is not RoomTypeOption roomType)
            throw new ArgumentException("Выберите тип номера.");
        var hotel = _hotel ?? throw new InvalidOperationException("Гостиница не выбрана.");
        var room = Room.CreateEntity(hotel, _number.Text, roomType.Type, _editingId);
        if (_editingId.HasValue)
            _repository.Update(room);
        else
            _repository.Add(room);
    }
}
