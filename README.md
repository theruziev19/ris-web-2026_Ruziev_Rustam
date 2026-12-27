# 🔧 Система заявок на ремонт насосного оборудования

**ЛР10 · EF Core и PostgreSQL**<br>
КГЭУ · РИС и Web · семестр 1, 2026/2027

> ⚠️ **Статус темы:** запас, ждём утверждения преподавателем. Временная тема — заявки на ремонт насосного оборудования энергопредприятия.

---

## 👤 Автор

| ФИО | Группа | GitHub |
|---|---|---|
| Рузиев Рустам Валерьевич | ТРИС-3-23 | [@theruziev19](https://github.com/theruziev19) |

## 🎯 О проекте

Учебная система для регистрации неисправностей насосного оборудования на станции № 1, назначения инженера и отслеживания хода ремонта.

| Элемент | Решение |
|---|---|
| Главная запись | Заявка на ремонт насосного оборудования |
| Справочник | Производственные участки, связь через `siteId` |
| Роли | Диспетчер создаёт и назначает; инженер меняет статусы назначенных заявок |
| Статусы | `New` → `InProgress` → `Closed` или `Cancelled` |
| Стек курса | Vue 3 · ASP.NET Core · PostgreSQL |

## 📚 Лабораторные

| № | Работа | Материалы / статус |
|---|---|---|
| ЛР0 | Git и GitHub | Репозиторий создан; README содержит данные автора |
| ЛР1 | Анализ и требования | Черновики ниже; тема ждёт утверждения |
| ЛР2 | Архитектура и модель данных | Документы подготовлены к проверке |
| ЛР3 | Vue 3 и JavaScript | [Клиент](frontend/) подготовлен к проверке |
| ЛР4 | Компоненты и маршруты Vue | [Отчёт и проверка](docs/reports/lab-04.md) |
| ЛР5 | Форма и список в памяти | [Проверка формы и сброса данных](docs/reports/lab-05.md) |
| ЛР6 | Клиент API и mock | [Отчёт и снимки Network](docs/reports/lab-06.md) |
| ЛР7 | Каркас ASP.NET Core Web API | [Отчёт и проверка доступности](docs/reports/lab-07.md) |
| ЛР8 | REST API и данные в памяти | [Отчёт](docs/reports/lab-08.md) · [Коллекция Postman](docs/api-collection/repair-requests.postman_collection.json) |
| ЛР9 | PostgreSQL и SQL | [Скрипты](db/) · [Отчёт с результатами](docs/reports/lab-09.md) |
| ЛР10 | EF Core и PostgreSQL | [Миграции](backend/Migrations/) · [Отчёт и рестарт-тест](docs/reports/lab-10.md) |
| ЛР11–ЛР13 | Последующие работы курса | Будут добавляться в этот же репозиторий |

## PostgreSQL и SQL · ЛР9

Для запуска нужны работающий PostgreSQL, утилиты `createdb` и `psql` и право создать учебную базу. Проверено на PostgreSQL 17.12. Используйте локальную учётную запись PostgreSQL. Если утилита запрашивает пароль, введите его в терминале.

Из корня репозитория один раз создайте отдельную базу.

```bash
createdb course_repairs
```

Если база с таким именем уже существует, сначала убедитесь, что она предназначена только для этой работы. **Повторный запуск `schema.sql` удаляет таблицы `repair_requests`, `users` и `sites` вместе с их данными** и создаёт их заново. Скрипт проверяет имя базы, работает в схеме `public` и не использует `CASCADE`.

```bash
psql -X -v ON_ERROR_STOP=1 -d course_repairs -f db/schema.sql
psql -X -v ON_ERROR_STOP=1 -d course_repairs -f db/seed.sql
psql -X -v ON_ERROR_STOP=1 -d course_repairs -f db/queries.sql
```

Для повторного просмотра результатов запускайте только `queries.sql`. Он показывает новые заявки, журнал участка № 7, названия участков для всех заявок и количество заявок по статусам. Для проверки сохранности данных перезапустите свой учебный экземпляр PostgreSQL и снова выполните только последнюю команду.

В ЛР9 SQL выполняется отдельно от клиента и API. Для API с ЛР10 используется отдельная база `course_repairs_ef`. [Отчёт](docs/reports/lab-09.md) содержит результаты четырёх запросов и отдельную проверку недопустимого статуса.

## Запуск сервера с PostgreSQL · ЛР10

Проверено на .NET SDK 10.0.405, EF Core 10.0.16, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4 и PostgreSQL 17.12. Запустите PostgreSQL. Из корня репозитория один раз создайте пустую учебную базу и восстановите зависимости.

```bash
createdb course_repairs_ef
cd backend
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef --version
```

Если `dotnet-ef` уже установлен, проверьте его версию и при необходимости используйте `dotnet tool update --global dotnet-ef --version 10.0.16`. Убедитесь, что каталог инструментов .NET входит в `PATH`.

Для `ConnectionStrings:Default` задайте переменную среды `ConnectionStrings__Default`. В Bash следующая команда запрашивает строку без отображения ввода. Введите полную локальную строку Npgsql для базы `course_repairs_ef` с параметрами Host, Port, Database, Username и при необходимости Password. Для PowerShell можно использовать `$env:ConnectionStrings__Default = Read-Host -MaskInput` в PowerShell 7.1 или новее.

```bash
read -rs -p "Строка подключения Npgsql: " ConnectionStrings__Default
echo
export ConnectionStrings__Default
dotnet ef database update
dotnet run
```

Обе команды используют одинаковую переменную в текущем терминале. При открытии нового терминала задайте её заново. Не сохраняйте строку подключения в файлах репозитория.

Миграция [InitialCreate](backend/Migrations/) уже включена в проект. Она создаёт таблицы, три участка и пять пользователей. Для этой базы не запускайте скрипты пересоздания и заполнения из ЛР9. При изменении модели добавьте новую миграцию и примените её через `dotnet ef database update`.

Профиль `http` запускает API в среде Development по адресу `http://localhost:5000`. Оставьте терминал открытым.

1. Откройте [Swagger](http://localhost:5000/swagger). После перенаправления на [страницу Swagger UI](http://localhost:5000/swagger/index.html) видны служебные маршруты и операции с заявками. Выберите `/health`, затем **Try it out** и **Execute**.
2. Отдельно откройте [GET /health](http://localhost:5000/health). Ожидается HTTP `200` и текст `ok`. Это проверка доступности процесса (liveness). Она не проверяет создание заявки или сохранение данных.
3. Откройте [GET /info](http://localhost:5000/info). В JSON должны быть имя приложения, среда `Development` и пометка «ЛР10».

Для проверки сохранности создайте заявку через Swagger и запишите `id`, `number` и `title` из ответа. Остановите API через Ctrl+C. Снова выполните `dotnet run` в том же терминале и откройте `GET /api/repair-requests/{id}`. Все три значения должны совпасть. Заявки и изменения обоих PATCH сохраняются в PostgreSQL. Vue пока использует отдельный mock.

## Проверка REST API ЛР8–ЛР10

Импортируйте [коллекцию](docs/api-collection/repair-requests.postman_collection.json) в Postman. Запустите всю коллекцию через Run в исходном порядке. Переменная `baseUrl` уже равна `http://localhost:5000`. После каждого успешного POST тест сохраняет полученный `id` для следующих запросов.

| Запрос | Тело | Результат |
|---|---|---|
| `GET /api/repair-requests` | Нет | `200`, до первого создания пустой массив `[]` |
| `POST /api/repair-requests` | `{"title":"Вибрация насоса","siteId":2,"description":"Стук при запуске насоса"}` | `201`, адрес в `Location`, поля `id`, `number`, `status: New`, `assigneeUserId: null` |
| `GET /api/repair-requests/{id}` | Нет | `200` или `404` |
| `PATCH /api/repair-requests/{id}/assignee` | `{"assigneeUserId":5}` | `200`, статус сохраняется |
| `PATCH /api/repair-requests/{id}/status` | `{"status":"InProgress"}` | `200`, без назначения `409` |

Учебные участки имеют номера 2, 4 и 7. Автором считается диспетчер с `id = 3`. Для назначения доступны инженеры 5, 17 и 18. После назначения допустим переход `New → InProgress`, затем `Closed` либо `Cancelled` с непустой `cancellationReason`. Завершённые заявки нельзя переназначить или открыть повторно.

## Запуск клиента ЛР3–ЛР6

Проверено на Node.js 22.23.5 с npm. В корне репозитория выполните команды

```bash
cd frontend
npm install
cp -n .env.example .env
npm run dev
```

Открыть адрес Vite, обычно `http://localhost:5173`. Для проверки сборки в каталоге `frontend` выполните `npm run build`.

- [Заявки](http://localhost:5173/) — `/`. В журнале шесть примеров со статусами `New`, `InProgress`, `Closed` и `Cancelled`. Найдите НР-0104 и нажмите на тему, чтобы прочитать описание.
- [Создать](http://localhost:5173/new) — `/new`. Введите тему, выберите участок и опишите поломку. Новая заявка появится первой в журнале. Перезагрузка страницы восстановит исходные примеры.
- [Вход](http://localhost:5173/login) — `/login`. Используйте вымышленные значения. Форма возвращает к списку без отправки данных и проверки пароля.

По умолчанию включён локальный mock с задержкой 500 мс. Для Windows скопируйте `.env.example` в `.env` вручную, если файла ещё нет. После изменения настроек перезапустите Vite.

- `VITE_USE_MOCK=false` включает HTTP-запросы к `VITE_API_BASE_URL` (по умолчанию `http://localhost:5000`). Нужен отдельный сервер с маршрутом `/api/repair-requests`.
- `VITE_FORCE_500=true` в режиме mock позволяет проверить отказ при создании. Для обычной работы верните `false`.

## 🗂 Документы ЛР1

- [Заявка на тему](docs/project-proposal.md)
- [Техническое задание](docs/lab-01-requirements.md)

## 🗂 Документы ЛР2

1. [Архитектура и пример создания заявки](docs/architecture.md)
2. [ER-диаграмма, связи и проверка 3НФ](docs/data-model.md)
3. [Контракт API и переходы между статусами](docs/api-contract.md)
4. [Матрица требований и сценарий проверки](docs/requirements-matrix.md)

## 🧱 Структура сейчас

```text
.
├── README.md
├── backend/
├── db/
│   ├── schema.sql
│   ├── seed.sql
│   └── queries.sql
├── frontend/
└── docs/
    ├── api-collection/
    │   └── repair-requests.postman_collection.json
    ├── reports/
    │   ├── lab-04.md
    │   ├── new.png
    │   ├── lab-05.md
    │   ├── lab-05-error.png
    │   ├── lab-06.md
    │   ├── ok6.jpg
    │   ├── fail6.jpg
    │   ├── offline6.jpg
    │   ├── lab-07.md
    │   ├── lab-08.md
    │   ├── lab-08-log.png
    │   ├── lab-09.md
    │   └── lab-10.md
    ├── project-proposal.md
    ├── lab-01-requirements.md
    ├── architecture.md
    ├── data-model.md
    ├── api-contract.md
    └── requirements-matrix.md
```

## 🔗 Материалы курса

- [Методичка ЛР1](https://martitrofan.github.io/ris-web-labs-2026/#/labs/01/method)
- [Методичка ЛР2](https://martitrofan.github.io/ris-web-labs-2026/#/labs/02/method)
- [Методичка ЛР3](https://martitrofan.github.io/ris-web-labs-2026/#/labs/03/method)
- [Методичка ЛР4](https://martitrofan.github.io/ris-web-labs-2026/#/labs/04/method)
- [Методичка ЛР5](https://martitrofan.github.io/ris-web-labs-2026/#/labs/05/method)
- [Методичка ЛР6](https://martitrofan.github.io/ris-web-labs-2026/#/labs/06/method)
- [Методичка ЛР7](https://martitrofan.github.io/ris-web-labs-2026/#/labs/07/method)
- [Методичка ЛР8](https://martitrofan.github.io/ris-web-labs-2026/#/labs/08/method)
- [Методичка ЛР9](https://martitrofan.github.io/ris-web-labs-2026/#/labs/09/method)
- [Методичка ЛР10](https://martitrofan.github.io/ris-web-labs-2026/#/labs/10/method)
- [Официальный репозиторий материалов курса](https://github.com/martitrofan/ris-web-labs-2026)
- [Пример проекта лабораторных](https://github.com/martitrofan/labs_samples)
