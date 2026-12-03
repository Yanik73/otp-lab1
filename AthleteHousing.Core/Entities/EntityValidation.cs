namespace AthleteHousing.Core.Entities;

internal static class EntityValidation
{
    public static string Required(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"Заполните поле «{field}».");
        string trimmed = value.Trim();
        if (trimmed.Length > 255)
            throw new ArgumentException($"Поле «{field}» должно содержать не более 255 символов.");
        return trimmed;
    }
}
