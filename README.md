# 🔧 Система заявок на ремонт насосного оборудования

**ЛР13 · Предзащита**<br>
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

## Развёртывание ЛР13 с нуля

[Критерии приёмки](docs/acceptance-check.md) · [Снимки и результаты](docs/reports/lab-13.md) · [Демо на 7 минут](docs/predefense-check.md) · [Записка](docs/kursovaya-zapiska.md) · [Известные ограничения](docs/known-defects.md)

| Компонент | Проверенные версии | Адрес |
|---|---|---|
| Клиент | Node.js 22.23.5, npm 10.9.9, Vue 3.5.48, Vite 7.3.8 | [Вход](http://localhost:5173/login) |
| API | .NET SDK 10.0.405, ASP.NET Core 10, EF Core 10.0.16, Npgsql EF Core 10.0.4 | [Swagger](http://localhost:5000/swagger) |
| База | PostgreSQL 17.12 | Локальный экземпляр, порт 5432, база `course_repairs_13` |

Команды приведены для Bash. Нужны запущенный PostgreSQL, `createdb` и `psql` в PATH, локальная роль с правом создать базу, .NET SDK и Node.js с npm. Для чистой проверки возьмите свежую копию `main` через `git clone https://github.com/theruziev19/ris-web-2026_Ruziev_Rustam.git` с доступом на чтение. Откройте два терминала в корне клонированного репозитория. Если оболочка — zsh, выполните `bash` в каждом терминале.

### Терминал 1. База и API

Один раз создайте пустую учебную базу. Если база уже создана для ЛР13, пропустите `createdb`. Для локального сокета укажите его каталог вместо localhost в `PGHOST` ещё до запуска `createdb`. В командах ниже замените `postgres` именем своей локальной роли. Для входа по паролю утилиты PostgreSQL запросят его интерактивно.

```bash
export PGHOST=localhost PGPORT=5432 PGUSER=postgres PGDATABASE=course_repairs_13
createdb course_repairs_13
cd backend
dotnet restore
export PATH="$PATH:$HOME/.dotnet/tools"
if ! command -v dotnet-ef >/dev/null; then
  dotnet tool install --global dotnet-ef --version 10.0.16
fi
dotnet ef --version
```

Проверьте версию инструмента. Для обновления старой версии используйте `dotnet tool update --global dotnet-ef --version 10.0.16`.

В том же терминале задайте строку подключения для ключа `ConnectionStrings:Default`. При запросе введите строку по образцу `Host=localhost;Port=5432;Database=course_repairs_13;Username=postgres;Password=<локальный пароль>` со своими значениями. При использовании локального сокета укажите его каталог вместо localhost в `PGHOST` и `Host`. Для peer-аутентификации используйте свою роль и опустите параметр Password. Не записывайте строку в репозиторий.

```bash
IFS= read -rs -p "Строка подключения Npgsql: " ConnectionStrings__Default
echo
export ConnectionStrings__Default
dotnet ef database update
```

Миграции `InitialCreate` и `UserLogin` создают таблицы и учебные справочники. Скрипты ЛР9 в этой базе запускать не нужно. Для первого запуска в Development задайте отдельный общий учебный пароль длиной 12–256 символов для входа в Vue. Введите одну строку, содержащую хотя бы один непробельный символ. Не используйте пароль от базы.

```bash
IFS= read -rs -p "Учебный пароль: " labpass
echo
if [[ -n "$labpass" ]]; then
  Lab11__Password="$labpass" dotnet run
else
  echo "Пароль пуст. Повторите ввод для первого запуска."
fi
unset labpass
```

[Инициализатор](backend/Auth/TrainingAccounts.cs) заполняет только пустые учётные записи. При ошибке длины повторите ввод и запуск. Если пароли уже сохранены, повторная передача переменной их не меняет. Для чистого прогона используйте новую базу, поменяв имя в командах и строке подключения. Для следующих запусков в том же терминале достаточно `dotnet run`. В новом терминале заново задайте строку подключения. Оставьте API работающим. Проверьте [Swagger](http://localhost:5000/swagger/index.html), [сведения о версии](http://localhost:5000/info) и [доступность процесса](http://localhost:5000/health). Ответ `200 ok` на `GET /health` подтверждает только liveness. Запись в базу проверяется отдельно.

### Терминал 2. Vue

```bash
cd frontend
npm install
cp -n .env.example .env
npm run dev -- --strictPort
```

Если `.env` уже был, проверьте две строки и перезапустите Vite после правки.

```dotenv
VITE_USE_MOCK=false
VITE_API_BASE_URL=http://localhost:5000
```

Откройте [http://localhost:5173/login](http://localhost:5173/login). В Development API разрешает CORS с cookie только для `http://localhost:5173`. Используйте localhost в обоих адресах. Вход через HttpOnly cookie действует 30 минут. Клиент отправляет запросы с `credentials: 'include'`. Для проверки сборки выполните `npm run build` в `frontend`.

### Учебные логины и проверка одной заявки

| Логин | Роль |
|---|---|
| `dispatcher` | Диспетчер № 3 |
| `engineer` | Иван Орлов, инженер № 5 |
| `engineer17`, `engineer18` | Другие инженеры № 17 и 18 |
| `chief` | Главный инженер, доступ на чтение |

1. Войдите как `dispatcher`. В DevTools откройте Network → Fetch/XHR. Через «Новая заявка» введите тему «Падение давления на насосе Н-13», выберите «№ 7 · Машинный зал» и укажите описание «Давление на выходе ниже нормы. Проверить герметичность соединений». Создайте заявку.
2. Запишите `id` и `number` из строки и из Response запроса `POST /api/repair-requests` с кодом `201`. Нажмите на тему, выберите «Иван Орлов» и нажмите «Назначить». Инженер появится в карточке, статус останется «Новая».
3. Выйдите, войдите как `engineer`, раскройте ту же заявку и нажмите «Взять в работу». После `PATCH /status` должен появиться статус «В работе». Затем [проверьте отказы](docs/acceptance-check.md) при создании без входа (401) и при попытке другого инженера изменить ту же заявку (403).
4. Выйдите из аккаунта другого инженера. В первом терминале остановите только API через Ctrl+C. Подставьте **свой** id вместо 1. Выполните запрос и снова запустите API с прежней строкой подключения.

```bash
psql -X -d course_repairs_13 -c "SELECT id, number, title, status, assignee_user_id FROM repair_requests WHERE id = 1;"
dotnet run
```

5. Войдите снова как `engineer` и сравните номер, id, инженера и статус с результатом SQL. Для запроса одной записи откройте `http://localhost:5000/api/repair-requests/1` в том же браузере, заменив 1 своим id.

Назначение и начало работ доступны в UI. Завершение и отмена пока выполняются через Swagger. Остальные ограничения и способы проверки собраны в [списке дефектов](docs/known-defects.md).

## Материалы прошлых работ

- ЛР6. Для отдельной демонстрации mock используйте `VITE_USE_MOCK=true`. После проверки верните `false` и перезапустите клиент.
- ЛР8. [Коллекция без входа](docs/api-collection/repair-requests.postman_collection.json) относится к версии до добавления авторизации. В ЛР8 сервер хранил заявки в памяти, и после перезапуска они исчезали. Начиная с ЛР10 данные сохраняет PostgreSQL.
- ЛР9. [SQL-скрипты](db/) рассчитаны на отдельную базу `course_repairs`. Создайте её через `createdb course_repairs`. Из корня выполните `psql -X -v ON_ERROR_STOP=1 -d course_repairs -f db/schema.sql`, затем аналогично `db/seed.sql` и `db/queries.sql`. **Повторный запуск schema.sql удаляет учебные таблицы и их данные.** Для чтения запускайте только `queries.sql`.
- ЛР11. В [коллекции проверки прав](docs/api-collection/lab-11.postman_collection.json) задайте локальную переменную окружения Postman `labPassword`. Очистите cookie localhost в Postman до начала прогона и запустите запросы по порядку. Коллекция создаёт собственную заявку.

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
| ЛР12 | Сквозная сборка | [Отчёт](docs/reports/lab-12.md) · [Приёмка](docs/acceptance-check.md) · [Дефекты](docs/known-defects.md) |
| ЛР13 | Предзащита | [Отчёт](docs/reports/lab-13.md) · [План и очные проверки](docs/predefense-check.md) · [Пояснительная записка](docs/kursovaya-zapiska.md) |

## 🗂 Документы ЛР1

- [Заявка на тему](docs/project-proposal.md)
- [Техническое задание](docs/lab-01-requirements.md)

## 🗂 Документы ЛР2

1. [Архитектура и пример создания заявки](docs/architecture.md)
2. [ER-диаграмма, связи и проверка 3НФ](docs/data-model.md)
3. [Контракт API и переходы между статусами](docs/api-contract.md)
4. [Матрица требований и сценарий проверки](docs/requirements-matrix.md)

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
- [Методичка ЛР12](https://martitrofan.github.io/ris-web-labs-2026/#/labs/12/method)
- [Методичка ЛР13](https://martitrofan.github.io/ris-web-labs-2026/#/labs/13/method)
- [Официальный репозиторий материалов курса](https://github.com/martitrofan/ris-web-labs-2026)
- [Пример проекта лабораторных](https://github.com/martitrofan/labs_samples)
