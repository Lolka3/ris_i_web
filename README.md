# Информационная система учёта заявок на пересдачу

**Студент:** Архипов Даниил Сергеевич

**Группа:** ТРИС-2-23

**Тема:** Заявки на пересдачу (№32)

**Статус темы:** На утверждении

**Запас под ВКР:** автоматическое расписание пересдач с проверкой занятости преподавателя.

**Стек:** Vue 3, ASP.NET Core 8, PostgreSQL

## ЛР0 — Репозиторий и GitHub

Для всего курса используется один репозиторий. В README указаны ФИО и группа;
в репозитории хранятся документы, клиент, API и SQL-файлы.

Для сдачи ЛР0 проверьте, что ссылка на репозиторий открывается преподавателю,
коммит с README отправлен в GitHub через `git push`, а для приватного
репозитория преподаватель
`martitrofan` приглашён в Collaborators. Ссылку на репозиторий нужно отправить
через форму курса. Эти действия выполняются в GitHub и форме, а не в коде.

## ЛР1 — Тема и требования

Тема проекта — заявки на пересдачу, главная сущность — заявка, справочник —
дисциплина. В README указаны тема, автор, группа, стек и статус; заявка на
тему содержит сценарии, роли и запас под ВКР.

- [Заявка на тему](docs/project-proposal.md)
- [Техническое задание ЛР1](docs/lab-01-requirements.md)

## ЛР2 — Архитектура и модель данных

В `/docs` находятся четыре требуемых результата: схема трёх узлов
Vue → ASP.NET Core → PostgreSQL, ER-модель и проверка 3НФ, контракт API,
матрица соответствия требований модели и запросам. На этом этапе код ещё не
подключался к базе.

- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)

## ЛР3 — Vue: каркас и три экрана

Клиент находится в `frontend/`. На этапе ЛР3 сервер и база не требовались.
Для запуска из PowerShell в корне репозитория:

```powershell
node -v
npm -v
Set-Location frontend
npm install
npm run dev
```

Откройте адрес Vite, обычно `http://localhost:5173`. В клиенте предусмотрены
экраны списка, создания и входа.

## ЛР4 — Vue: компоненты и маршруты

В проекте один используемый роутер — `frontend/src/router.js`; общая шапка,
таблица и страницы находятся в `frontend/src/components/` и
`frontend/src/pages/`. `App.vue` оставляет шапку снаружи `router-view`, а
таблица получает данные через props.

Запустите клиент командами из ЛР3 и проверьте адреса вручную:

| Адрес | Экран |
|---|---|
| `http://localhost:5173/` | список заявок |
| `http://localhost:5173/new` | создание заявки |
| `http://localhost:5173/login` | вход |

После ввода адреса нажмите Enter и обновите страницу: каждый маршрут должен
открыть соответствующую страницу. Общий store и таблица не дублируют список
записей.

## ЛР5 — Vue: форма и список в памяти

Форма проверяет тему (5–80 символов после `trim`), положительный `disciplineId`
и описание (10–500 символов); новая запись получает `New`. В исходной версии
данные находились в общем `ticketsStore.js`, и после успеха открывался список.
Результаты первоначальной проверки — успешное создание, отказ для короткой
темы и исчезновение записи после F5 — сохранены в [отчёте ЛР5](docs/reports/lab-05.md).

Для проверки формы запустите клиент командами из ЛР3, откройте `/new` и
проверьте успешную отправку и отказ для темы короче пяти символов.

**Граница этой лабораторной:** тогда данные были только в памяти браузера и
терялись после F5. Это поведение заменено подключением API и PostgreSQL в
последующих лабораторных; в текущей версии проверка после перезапуска должна
сохранять запись.

## ЛР6 — Vue: клиент API

API-модуль клиента находится в `frontend/src/api/tickets.js`. Адрес задаётся
переменной `VITE_API_BASE_URL`; пример хранится в
[`frontend/.env.example`](frontend/.env.example). Для локальной работы:

