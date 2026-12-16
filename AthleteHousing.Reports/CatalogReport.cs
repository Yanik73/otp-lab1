using AthleteHousing.Core.Entities;
using AthleteHousing.Core.Repositories;
using AthleteHousing.Reports.Builders;
using Serilog;

namespace AthleteHousing.Reports;

public enum Catalog { Sports, Athletes, HotelTypes, Hotels, Rooms }

public sealed class CatalogReport(ISportTypeRepository sports, IAthleteRepository athletes,
    IHotelTypeRepository hotelTypes, IHotelRepository hotels, IRoomRepository rooms, ILogger log) : Report(log)
{
    public void Save(string path, IReadOnlyCollection<Catalog> selected) =>
        SaveReport(path, new { Catalogs = selected }, output =>
        {
            if (selected.Count == 0 || selected.Any(c => !Enum.IsDefined(c)))
                throw new ArgumentException("Выберите хотя бы один справочник.");

            var word = new WordBuilder();
            word.AddTitle("Справочники размещения спортсменов", main: true);
            word.AddText($"Выгрузка от {DateTime.Today:dd.MM.yyyy}");

            void Section(string title, int[] widths, string[] headers, IEnumerable<string[]> data)
            {
                word.AddTitle(title);
                word.AddTable(widths, data.Prepend(headers).ToArray());
            }

            // Справочники, нужные и для таблицы, и для расшифровки ссылок, читаются один раз.
            var sportList = new Lazy<IReadOnlyList<SportType>>(sports.GetAll);
            var typeList = new Lazy<IReadOnlyList<HotelType>>(hotelTypes.GetAll);
            var hotelList = new Lazy<IReadOnlyList<Hotel>>(hotels.GetAll);

            if (selected.Contains(Catalog.Sports))
                Section("Виды спорта", [9600], ["Название"], sportList.Value.Select(s => new[] { s.Name }));

            if (selected.Contains(Catalog.Athletes))
            {
                var names = sportList.Value.ToDictionary(s => s.Id, s => s.Name);
                Section("Спортсмены", [4300, 2600, 2700], ["ФИО", "Вид спорта", "Классификация"],
                    athletes.GetAll().Select(a => new[] { a.FullName, names[a.SportTypeId], a.Classification }));
            }

            if (selected.Contains(Catalog.HotelTypes))
                Section("Типы гостиниц", [9600], ["Название"], typeList.Value.Select(t => new[] { t.Name }));

            if (selected.Contains(Catalog.Hotels))
            {
                var names = typeList.Value.ToDictionary(t => t.Id, t => t.Name);
                Section("Гостиницы", [5400, 4200], ["Гостиница", "Тип гостиницы"],
                    hotelList.Value.Select(h => new[] { h.Name, names[h.HotelTypeId] }));
            }

            if (selected.Contains(Catalog.Rooms))
            {
                var names = hotelList.Value.ToDictionary(h => h.Id, h => h.Name);
                Section("Номера", [3900, 1600, 2400, 1700], ["Гостиница", "Номер", "Тип номера", "Мест"],
                    rooms.GetAll().OrderBy(r => names[r.HotelId]).ThenBy(r => r.Number)
                        .Select(r => new[] { names[r.HotelId], r.Number, $"{(int)r.Type}-местный", r.Capacity.ToString() }));
            }
            word.Save(output);
        });
}
