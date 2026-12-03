namespace AthleteHousing.Core.Entities;

internal static class EntityValidation
{
    public static string Required(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Заполните поле «{field}».");
        return value.Trim();
    }
}