```powershell
Set-Location frontend
if (-not (Test-Path .env)) { Copy-Item .env.example .env }
npm install
npm run dev
```

Локальный `.env` не добавляйте в Git. В ЛР6 был предусмотрен mock, но в
текущей версии он не используется: клиент вызывает API через `fetch`, поэтому
для работы со списком и формой должен быть запущен backend. В лабораторной
проверялись состояния списка
`loading / empty / data / error`, обработка HTTP 400/500 и сетевого отказа,
а также блокировка повторной отправки формы. Реализация и проверки описаны в
[отчёте ЛР6](docs/reports/lab-06.md).

## ЛР7 — ASP.NET Core: каркас Web API

Backend находится в `backend/`; HTTP-профиль использует порт `5000`.
В ЛР7 проверялись Swagger, `GET /health` и `GET /info`. `/health` подтверждает
только, что процесс отвечает, но не проверяет создание заявки или базу.

Для запуска каркаса на этапе ЛР7:

```powershell
Set-Location backend
dotnet restore
dotnet run --launch-profile http
```

Проверьте `http://localhost:5000/swagger`,
`http://localhost:5000/health` и `http://localhost:5000/info`.
Служебные сервисы зарегистрированы через DI; `/health` проверяет только
доступность процесса. Тогда заявки хранились в памяти. Текущая версия backend
использует PostgreSQL, поэтому для запуска актуального проекта сначала
выполните настройку ЛР10 или полное развёртывание ЛР12.

- [Отчёт ЛР7](docs/reports/lab-07.md)

## ЛР8 — REST: заявки и валидация

В этой лабораторной добавлены создание и чтение заявок, назначение и смена
статуса разными REST-операциями. Для запросов используются коды `201`, `400`,
`404`, `409`; неожиданный сбой возвращает безопасный `500`. На этапе ЛР8 данные
хранились в памяти, а после ЛР10 стали сохраняться в PostgreSQL.

Коллекция для проверки находится в
[Postman-коллекции](docs/api-collection/retake-requests.postman_collection.json).
В текущей версии сначала выполните `POST /api/auth/login`, чтобы получить
cookie-сессию, затем запускайте аутентифицированные запросы. На этапе ЛР8
backend запускался отдельно:

```powershell
Set-Location backend
dotnet run --launch-profile http
```

Для актуального backend сначала нужны база и User Secrets, настроенные по
ЛР10 или ЛР12. Основные endpoint:

- `GET` и `POST /api/retake-requests`;
- `GET /api/retake-requests/{id}`;
- `PATCH /api/retake-requests/{id}/claim`;
- `PATCH /api/retake-requests/{id}/status`;
- `PATCH /api/retake-requests/{id}/reset-assignment` для Admin.

Для текущего checkout перед тестированием запустите backend по инструкции
ЛР10 или ЛР12.

- [Контракт API](docs/api-contract.md)
- [Отчёт ЛР8](docs/reports/lab-08.md)

## ЛР9 — PostgreSQL и SQL

SQL-артефакты лежат в `db/`: `schema.sql`, `seed.sql` и `queries.sql`.
Создайте отдельную учебную базу и выполните команды из корня репозитория
(PowerShell):

```powershell
createdb course_retake_requests
psql -d course_retake_requests -f .\db\schema.sql
psql -d course_retake_requests -f .\db\seed.sql
psql -d course_retake_requests -f .\db\queries.sql
```

В результате выполняются запросы с фильтром, сортировкой, `JOIN` и `GROUP BY`;
закомментированный пример проверяет отказ для недопустимого статуса `Done`.
`schema.sql` пересоздаёт таблицы; используйте только отдельную базу ЛР9.
Эта SQL-база не является базой приложения и не подключается к API. Для
проверок сохраните результаты выполнения запросов в
[отчёте ЛР9](docs/reports/lab-09.md).

## ЛР10 — EF Core и PostgreSQL

