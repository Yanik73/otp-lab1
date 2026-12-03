# Лабораторная работа № 2. Вариант 20

Учёт размещений спортсменов в гостиницах. В ветке `lab2` формы из лабораторной № 1 работают с PostgreSQL через Entity Framework Core 8. Схема создаётся миграцией Code First, действия записываются через Serilog.

![ER-диаграмма варианта 20](docs/er.svg)

## Запуск в Visual Studio

1. Установите PostgreSQL и запустите сервер. Для учебного запуска можно использовать локального пользователя `postgres` и базу `athlete_housing`. Если базы пока нет, у пользователя должно быть право создать её. Для уже созданной базы пользователь должен иметь право создавать таблицы в её схеме.
2. Откройте `AthleteHousing.sln` в Visual Studio 2022 с рабочей нагрузкой «Разработка классических приложений .NET» и SDK .NET 8. Назначьте `AthleteHousing.WinForms` запускаемым проектом.
3. В папке `AthleteHousing.WinForms` создайте файл `appsettings.Local.json` со своей строкой подключения. Этот файл исключён из Git.

   ```json
   {
     "ConnectionStrings": {
       "AthleteHousing": "Host=localhost;Port=5432;Database=athlete_housing;Username=postgres;Password=YOUR_PASSWORD"
     }
   }
   ```

4. Нажмите **F5**. При старте приложение применит миграции, которых ещё нет в базе. При следующем запуске ранее созданные записи отобразятся снова.

Переменная окружения `ATHLETE_HOUSING_CONNECTION_STRING` имеет приоритет над обоими JSON-файлами. Для проверки форм без подключения к PostgreSQL можно запустить приложение с аргументом `--stubs`.

## Миграции

Миграция `InitialCreate` и снимок модели уже входят в проект `AthleteHousing.Data`. Чтобы применить миграцию вручную, в консоли диспетчера пакетов Visual Studio выполните:

```powershell
$env:ATHLETE_HOUSING_CONNECTION_STRING = 'Host=localhost;Port=5432;Database=athlete_housing;Username=postgres;Password=YOUR_PASSWORD'
Update-Database -Project AthleteHousing.Data -StartupProject AthleteHousing.Data
```

Из каталога решения ту же операцию можно выполнить через .NET CLI после установки `dotnet-ef` версии `8.0.34`:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef database update --project AthleteHousing.Data --startup-project AthleteHousing.Data
```

При изменении модели новую миграцию можно создать командой `Add-Migration ИмяМиграции -Project AthleteHousing.Data -StartupProject AthleteHousing.Data -OutputDir Migrations`. Инструменты миграций используют `DataContextDesignFactory` и читают строку подключения из указанной переменной окружения.

## Что показать на защите

1. Создайте вид спорта, двух спортсменов, тип гостиницы, гостиницу и одноместный номер. Измените одну запись справочника и удалите запись, на которую пока нет ссылок.
2. В журнале разместите первого спортсмена с сегодняшнего дня до завтрашнего. При попытке добавить второго в тот же номер на эти даты появится сообщение о нехватке мест. В день выезда место снова доступно.
3. В списке гостиниц проверьте число занятых и свободных мест на обе даты. Перезапустите приложение и убедитесь, что запись осталась.
4. В pgAdmin или DBeaver откройте таблицы `Placements` и `__EFMigrationsHistory`. Журнал действий находится в `%LOCALAPPDATA%\AthleteHousing\Logs`.

## Где находится реализация

- `AthleteHousing.Data/DataContext.cs` задаёт таблицы, внешние ключи, ограничения и провайдер PostgreSQL. Аннотации сущностей задают обязательность, размеры и типы колонок. EF Core заполняет свойства с приватными сеттерами при чтении.
- `CatalogRepository<T>` реализует CRUD. `PlacementRepository` добавляет и читает размещения. `Placement` связывает спортсмена с номером и хранит даты, а сам номер определяет гостиницу и вместимость.
- `DatabaseRepository.Write()` открывает транзакцию с уровнем `Serializable`. Проверки пересечений и вместимости, `SaveChanges()` и фиксация входят в одну транзакцию. При ошибке транзакция откатывается.
- `Program.CreateContainer()` регистрирует Serilog, фабрику `DataContext` и реализации репозиториев. Каждый вызов репозитория получает собственный контекст и освобождает его по завершении операции.
