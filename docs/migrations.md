# Как менять базу через миграции EF Core

[Запуск и учебные данные](../README.md) · [Репозитории, транзакции и отчёты](reports.md)

## Как объяснить за полминуты

> Я использую Code First. В C# описываю сущности и связи. Когда меняется структура данных, выполняю `Add-Migration`. EF Core сравнивает текущую модель с предыдущим снимком и создаёт файлы с изменениями. Проверяю `Up` и `Down`. Затем выполняю `Update-Database`. Провайдер Npgsql переводит операции миграции в SQL для PostgreSQL. Успешные миграции можно увидеть в таблице `__EFMigrationsHistory`.

Например, добавление новой гостиницы меняет **строки**. Достаточно вызвать `SaveChanges()`. Если у всех гостиниц должно появиться новое поле «Город», меняется **структура** таблицы. Для этого нужна миграция.

## 1. Открыть правильную консоль

В Visual Studio откройте **Сервис → Диспетчер пакетов NuGet → Консоль диспетчера пакетов**. В английском интерфейсе это **Tools → NuGet Package Manager → Package Manager Console**. У этой консоли приглашение `PM>`. Само приглашение в команду не входит.

Дальше используйте отдельную учебную базу. Замените пароль в примере. Не отправляйте реальные пароли в Git и не показывайте их на экране при демонстрации.

```powershell
$env:ATHLETE_HOUSING_CONNECTION_STRING = 'Host=localhost;Port=5432;Database=athlete_housing_demo;Username=postgres;Password=YOUR_PASSWORD'
Get-Migration -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

- `-Project` указывает проект, в котором находятся контекст и папка миграций.
- `-StartupProject` указывает проект, который инструменты EF используют для загрузки кода. Здесь тоже подходит `AthleteHousing.Data`, потому что в нём есть [DataContextDesignFactory](../AthleteHousing.Data/DataContextDesignFactory.cs). Запускать формы для этого не нужно.
- При запуске через **F5** работает [Program.cs](../AthleteHousing.WinForms/Program.cs). Он читает переменную окружения, затем настройки из JSON. Фабрика для команд EF читает только переменную либо использует встроенную строку по умолчанию. Сверьте имя базы, хост и порт в обоих местах.

## 2. Применить готовые миграции

В `lab2` уже есть `InitialCreate`. В `lab3` дополнительно есть `CreateMovementViews`. Чтобы создать их объекты в чистой базе или обновить прежнюю базу, выполните одну команду.

```powershell
Update-Database -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

При обычном запуске `db.Database.Migrate()` выполняет ту же задачу для базы приложения. Оно применяет готовые миграции и **не создаёт файлы миграций**. Повторный запуск пропускает уже выполненные шаги.

Если преподаватель спросит, как создавалась **самая первая** миграция, исходные команды выглядели так. Повторять первую строку в этом проекте не нужно, имя уже занято.

```powershell
Add-Migration InitialCreate -Project AthleteHousing.Data -StartupProject AthleteHousing.Data -OutputDir Migrations
Update-Database -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

Посмотрите в [папку Migrations](../AthleteHousing.Data/Migrations).

| Объект | Что в нём искать |
|---|---|
| `..._InitialCreate.cs` | `Up()` создаёт шесть таблиц, ограничения, индексы и связи. `Down()` удаляет созданные таблицы |
| `..._CreateMovementViews.cs` | `Up()` создаёт два представления, `Down()` удаляет только эти представления |
| `...Designer.cs` | Метаданные отдельной миграции и модель после этого шага |
| `DataContextModelSnapshot.cs` | Последний снимок модели в коде. EF использует его для следующего сравнения |
| `__EFMigrationsHistory` в PostgreSQL | Список миграций, применённых к конкретной базе, с версией EF Core |

**Важное различие.** При создании миграции EF сравнивает модель с файлом снимка. При обновлении базы EF сверяется с историей миграций. Если вручную удалить колонку в pgAdmin, история останется прежней. Обычный `Update-Database` сам по себе колонку не восстановит.

## 3. Показать результат в pgAdmin

Откройте **Query Tool** у нужной базы. Каждый запрос можно запускать отдельно.

```sql
SELECT current_database();

SELECT "MigrationId", "ProductVersion"
FROM "__EFMigrationsHistory"
ORDER BY "MigrationId";

SELECT "Id", "AthleteId", "RoomId", check_in, check_out
FROM "Placements" ORDER BY check_in;

-- Следующий запрос относится к lab3.
SELECT * FROM "CheckIns" ORDER BY "Date";
```

В `lab2` ожидается одна строка истории. После обновления до `lab3` ожидаются две. В левой панели pgAdmin обновите **Schemas → public → Tables** и **Views** через Refresh.

Чтобы увидеть SQL **до применения** второй миграции, в консоли диспетчера пакетов используйте следующую команду.

```powershell
Script-Migration -From InitialCreate -To CreateMovementViews -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

