using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AthleteHousing.Core.Entities;

public sealed class Athlete
{
    internal Athlete() { }

    [Key]
    public Guid Id { get; private set; }
    [Required]
    [MaxLength(255)]
    public string FullName { get; private set; } = string.Empty;
    public Guid SportTypeId { get; private set; }

    [ForeignKey(nameof(SportTypeId))]
    public SportType? SportType { get; private set; }
    [Required]
    [MaxLength(255)]
    public string Classification { get; private set; } = string.Empty;

    public static Athlete CreateEntity(string fullName, SportType sport, string classification, Guid? id = null)
    {
        ArgumentNullException.ThrowIfNull(sport);
        return new Athlete
        {
            Id = id ?? Guid.NewGuid(),
            FullName = EntityValidation.Required(fullName, "ФИО"),
            SportTypeId = sport.Id,
            Classification = EntityValidation.Required(classification, "Классификация")
        };
    }
}