Backend заменяет хранение заявок в памяти на EF Core. В Git находятся
`AppDbContext`, сущности и миграции из `backend/Migrations/`. Строка подключения
читается из User Secrets; пример без реального пароля:
[`appsettings.Development.json.example`](backend/appsettings.Development.json.example).

Для отдельной базы ЛР10 выполните из корня репозитория:

Если глобальный `dotnet-ef` версии 8.0.11 ещё не установлен, установите его
до применения миграции:

```powershell
Set-Location backend
dotnet tool install --global dotnet-ef --version 8.0.11
Set-Location ..
```

```powershell
createdb course_retake_requests_lab10
Set-Location backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_retake_requests_lab10;Username=postgres;Password=ВАШ_ЛОКАЛЬНЫЙ_ПАРОЛЬ"
dotnet user-secrets set "Auth:DemoUsers:StudentPassword" "StudentLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:TeacherPassword" "TeacherLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:OtherTeacherPassword" "OtherTeacherLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:HeadPassword" "HeadLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:AdminPassword" "admin123"
dotnet ef database update
psql -d course_retake_requests_lab10 -f ..\db\seed.sql
dotnet run --launch-profile http
```

Остановите и снова запустите API, затем повторите `GET` по созданной заявке:
тот же `id` и данные должны сохраниться. Не запускайте `db/schema.sql` на базе,
созданной миграциями.

- [Отчёт ЛР10](docs/reports/lab-10.md)

## ЛР11 — Вход и права

Вход реализован через cookie-аутентификацию. Сервер отличает `401` (пользователь
не вошёл) от `403` (пользователь вошёл, но действие ему запрещено); роль
проверяется на сервере, а не только скрытием кнопок. Пароли в базе хранятся
как хеши, `X-User-Id` не используется.

Роли и права перечислены в [матрице ролей](docs/role-matrix.md):

| Логин | Пароль для локального учебного контура | Роль | Дисциплина |
|---|---|---|---|
| `student.demo` | `StudentLab11!2026` | Студент | — |
| `teacher.demo` | `TeacherLab11!2026` | Преподаватель | Математический анализ |
| `teacher.other` | `OtherTeacherLab11!2026` | Преподаватель | Теория вероятностей |
| `head.demo` | `HeadLab11!2026` | Зав. кафедрой | — |
| `admin` | `admin123` | Администратор | — |

Для проверки войдите через `/login`, проверьте, что преподаватель видит только
свою дисциплину, а зав. кафедрой и Admin — обе. Гость не может создать заявку
(401), а попытка выполнить чужое действие запрещена (403). Вставьте
`<script>alert(1)</script>` в описание: текст должен отобразиться без выполнения
скрипта. Пароли предназначены только для локального учебного контура.

- [Отчёт ЛР11](docs/reports/lab-11.md)

## ЛР12 — Сквозная сборка

В этой лабораторной клиент, API и PostgreSQL разворачиваются вместе. Проверяется
одна запись: она создаётся через UI, имеет одинаковый `id` в UI, ответе Network
и PostgreSQL, а после перезапуска API остаётся в базе.

Артефакты проверки:

- [Приёмочная проверка](docs/acceptance-check.md)
- [Известные дефекты и места проверки критериев](docs/known-defects.md)
- [Отчёт ЛР12](docs/reports/lab-12.md)

### Требования и конфигурация

- Node.js `22.18+` или `24.12+` (по `frontend/package.json`);
- .NET SDK 8;
- PostgreSQL 17 или совместимая поддерживаемая версия;
- `psql` в `PATH`.

Команды ниже предназначены для PowerShell из корня репозитория, если не
указан иной каталог. Для сквозного запуска используйте отдельную пустую базу
`course_retake_requests_lab12`. Не запускайте на ней `db/schema.sql`: он
предназначен для отдельного SQL-упражнения ЛР9.

### Создание базы, User Secrets и миграции

