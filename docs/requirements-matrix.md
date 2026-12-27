# ЛР2. Матрица требований

Матрица связывает три критерия приёмки из [ТЗ ЛР1](lab-01-requirements.md) с [моделью данных](data-model.md) и [операциями API](api-contract.md). Проверки выполняются по порядку на одной заявке.

| Критерий и требования ЛР1 | Сущности и поля | Запрос | Ожидаемый результат |
|---|---|---|---|
| 1. Создание · ФТ-1, ФТ-2, ФТ-10 | `RepairRequest.title`, `description`, `siteId` → `Site.id`, `createdByUserId`, `id`, `number`, `status`, `assigneeUserId` | Диспетчер отправляет `POST /api/repair-requests` с [данными насоса Н-4](architecture.md) | `201`, заявка видна в списке. Есть уникальные `id` и `number`, статус `New`, исполнитель `null`. С неизвестным участком — `400`, новой записи нет. |
| 2. Назначение · ФТ-3, ФТ-11 | `RepairRequest.assigneeUserId` → `User.id`, `User.role`, `RepairRequest.status` | Диспетчер отправляет `PATCH /api/repair-requests/{id}/assignee` с `{"assigneeUserId":17}` | `200`, карточка показывает инженера 17, статус остаётся `New`. Если добавить в тело `status`, ответ `400`, изменения не сохраняются. |
| 3. Перевод в работу · ФТ-6, ФТ-8 | `RepairRequest.assigneeUserId`, `status`, `startedAt` | Инженер 17 отправляет `PATCH /api/repair-requests/{id}/status` с `{"status":"InProgress"}`. Затем инженер 18 пытается отправить `{"status":"Closed"}` тем же методом. | Первый ответ `200`, в списке и карточке виден `InProgress`, время начала заполнено. Второй ответ `403`, статус остаётся `InProgress`. |

Вместо `{id}` подставляют значение из ответа на первый запрос. После каждого шага результат проверяют через `GET /api/repair-requests` и `GET /api/repair-requests/{id}` от имени диспетчера. В третьем шаге выбран допустимый переход в `Closed`, чтобы проверить именно отказ по правам.
