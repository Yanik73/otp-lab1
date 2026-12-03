using System.ComponentModel.DataAnnotations.Schema;

namespace AthleteHousing.Core.Entities;

public sealed class Placement
{
    internal Placement() { }

    public Guid Id { get; private set; }
    public Guid AthleteId { get; private set; }
    public Guid RoomId { get; private set; }
    [Column("check_in", TypeName = "date")]
    public DateOnly CheckIn { get; private set; }
    [Column("check_out", TypeName = "date")]
    public DateOnly CheckOut { get; private set; }

    public static Placement CreateEntity(Athlete athlete, Room room, DateOnly checkIn, DateOnly checkOut)
    {
        ArgumentNullException.ThrowIfNull(athlete);
        ArgumentNullException.ThrowIfNull(room);
        if (checkOut <= checkIn)
            throw new ArgumentException("Дата выезда должна быть позже даты заезда.");

        return new Placement
        {
            Id = Guid.NewGuid(),
            AthleteId = athlete.Id,
            RoomId = room.Id,
            CheckIn = checkIn,
            CheckOut = checkOut
        };
    }

    public bool IsActive(DateOnly date) => CheckIn <= date && date < CheckOut;
}
