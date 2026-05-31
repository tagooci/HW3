# HW3

ASP.NET Core MVC-приложение для варианта 27.

Предметная область:
- Master: `Server` — серверы;
- Detail: `DatabaseInfo` — базы данных;
- числовое поле: `SizeGb`, объем данных в ГБ.

Реализовано:
- SQLite + Entity Framework Core Code First;
- `AppDbContext` с подключением `Data Source=app.db`;
- автоматическое создание БД через `EnsureCreated`;
- начальные данные: 4 сервера и 12 баз данных;
- CRUD для серверов;
- CRUD для баз данных с выбором сервера через `<select>`;
- запрет удаления сервера, если есть связанные БД;
- валидация `SizeGb >= 0`;
- отчет из трех HTML-таблиц через LINQ.

Запуск:

```bash
dotnet run
```

После запуска открой адрес, который выведет `dotnet`, обычно `http://localhost:5000`.
