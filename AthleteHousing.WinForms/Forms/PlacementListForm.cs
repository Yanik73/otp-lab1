using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;

namespace AthleteHousing.WinForms.Forms;

internal sealed class PlacementListForm : ListForm
{
    private readonly IAthleteRepository _athletes;
    private readonly IHotelRepository _hotels;
    private readonly IRoomRepository _rooms;
    private readonly IPlacementRepository _placements;
    private readonly Func<PlacementEditorForm> _editorFactory;

    public PlacementListForm(IAthleteRepository athletes, IHotelRepository hotels, IRoomRepository rooms,
        IPlacementRepository placements, Func<PlacementEditorForm> editorFactory) : base("Размещения")
    {
        _athletes = athletes;
        _hotels = hotels;
        _rooms = rooms;
        _placements = placements;
        _editorFactory = editorFactory;

        AddButton("Добавить", AddPlacement);
        AddColumn(nameof(Placement.AthleteId), "Спортсмен", 24);
        AddColumn(nameof(Room.HotelId), "Гостиница", 23);
        AddColumn(nameof(Room.Number), "Номер", 10);
        AddColumn(nameof(Room.Type), "Тип номера", 15);
        AddColumn(nameof(Placement.CheckIn), "Дата заезда", 14, "dd.MM.yyyy");
        AddColumn(nameof(Placement.CheckOut), "Дата выезда", 14, "dd.MM.yyyy");
    }

    private void AddPlacement()
    {
        if (_athletes.GetAll().Count == 0 || _rooms.GetAll().Count == 0)
        {
            MessageBox.Show(this, "Сначала добавьте спортсмена и номер гостиницы в справочники.",
                "Добавление размещения", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var editor = _editorFactory();
        if (editor.ShowDialog(this) == DialogResult.OK)
            Reload();
    }

    protected override void Reload()
    {
        Grid.Rows.Clear();
        var athleteNames = _athletes.GetAll().ToDictionary(a => a.Id, a => a.FullName);
        var hotelNames = _hotels.GetAll().ToDictionary(h => h.Id, h => h.Name);
        var rooms = _rooms.GetAll().ToDictionary(r => r.Id);

        foreach (var placement in _placements.GetAll())
        {
            var room = rooms[placement.RoomId];
            Grid.Rows.Add(athleteNames[placement.AthleteId], hotelNames[room.HotelId], room.Number,
                RoomTypeOption.GetLabel(room.Type), placement.CheckIn, placement.CheckOut);
        }
    }
}
