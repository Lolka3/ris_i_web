-- Демонстрационные пользователи; password_hash совместимы с ASP.NET Core PasswordHasher<User>.
INSERT INTO disciplines (id, name) VALUES
    (1, 'Математический анализ'),
    (2, 'Теория вероятностей');

INSERT INTO users (id, login, full_name, role, discipline_id, password_hash) VALUES
    (1, 'student.demo', 'Иванов Иван Иванович', 'Student', NULL, 'AQAAAAIAAYagAAAAEPSW3tUzTIcWWA7SJ/7Y74hOGRehZlRcQ0itb+aGKubMLvPSudX0EqAxSZYGmjOzUQ=='),
    (2, 'teacher.demo', 'Петров Петр Петрович', 'Teacher', 1, 'AQAAAAIAAYagAAAAECU0boGCRkpQIUxzCGyiW2L/qw5pZlh+haCbX8ZAYzLkC27+gCiRzPFxl4/pGfPnIQ=='),
    (3, 'teacher.other', 'Сидоров Алексей Алексеевич', 'Teacher', 2, 'AQAAAAIAAYagAAAAECSi5JDujjQZ8jJLhBRPeE9Yhum5S8AptYg5wWQMc7tOPP4vLtIZdMD8IVBoLa+l5Q=='),
    (4, 'head.demo', 'Смирнова Анна Сергеевна', 'HeadOfDepartment', NULL, 'AQAAAAIAAYagAAAAEOAp7O91ijgH1std3Dp0EBoCYhYoUmTb7Z/DCF3j9uBuyM2JQ7azczJRvbICak/wpA=='),
    (5, 'admin', 'Администратор', 'Admin', NULL, 'AQAAAAIAAYagAAAAEEHV16zVQusbfGNMv7SfdXWSkPJqcyS7UCVwjimcMqmP332pzHBRJVWPEDf/nC411Q==');

INSERT INTO retake_requests (
    id, number, title, description, discipline_id, status, created_at,
    created_by_user_id, assignee_user_id, retake_date, retake_time, audience
) VALUES
    (1, 1001, 'Пересдача после болезни', 'Пропустил экзамен по болезни', 1, 'New',
        '2026-11-10 09:00:00+03', 1, NULL, NULL, NULL, NULL),
    (2, 1002, 'Повторная попытка после экзамена', 'Не набрал проходной балл на экзамене', 2, 'New',
        '2026-11-11 10:30:00+03', 1, NULL, NULL, NULL, NULL),
    (3, 1003, 'Повторная сдача экзамена', 'Нужна повторная сдача экзамена', 1, 'InProgress',
        '2026-11-12 11:15:00+03', 1, 2, '2026-11-25', '14:30', 'А-312'),
    (4, 1004, 'Сдача после уважительной причины', 'Экзамен пропущен по уважительной причине', 2, 'InProgress',
        '2026-11-13 12:00:00+03', 1, 3, '2026-11-26', '10:00', 'Б-204'),
    (5, 1005, 'Закрытие после успешной сдачи', 'Пересдача успешно проведена', 1, 'Closed',
        '2026-11-14 08:45:00+03', 1, 2, '2026-11-20', '09:00', 'А-105'),
    (6, 1006, 'Отмена заявки на пересдачу', 'Заявка отменена студентом', 2, 'Cancelled',
        '2026-11-15 16:20:00+03', 1, 3, NULL, NULL, NULL);

-- Синхронизируем identity-счётчики после явного задания учебных id
SELECT setval(pg_get_serial_sequence('users', 'id'), (SELECT MAX(id) FROM users), true);
SELECT setval(pg_get_serial_sequence('disciplines', 'id'), (SELECT MAX(id) FROM disciplines), true);
SELECT setval(pg_get_serial_sequence('retake_requests', 'id'), (SELECT MAX(id) FROM retake_requests), true);
SELECT setval(pg_get_serial_sequence('retake_requests', 'number'), (SELECT MAX(number) FROM retake_requests), true);
