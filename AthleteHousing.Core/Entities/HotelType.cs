using System.ComponentModel.DataAnnotations;

namespace AthleteHousing.Core.Entities;

public sealed class HotelType
{
    internal HotelType() { }

    [Key]
    public Guid Id { get; private set; }
    [Required]
    [MaxLength(255)]
    public string Name { get; private set; } = string.Empty;

    public static HotelType CreateEntity(string name, Guid? id = null) =>
        new() { Id = id ?? Guid.NewGuid(), Name = EntityValidation.Required(name, "Название") };
}
