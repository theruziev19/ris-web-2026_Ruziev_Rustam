# ЛР10. Сохранение заявок в PostgreSQL через EF Core

Рузиев Рустам Валерьевич, ТРИС-3-23

## Сверка модели с ЛР9 перед созданием миграции

| Сущность и поля C# | Таблица и столбцы PostgreSQL |
|---|---|
| Site · Id, Name | sites · id, name |
| User · Id, Name, Role | users · id, name, role |
| RepairRequest · Id, Number, Title, Description | repair_requests · id, number, title, description |
| SiteId, CreatedByUserId, AssigneeUserId | site_id, created_by_user_id, assignee_user_id |
| Status, CancellationReason | status, cancellation_reason |
| CreatedAt, StartedAt, FinishedAt | created_at, started_at, finished_at |

[AppDbContext](../../backend/Data/AppDbContext.cs) задаёт имена таблиц и полей, первичные ключи, уникальность названия участка и номера заявки, три внешних ключа и проверки из [schema.sql](../../db/schema.sql). Новый объект может не иметь исполнителя. В момент начала работ исполнитель обязателен. Причина отмены заполняется только для Cancelled. Время хранится в timestamptz.

## Миграция и подключение

Использованы .NET SDK 10.0.405, dotnet-ef и EF Core Design 10.0.16, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4, PostgreSQL 17.12. В [Program.cs](../../backend/Program.cs) контекст зарегистрирован через `UseNpgsql`. Контекст и [сервис](../../backend/Services/RepairRequestService.cs) создаются на время HTTP-запроса. Источник настройки `ConnectionStrings:Default` — переменная среды `ConnectionStrings__Default`. В проверке использован локальный сокет PostgreSQL с аутентификацией peer.

Для базы `course_repairs_ef` выполнены команды из каталога `backend`.

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet ef migrations has-pending-model-changes
```

Фрагмент вывода инструментов EF Core

```text
Applying migration '20261227142608_InitialCreate'.
Done.
No changes have been made to the model since the last migration.
```

Через `psql` проверены таблицы `sites`, `users`, `repair_requests` и `__EFMigrationsHistory`. В истории есть миграция `20261227142608_InitialCreate` версии 10.0.16. После применения в базе три участка, пять пользователей и ноль заявок.

Скрипт ЛР9 пересоздаёт таблицы в отдельной учебной базе. [Миграция](../../backend/Migrations/20261227142608_InitialCreate.cs) применяет версионированное изменение схемы. Для автоматической выдачи номеров в ней добавлена последовательность `repair_request_numbers` с началом 1000. Уникальность `number` обеспечивает уникальный индекс. EF дополнительно индексирует ссылки на автора и исполнителя. [Снимок модели](../../backend/Migrations/AppDbContextModelSnapshot.cs) используется для подготовки следующих миграций.

## Проверка перезапуска API

Адрес сервера — `http://localhost:5000`. Перед созданием `GET /api/repair-requests` вернул HTTP 200 и `[]`. Тело запроса `POST /api/repair-requests`

```json
{
  "title": "Вибрация насоса Н-4",
  "siteId": 7,
  "description": "При пуске слышен стук со стороны привода."
}
```

После POST сервер остановлен через Ctrl+C и запущен повторно командой `dotnet run`. Между остановкой и запуском данные не загружались заново. Ниже приведены поля из журнала проверки.

| Этап | HTTP | id | number | title | status |
|---|---|---:|---|---|---|
| POST до остановки | 201 | 1 | НР-1000 | Вибрация насоса Н-4 | New |
| GET /api/repair-requests/1 после запуска | 200 | 1 | НР-1000 | Вибрация насоса Н-4 | New |

Проверка полных JSON-объектов подтвердила совпадение всех полей, включая `createdAt` со значением `2026-12-27T14:27:49.624591+00:00`.

### Изменения через PATCH

Сначала попытка перевести заявку в работу без исполнителя дала 409. Затем выполнены два отдельных PATCH и ещё один перезапуск API.

```text
PATCH /api/repair-requests/1/status → 409
PATCH /api/repair-requests/1/assignee → 200
PATCH /api/repair-requests/1/status → 200
Ctrl+C
dotnet run
GET /api/repair-requests/1 → 200
```

После назначения `assigneeUserId = 17` сохранился статус `New`. Второй успешный PATCH установил `InProgress`. После повторного запуска ответ GET полностью совпал с ответом последнего PATCH. Проверка той же строки через `psql`

```sql
SELECT id, number, title, status, assignee_user_id
FROM repair_requests
WHERE id = 1;
```

```text
 id | number  |        title        |   status   | assignee_user_id
----+---------+---------------------+------------+------------------
  1 | НР-1000 | Вибрация насоса Н-4 | InProgress |               17
(1 row)
```

## LINQ и SQL

В методе `Get` фильтр `db.RepairRequests.Where(r => r.Id == id)` выбирает заявку по ключу. Метод `Responses` добавляет поля участка и исполнителя. Фрагмент SQL из журнала EF Core для этого GET

```sql
SELECT r.id, r.number, r.title, r.site_id, s.name, r.description, r.created_by_user_id, r.created_at, r.status, r.assignee_user_id, u.name, r.started_at, r.finished_at, r.cancellation_reason
FROM repair_requests AS r
INNER JOIN sites AS s ON r.site_id = s.id
LEFT JOIN users AS u ON r.assignee_user_id = u.id
WHERE r.id = @id
```

`INNER JOIN` получает обязательный участок. `LEFT JOIN` сохраняет в результате заявку без назначенного инженера. `LIMIT 2` позволяет `SingleOrDefaultAsync` проверить единственность строки. Если записи нет, сервис возвращает 404.

Эквивалент первой выборки из [queries.sql ЛР9](../../db/queries.sql) на LINQ

```csharp
var recent = await db.RepairRequests
    .Where(r => r.Status == "New")
    .OrderByDescending(r => r.CreatedAt)
    .Select(r => new { r.Number, r.Title, r.Status, r.CreatedAt })
    .ToListAsync();
```

```sql
SELECT number, title, status, created_at
FROM repair_requests
WHERE status = 'New'
ORDER BY created_at DESC;
```

## Повторная проверка API

[Коллекция ЛР8](../api-collection/repair-requests.postman_collection.json) выполнена через Newman после второго перезапуска. Успешны 15 запросов и 23 проверки, включая ответы 400, 404 и 409. В списке после проверки присутствуют заявки в состояниях InProgress, Closed и Cancelled. В OpenAPI операция DELETE отсутствует.
