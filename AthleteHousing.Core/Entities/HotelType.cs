namespace AthleteHousing.Core.Entities;

public sealed class HotelType
{
    private HotelType() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public static HotelType CreateEntity(string name, Guid? id = null) =>
        new() { Id = id ?? Guid.NewGuid(), Name = EntityValidation.Required(name, "Название") };
}
