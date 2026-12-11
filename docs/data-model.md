# Модель данных

## Словарь проекта

| Термин курса | Термин моей темы |
|---|---|
| Ticket | Заявка на пересдачу (RetakeRequest) |
| Site | Дисциплина (Discipline) |
| User | Пользователь (студент / преподаватель / зав. кафедрой / администратор) |

## Сущности

### RetakeRequest — заявка на пересдачу (главный объект)

| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | машинный идентификатор |
| number | int |  | человеческий номер заявки |
| title | varchar(80) |  | тема заявки (5–80 символов), не название дисциплины |
| description | varchar(500) |  | причина пересдачи (10–500 символов) |
| status | varchar(12) |  | New / InProgress / Closed / Cancelled |
| disciplineId | int | FK → Discipline.id | ссылка на справочник |
| createdByUserId | int | FK → User.id | кто создал (студент) |
| assigneeUserId | int, null | FK → User.id | исполнитель (преподаватель), может отсутствовать |
| retakeDate | date, null |  | дата пересдачи |
| retakeTime | time, null |  | время пересдачи |
| audience | varchar(20), null |  | аудитория (1–20 символов, обязательна для InProgress) |
| createdAt | timestamp with time zone |  | дата и время создания |

В SQL `createdAt` соответствует `created_at` (`timestamptz NOT NULL DEFAULT now()`).
`createdByUserId` и `assigneeUserId` хранятся как внешние ключи
`created_by_user_id` и `assignee_user_id`; исполнитель может быть `NULL`.

### Discipline — дисциплина (справочник)

| Поле | Тип | Ключ |
|---|---|---|
| id | int | PK |
| name | varchar(120) |  |

### User — пользователь

| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | машинный идентификатор |
| login | varchar(50) | UNIQUE | имя для входа |
| fullName | varchar(120) |  | ФИО пользователя |
| role | varchar(20) | CHECK | Student / Teacher / HeadOfDepartment / Admin |
| disciplineId | int, null | FK → Discipline.id | дисциплина преподавателя; NULL для остальных ролей |
| passwordHash | varchar(256) |  | хеш пароля |

## ER-диаграмма (связи словами)

```
User (1) ────< создаёт >──── (N) RetakeRequest
User (1) ────< назначен исполнителем >──── (N) RetakeRequest
Discipline (1) ────< относится >──── (N) RetakeRequest
Discipline (1) ────< закреплена за >──── (N) User
```

- один справочник (Discipline) — много заявок;
- один пользователь создаёт много заявок;
- один пользователь (преподаватель) может быть назначен на много заявок;
- у преподавателя хранится ссылка на одну дисциплину; студенты, зав. кафедрой
  и Admin не имеют `disciplineId`;
- у новой заявки исполнитель может отсутствовать (`assigneeUserId = null`).

## Проверка 3НФ

Название дисциплины хранится в сущности Discipline один раз.
В RetakeRequest хранится только внешний ключ disciplineId; поле title —
самостоятельная тема заявки и не дублирует название дисциплины.
При переименовании дисциплины меняется одна строка в справочнике,
поэтому текст названия не дублируется в заявках.
ФИО пользователя тоже не хранится в заявке — только createdByUserId и assigneeUserId.

## Хранение в ЛР10–11

EF Core отображает эти сущности на таблицы `disciplines`, `users` и
`retake_requests`; имена столбцов, ограничения и связи совпадают с SQL-схемой
в `db/schema.sql`. `id` и `number` генерирует PostgreSQL. При создании заявки
`createdByUserId` берётся из аутентифицированного пользователя, а `createdAt`
устанавливается серверным значением PostgreSQL `now()`. Оба поля возвращаются
в API вместе с остальными данными заявки. Пароли в `password_hash` хранятся
в формате ASP.NET Identity `PasswordHasher`; SQL seed содержит валидные учебные
хеши для учебных пользователей, а `DemoUserSeeder` в Development обновляет их
из локальных User Secrets и закрепляет преподавателей за дисциплинами.
Для API и EF Core заданные длины строк согласованы с `db/schema.sql` и
обеспечиваются `varchar(n)` в PostgreSQL.
