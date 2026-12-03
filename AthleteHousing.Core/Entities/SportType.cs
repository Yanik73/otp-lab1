namespace AthleteHousing.Core.Entities;

public sealed class SportType
{
    private SportType() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    public static SportType CreateEntity(string name, Guid? id = null) =>
        new() { Id = id ?? Guid.NewGuid(), Name = EntityValidation.Required(name, "Название") };
}