В [DataContext](../AthleteHousing.Data/DataContext.cs) вызов `HasNoKey().ToView("CheckIns")` объясняет EF, откуда читать строки без ключа. Определение запроса представления указывается отдельно. Поэтому после `Add-Migration CreateMovementViews` в [миграцию](../AthleteHousing.Data/Migrations/20261216191649_CreateMovementViews.cs) вручную добавлены `migrationBuilder.Sql(...)` с `CREATE VIEW` и обратный `DROP VIEW`. Если спросят, почему иногда `Up()` пустой, это конкретный пример. Для обычной колонки EF создаёт операции автоматически.

## 4. Сделать новую миграцию прямо на защите

Это упражнение выполняйте **в копии проекта и на учебной базе**. Закройте приложение. Примените готовые миграции из раздела 2. В сдаваемом проекте поля `City` нет.

**Шаг 1.** В [Hotel.cs](../AthleteHousing.Core/Entities/Hotel.cs) внутри класса `Hotel` после свойства `Name` добавьте и сохраните эти строки.

```csharp
[MaxLength(100)]
public string? City { get; private set; }
```

`string?` разрешает пустое значение SQL `NULL` у старых гостиниц. `MaxLength(100)` ограничивает длину. Для эксперимента меняется только схема. Чтобы пользователь мог вводить город, позже понадобились бы поле формы и изменение `CreateEntity`.

**Шаг 2.** Создайте миграцию с новым именем.

```powershell
Add-Migration AddHotelCity -Project AthleteHousing.Data -StartupProject AthleteHousing.Data -OutputDir Migrations
```

Откройте новый файл `..._AddHotelCity.cs`. В `Up()` должна быть операция `AddColumn<string>` для таблицы `Hotels`, в `Down()` — `DropColumn`. В снимке появится свойство `City`. **На этом шаге колонки в PostgreSQL ещё нет.**

**Шаг 3.** Примените миграцию и проверьте историю.

```powershell
Update-Database -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
Get-Migration -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

В pgAdmin выполните запрос. Для существующих строк город пока равен `NULL`.

```sql
SELECT "Name", "City" FROM "Hotels";
```

**Шаг 4.** Если нужно вернуть исходное состояние, сначала укажите **предыдущую** миграцию. В упражнении на ветке `lab3` предыдущая — `CreateMovementViews`. Откат удалит учебную колонку вместе с её содержимым.

```powershell
Update-Database CreateMovementViews -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
Remove-Migration -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

При выполнении упражнения в ветке **`lab2`** замените в первой строке `CreateMovementViews` на `InitialCreate`. Если учебная миграция ещё не применялась, пропустите `Update-Database` и выполните только `Remove-Migration`.

**Шаг 5.** Уберите две добавленные строки из `Hotel.cs`. `Remove-Migration` удаляет файлы последней миграции и восстанавливает снимок. Исходный класс нужно вернуть самостоятельно. Пока файлы миграции существуют, запуск приложения может применить её заново.

Откат до версии `0` вызвал бы и `Down()` первой миграции с удалением таблиц. Для этого упражнения такой откат не требуется. Для уже опубликованных и применённых в общей базе изменений создают новую исправляющую миграцию.

## 5. Те же действия в обычном терминале

Для обычного PowerShell в каталоге с `AthleteHousing.sln` нужны команды `dotnet ef`. Переменную подключения из раздела 1 задайте в этом же окне. Инструмент устанавливают один раз.

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef migrations list --project AthleteHousing.Data --startup-project AthleteHousing.Data
dotnet ef database update --project AthleteHousing.Data --startup-project AthleteHousing.Data
```

Только для упражнения **после изменения класса** выполните следующие команды.

```powershell
dotnet ef migrations add AddHotelCity --project AthleteHousing.Data --startup-project AthleteHousing.Data --output-dir Migrations
dotnet ef database update --project AthleteHousing.Data --startup-project AthleteHousing.Data
```

Чтобы отменить учебное изменение в `lab3`, выполните команды ниже, затем уберите свойство из класса и проверьте совпадение со снимком.

```powershell
dotnet ef database update CreateMovementViews --project AthleteHousing.Data --startup-project AthleteHousing.Data
dotnet ef migrations remove --project AthleteHousing.Data --startup-project AthleteHousing.Data
```

После удаления свойства из `Hotel.cs` используйте `dotnet ef migrations has-pending-model-changes --project AthleteHousing.Data`.

## Если что-то пошло не так

| Симптом | Что проверить |
|---|---|
| Команда `Add-Migration` не найдена | Открыта ли именно консоль NuGet, восстановились ли пакеты и есть ли `Microsoft.EntityFrameworkCore.Tools` в Data |
| `Build failed` | Сначала собрать решение и исправить первую ошибку компиляции |
| Имя миграции уже используется | Существующие миграции применяют через `Update-Database`. Новому изменению дают новое имя |
| Ошибка пароля или подключения | Проверить службу PostgreSQL, порт, пользователя и переменную именно в текущей консоли |
| В pgAdmin нет ожидаемых таблиц | Сравнить `current_database()` со строкой подключения и обновить дерево объектов |
| Приложение открывается, но списки всегда пустые | Проверить имя базы, наличие записей и отсутствие аргумента `--stubs` |
| Старая и новая таблица в миграции вместо переименования | До выполнения изучить `Up()`. Если требуется сохранить данные, использовать операцию переименования вместо удаления и создания |
