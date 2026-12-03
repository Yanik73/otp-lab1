namespace AthleteHousing.Core.Entities;

public sealed class Hotel
{
    private Hotel() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid HotelTypeId { get; private set; }

    public static Hotel CreateEntity(string name, HotelType hotelType, Guid? id = null)
    {
        ArgumentNullException.ThrowIfNull(hotelType);
        return new Hotel
        {
            Id = id ?? Guid.NewGuid(),
            Name = EntityValidation.Required(name, "Название"),
            HotelTypeId = hotelType.Id
        };
    }
}
