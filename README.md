# 🔧 Система заявок на ремонт насосного оборудования

**ЛР7 · Каркас ASP.NET Core Web API**<br>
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
| ЛР8–ЛР13 | Последующие работы курса | Будут добавляться в этот же репозиторий |

## Запуск сервера ЛР7

Нужен .NET SDK 10. Проверено на версии 10.0.405. Из корня репозитория выполните команды

```bash
cd backend
dotnet restore
dotnet run
```

Профиль `http` запускает API в среде Development по адресу `http://localhost:5000`. Оставьте терминал открытым.

1. Откройте [Swagger](http://localhost:5000/swagger). После перенаправления на [страницу Swagger UI](http://localhost:5000/swagger/index.html) видны два GET-маршрута. Выберите `/health`, затем **Try it out** и **Execute**.
2. Отдельно откройте [GET /health](http://localhost:5000/health). Ожидается HTTP `200` и текст `ok`. Это проверка доступности процесса (liveness). Она не проверяет создание заявки или сохранение данных.
3. Откройте [GET /info](http://localhost:5000/info). В JSON должны быть имя приложения, среда `Development` и пометка «ЛР7».

Для остановки нажмите Ctrl+C. В ЛР7 Vue работает отдельно. Данные заявок пока хранятся в памяти клиентского mock и пропадают после перезапуска клиента или перезагрузки вкладки. Серверное создание заявок появится в ЛР8.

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
├── frontend/
└── docs/
    ├── reports/
    │   ├── lab-04.md
    │   ├── new.png
    │   ├── lab-05.md
    │   ├── lab-05-error.png
    │   ├── lab-06.md
    │   ├── ok6.jpg
    │   ├── fail6.jpg
    │   ├── offline6.jpg
    │   └── lab-07.md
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
- [Официальный репозиторий материалов курса](https://github.com/martitrofan/ris-web-labs-2026)
- [Пример проекта лабораторных](https://github.com/martitrofan/labs_samples)
