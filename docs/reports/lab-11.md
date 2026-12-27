# ЛР11. Вход и права

Рузиев Рустам Валерьевич, ТРИС-3-23

## Вход через Vue и ASP.NET Core

[Экран входа](../../frontend/src/views/LoginView.vue) отправляет логин и пароль на `POST /api/auth/login`. [Сервер](../../backend/Controllers/AuthController.cs) проверяет хеш через ASP.NET Identity и при успешном входе выдаёт cookie `PumpStation.Session` на 30 минут. У неё установлены HttpOnly и SameSite=Strict. В режиме Development клиент на localhost:5173 обращается к API на localhost:5000 с передачей cookie. HTTP используется для локальной учебной проверки.

В Chrome неверный пароль привёл к сообщению об ошибке. После правильного входа диспетчера запросы `login` и `repair-requests` получили 200. Обновление страницы восстановило пользователя через `GET /api/auth/me`. После выхода журнал очистился, а повторное открытие списка привело на страницу входа.

![Вход и запрос списка с кодами 200 в Chrome Network](lab-11-network.jpg)

## Проверка ролей прямыми запросами

[Матрица ролей](../role-matrix.md) определяет доступ к операциям. [Контроллер](../../backend/Controllers/RepairRequestsController.cs) проверяет роль, а [сервис](../../backend/Services/RepairRequestService.cs) сравнивает `AssigneeUserId` с идентификатором из сеанса. Автор новой заявки тоже определяется по сеансу. Клиент не передаёт роль или автора.

Выполнена [коллекция Postman](../api-collection/lab-11.postman_collection.json) через Newman. Все 22 запроса и 32 проверки прошли. В этом прогоне создана заявка с id 4. При повторном запуске коллекция берёт новый идентификатор из ответа POST.

| Участник | Запрос | Фактический результат |
|---|---|---|
| Гость | POST и GET списка | 401 в обоих случаях |
| dispatcher | POST, затем PATCH /4/assignee | 201, затем 200. Исполнитель № 5, статус New |
| dispatcher | PATCH /4/status | 403 |
| engineer17 | POST и PATCH /4/assignee | 403 в обоих случаях |
| engineer17 | PATCH /4/status | 403. Заявка осталась в New |
| engineer17 | GET /4 и GET списка | 404 для чужой карточки, 200 для собственных заявок |
| engineer | GET /4 и PATCH /4/status | 200, затем 200. Статус InProgress |
| chief | GET /4, создание, назначение и смена статуса | Чтение 200, три отказа 403 |
| После выхода | POST /api/auth/logout, затем GET списка | 204, затем 401 |

Код 401 означает отсутствие подтверждённого сеанса. При 403 сервер уже установил личность, но у пользователя нет права выполнить действие. Скрытие кнопок в браузере дополняет эти проверки.

## Пароли в PostgreSQL

[Миграция UserLogin](../../backend/Migrations/20261227143435_UserLogin.cs) добавила логин, уникальный индекс и поле `password_hash`. В базе сохранились три заявки ЛР10. [Инициализатор](../../backend/Auth/TrainingAccounts.cs) использовал `PasswordHasher<User>` с отдельной солью для каждой учётной записи. Простой Base64 обратим. Формат Identity кодирует соль, параметры и результат хеширования, поэтому декодирование не раскрывает исходный пароль.

Проверка через psql без вывода самих хешей

~~~sql
SELECT count(*) AS users, count(password_hash) AS hashes,
       count(DISTINCT password_hash) AS distinct_hashes,
       min(length(password_hash)) AS min_length
FROM users;
~~~

~~~text
 users | hashes | distinct_hashes | min_length
-------+--------+-----------------+------------
     5 |      5 |               5 |         84
~~~

После перезапуска API без переменной с учебным паролем вход продолжил работать.

## Проверка вывода описания

Диспетчер создал заявку НР-1004 с описанием `<script>alert(1)</script>`. В [таблице](../../frontend/src/components/TicketTable.vue) поле выводится через `{{ item.description }}`. В Chrome проверено совпадение видимого текста с исходной строкой. В ячейке найдено 0 элементов script, зарегистрировано 0 диалогов alert.

![Описание НР-1004 отображается как текст](lab-11-description.png)
