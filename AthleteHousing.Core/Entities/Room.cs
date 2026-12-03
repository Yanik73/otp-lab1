using System.ComponentModel.DataAnnotations;
using AthleteHousing.Core.Entities.Enums;

namespace AthleteHousing.Core.Entities;

public sealed class Room
{
    internal Room() { }

    [Key]
    public Guid Id { get; private set; }
    public Guid HotelId { get; private set; }
    [Required]
    [MaxLength(255)]
    public string Number { get; private set; } = string.Empty;
    public RoomType Type { get; private set; }
    public int Capacity => (int)Type;

    public static Room CreateEntity(Hotel hotel, string number, RoomType type, Guid? id = null)
    {
        ArgumentNullException.ThrowIfNull(hotel);
        if (!Enum.IsDefined(type))
            throw new ArgumentException("Выберите допустимый тип номера.");

        return new Room
        {
            Id = id ?? Guid.NewGuid(),
            HotelId = hotel.Id,
            Number = EntityValidation.Required(number, "Номер комнаты"),
            Type = type
        };
    }
}
