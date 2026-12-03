using AthleteHousing.Core.Entities.Enums;

namespace AthleteHousing.WinForms.Forms;

internal sealed record RoomTypeOption(RoomType Type, RoomTypes Flag, string Label)
{
    public static IReadOnlyList<RoomTypeOption> All { get; } =
    [
        new(RoomType.Single, RoomTypes.Single, "1-местный"),
        new(RoomType.Double, RoomTypes.Double, "2-местный"),
        new(RoomType.Triple, RoomTypes.Triple, "3-местный")
    ];

    public static string GetLabel(RoomType type) => All.Single(option => option.Type == type).Label;

    public override string ToString() => Label;
}
