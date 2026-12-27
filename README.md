# 🔧 Система заявок на ремонт насосного оборудования

**ЛР11 · Вход и права**<br>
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
| ЛР11 | Вход и права | [Матрица ролей](docs/role-matrix.md) · [Отчёт](docs/reports/lab-11.md) · [Коллекция](docs/api-collection/lab-11.postman_collection.json) |
| ЛР12–ЛР13 | Последующие работы курса | Будут добавляться в этот же репозиторий |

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

## Запуск сервера с PostgreSQL · ЛР10–ЛР11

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
```

Миграции и API используют одну переменную в текущем терминале. При открытии нового терминала задайте её заново. Не сохраняйте строку подключения в файлах репозитория.

Миграция [InitialCreate](backend/Migrations/) уже включена в проект. Она создаёт таблицы, три участка и пять пользователей. Для этой базы не запускайте скрипты пересоздания и заполнения из ЛР9. При изменении модели добавьте новую миграцию и примените её через `dotnet ef database update`.

### Учебные аккаунты ЛР11

Для входа выбрана cookie ASP.NET Core. Браузер отправляет её автоматически, а Vue получает текущего пользователя через `GET /api/auth/me`. Срок сеанса — 30 минут. Запуск по HTTP предназначен только для локального Development.

Если база ЛР10 уже есть, пропустите `createdb`. Укажите строку подключения, выполните `dotnet ef database update` и убедитесь, что применена миграция `UserLogin`. При первом запуске задайте общий учебный пароль от 12 до 256 символов только для этого стенда. Используйте Bash в том же терминале, где задана строка подключения.

```bash
read -rs -p "Учебный пароль ЛР11: " labpass
echo
Lab11__Password="$labpass" dotnet run
unset labpass
```

В режиме Development [инициализатор](backend/Auth/TrainingAccounts.cs) создаёт логины и хеши для пяти пользователей с пустыми полями входа. Существующие пароли сохраняются. При последующих запусках достаточно `dotnet run` с заданной строкой подключения.

| Логин | Роль | Действия |
|---|---|---|
| `dispatcher` | Диспетчер № 3 | Создание заявки и назначение инженера |
| `engineer`, `engineer17`, `engineer18` | Инженеры № 5, 17 и 18 | Чтение и смена статуса своих заявок |
| `chief` | Главный инженер № 19 | Просмотр всех заявок |

Профиль `http` запускает API в среде Development по адресу `http://localhost:5000`. Оставьте терминал открытым.

1. Откройте [Swagger](http://localhost:5000/swagger). После перенаправления на [страницу Swagger UI](http://localhost:5000/swagger/index.html) видны служебные маршруты и операции с заявками. Выберите `/health`, затем **Try it out** и **Execute**.
2. Отдельно откройте [GET /health](http://localhost:5000/health). Ожидается HTTP `200` и текст `ok`. Это проверка доступности процесса (liveness). Она не проверяет создание заявки или сохранение данных.
3. Откройте [GET /info](http://localhost:5000/info). В JSON должны быть имя приложения, среда `Development` и пометка «ЛР11».

Для проверки сохранности войдите как `dispatcher` через `POST /api/auth/login` в Swagger с полями `login` и `password`. Затем создайте заявку через Swagger и запишите `id`, `number` и `title` из ответа. Остановите API через Ctrl+C. Снова выполните `dotnet run` в том же терминале и откройте `GET /api/repair-requests/{id}`. Все три значения должны совпасть. Заявки и изменения обоих PATCH сохраняются в PostgreSQL. Vue использует тот же локальный API.

## Проверка REST API и прав ЛР11

Импортируйте [коллекцию ЛР11](docs/api-collection/lab-11.postman_collection.json) в Postman. В локальном окружении создайте переменную `labPassword` с тем же учебным паролем. Не экспортируйте её. Очистите cookie для localhost в Postman перед первым запросом и оставьте обработку cookie включённой. Запустите всю коллекцию через Run. Она создаёт учебную заявку, проверяет отказы 401 и 403, назначает инженера и проверяет его доступ. [Коллекция ЛР8](docs/api-collection/repair-requests.postman_collection.json) относится к версии до добавления входа.

| Запрос | Тело | Результат |
|---|---|---|
| `GET /api/repair-requests` | Нет | `200`, до первого создания пустой массив `[]` |
| `POST /api/repair-requests` | `{"title":"Вибрация насоса","siteId":2,"description":"Стук при запуске насоса"}` | `201`, адрес в `Location`, поля `id`, `number`, `status: New`, `assigneeUserId: null` |
| `GET /api/repair-requests/{id}` | Нет | `200` или `404` |
| `PATCH /api/repair-requests/{id}/assignee` | `{"assigneeUserId":5}` | `200`, статус сохраняется |
| `PATCH /api/repair-requests/{id}/status` | `{"status":"InProgress"}` | `200`, без назначения `409` |

Учебные участки имеют номера 2, 4 и 7. Автор определяется по текущему сеансу. Для назначения доступны инженеры 5, 17 и 18. После назначения допустим переход `New → InProgress`, затем `Closed` либо `Cancelled` с непустой `cancellationReason`. Завершённые заявки нельзя переназначить или открыть повторно.

## Запуск клиента ЛР11

Проверено на Node.js 22.23.5 с npm. В корне репозитория выполните команды

```bash
cd frontend
npm install
cp -n .env.example .env
npm run dev
```

Для существующего `.env` установите `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`. После изменения перезапустите Vite. Для текущей лабораторной используйте именно [http://localhost:5173/login](http://localhost:5173/login). В режиме Development API разрешает запросы с этого адреса. Откройте второй терминал для клиента, пока в первом запущен сервер.

1. Войдите как `dispatcher` и создайте заявку. Нажмите на тему в списке, чтобы увидеть описание.
2. Нажмите «Выйти». Войдите как инженер. В списке будут только его заявки.
3. Назначение, смену статуса и отказы сервера проверьте через Swagger или коллекцию ЛР11 по [матрице ролей](docs/role-matrix.md).

Сборка клиента — `npm run build`. Для отдельной демонстрации ЛР6 можно включить `VITE_USE_MOCK=true`. В этом режиме данные временные и учебная форма входа не обращается к API. Для проверки прав ЛР11 верните `false`.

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
    │   ├── repair-requests.postman_collection.json
    │   └── lab-11.postman_collection.json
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
    │   ├── lab-10.md
    │   ├── lab-11.md
    │   ├── lab-11-network.jpg
    │   └── lab-11-description.png
    ├── role-matrix.md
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
- [Методичка ЛР11](https://martitrofan.github.io/ris-web-labs-2026/#/labs/11/method)
- [Официальный репозиторий материалов курса](https://github.com/martitrofan/ris-web-labs-2026)
- [Пример проекта лабораторных](https://github.com/martitrofan/labs_samples)
