# Приёмка ЛР13 после исправления запуска

[Критерии ЛР1](lab-01-requirements.md) · [Запуск](../README.md) · [Отчёт ЛР12](reports/lab-12.md) · [Отчёт ЛР13](reports/lab-13.md)

27.12.2026. В новой базе `course_repairs_13` коллекция прав создала служебную запись 1. Для повторной приёмки через Vue создана **НР-1001, id 2**. При своём прогоне взять id из ответа POST. Базовый путь запросов — `/api/repair-requests`.

| Критерий | Дано | Когда | Тогда | Факт в UI и Network | После рестарта |
|---|---|---|---|---|---|
| Создать | Вошёл диспетчер, участок 7 есть | Отправить форму «Новая заявка» | 201, номер, New без исполнителя | [POST 201](reports/lab-13-status.png), [ответ и журнал](reports/lab-13-network.png) — 2, НР-1001, New | Тот же id, номер, тема и участок |
| Назначить | Заявка 2 в New | Выбрать Ивана Орлова и нажать «Назначить» | Сохранить № 5 без смены статуса | [Карточка](reports/lab-13-assigned.png), `PATCH /2/assignee` → 200, `assigneeUserId=5`, New | Инженер № 5 сохранился |
| В работу | Вошёл назначенный инженер № 5 | Нажать «Взять в работу», затем проверить запрет для № 17 | InProgress, чужое изменение отклонено | [Журнал](reports/lab-13-working.png), `PATCH /2/status` → 200, повтор от № 17 с Closed → 403 | [Карточка](reports/lab-13-restart.png), `GET /2` → 200, InProgress |

## Сверка в PostgreSQL

В отдельном терминале с теми же PGHOST, PGPORT, PGUSER и PGDATABASE запустить `psql -X`. Повторять запрос после каждого действия, заменив 2 своим id.

```sql
SELECT id, number, site_id, created_by_user_id,
       coalesce(assignee_user_id::text, 'NULL') AS assignee, status
FROM repair_requests WHERE id = 2;
```

| Момент чтения | id | number | site_id | created_by_user_id | assignee | status |
|---|---:|---|---:|---:|---|---|
| Создание | 2 | НР-1001 | 7 | 3 | NULL | New |
| Назначение | 2 | НР-1001 | 7 | 3 | 5 | New |
| Начало работы | 2 | НР-1001 | 7 | 3 | 5 | InProgress |
| После отказов | 2 | НР-1001 | 7 | 3 | 5 | InProgress |
| После перезапуска API | 2 | НР-1001 | 7 | 3 | 5 | InProgress |

## Как повторить отказы и проверить сохранность

1. Выйти через Vue. В том же профиле браузера открыть [Swagger](http://localhost:5000/swagger), выбрать POST, Try it out и отправить корректное тело из [отчёта](reports/lab-13.md). Ожидается [401](reports/lab-13-guest.png). Список остаётся прежним.
2. Войти в Vue как `engineer17`. Заявки инженера № 5 в его списке нет. В Swagger выполнить `PATCH /api/repair-requests/{id}/status` для проверяемого id с `{"status":"Closed"}`. Ожидается [403](reports/lab-13-forbidden.png). Для назначенного инженера такой переход разрешён. Простое чтение чужой записи даёт 404.
3. Сравнить SELECT до и после остановки API через Ctrl+C и запуска `dotnet run` в `backend`. Войти как `engineer`, обновить журнал и открыть `http://localhost:5000/api/repair-requests/2` со своим id. В проверке ЛР13 JSON совпал целиком с ответом на начало работ, включая время начала. PostgreSQL продолжал работать.
