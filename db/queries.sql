-- 1. Фильтр: только новые заявки
SELECT number, title, status, created_at
FROM retake_requests
WHERE status = 'New';

-- 2. Сортировка: сначала самые новые заявки
SELECT number, title, status, created_at
FROM retake_requests
ORDER BY created_at DESC;

-- 3. JOIN показывает название дисциплины, а не только discipline_id
SELECT r.number, r.title, d.name AS discipline_name, r.status
FROM retake_requests AS r
JOIN disciplines AS d ON d.id = r.discipline_id
ORDER BY r.created_at DESC;

-- 4. Подсчёт по статусам: seed содержит все четыре статуса
SELECT status, COUNT(*) AS count
FROM retake_requests
GROUP BY status
ORDER BY status;

-- Проверка CHECK после выполнения seed: ожидается SQLSTATE 23514
-- и ограничение retake_requests_status_check.
-- INSERT INTO retake_requests (title, description, discipline_id, status, created_by_user_id)
-- VALUES ('Тест статуса Done', 'Должен быть отклонён CHECK-ом', 1, 'Done', 1);