Если `dotnet-ef` версии 8.0.11 не установлен глобально, установите его до
применения миграций:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
```

```powershell
createdb course_retake_requests_lab12
Set-Location backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_retake_requests_lab12;Username=postgres;Password=ВАШ_ЛОКАЛЬНЫЙ_ПАРОЛЬ"
dotnet user-secrets set "Auth:DemoUsers:StudentPassword" "StudentLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:TeacherPassword" "TeacherLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:OtherTeacherPassword" "OtherTeacherLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:HeadPassword" "HeadLab11!2026"
dotnet user-secrets set "Auth:DemoUsers:AdminPassword" "admin123"
dotnet ef database update
Set-Location ..
psql -d course_retake_requests_lab12 -f .\db\seed.sql
```

`UserSecretsId` уже настроен в `backend/backend.csproj`. Если `dotnet-ef`
уже установлен, повторно устанавливать его не нужно. Замените пароль
PostgreSQL на свой. Реальные пароли и строку подключения храните в User
Secrets, не в Git. Файл
[`appsettings.Development.json.example`](backend/appsettings.Development.json.example)
содержит только placeholder. При запуске в Development создаются учебные
пользователи; их логины и учебные пароли приведены в разделе ЛР11.

### Настройка frontend

В отдельном терминале:

```powershell
Set-Location frontend
if (-not (Test-Path .env)) { Copy-Item .env.example .env }
npm install
npm.cmd run build
```

В `frontend/.env` должен быть адрес
`VITE_API_BASE_URL=http://localhost:5000`. `.env` локальный и исключён из Git;
в репозитории хранится только [`.env.example`](frontend/.env.example).
Текущий клиент работает напрямую с API, mock выключен. После изменения `.env`
перезапустите Vite.

### Запуск API и клиента

Терминал 1:

```powershell
Set-Location backend
dotnet build
dotnet run --launch-profile http
```

API доступно на `http://localhost:5000`, Swagger — на
`http://localhost:5000/swagger`.

Терминал 2:

```powershell
Set-Location frontend
npm run dev -- --host 127.0.0.1
```

Откройте `http://localhost:5173`. CORS разрешает этот origin; запросы
выполняются с cookie credentials.

### Сквозной сценарий и проверка PostgreSQL

1. Войдите как `student.demo`, создайте заявку и убедитесь, что она появилась
   в списке со статусом `New`.
2. В DevTools → Network проверьте `POST /api/retake-requests`: ответ `201`
   содержит `id` и `number`. Убедитесь, что `GET /api/retake-requests`
   возвращает ту же запись.
3. Войдите как `teacher.demo`, возьмите свободную заявку по математическому
   анализу, затем задайте дату, время и аудиторию. Для теории вероятностей
   повторите сценарий с `teacher.other`.
4. Скопируйте машинный `id` из UI или Network и проверьте эту запись в
   PostgreSQL:

   ```sql
   SELECT id, number, title, created_by_user_id, status, assignee_user_id,
          retake_date, retake_time, audience
   FROM retake_requests
   WHERE id = <id_из_UI_или_Network>;
   ```

5. Перезапустите API и повторите GET: у заявки должны сохраниться тот же `id`,
   исполнитель, статус и расписание.
6. Войдите как `head.demo` и проверьте, что видны заявки обеих дисциплин.
   `admin` также видит все заявки и может вернуть назначенную заявку в `New`;
   исполнитель и расписание при сбросе очищаются.

## ЛР13 — Предзащита

ЛР13 — репетиция защиты, а не новая функция: сначала разверните стенд по
командам ЛР12, затем повторите создание, назначение и перевод одной заявки в
`InProgress`, проверьте `401`/`403`, рестарт API и уложите показ в семь минут.
Приоритет исправлений и карточки найденных проблем записываются в
[чеклист предзащиты](docs/predefense-check.md).

- [Отчёт ЛР13](docs/reports/lab-13.md)
- [Рабочая структура пояснительной записки](docs/kursovaya-zapiska.md)
- [Критерии и проверка дефектов](docs/known-defects.md)
