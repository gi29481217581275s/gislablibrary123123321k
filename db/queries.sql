-- 1. Фильтр и сортировка
SELECT number, title, status, created_at
FROM bookings
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN с ресурсами и справочником статусов
SELECT b.number,
       b.title,
       r.name AS resource_name,
       b.status,
       s.name AS status_name
FROM bookings AS b
JOIN resources AS r ON r.id = b.resource_id
JOIN booking_statuses AS s ON s.code = b.status
ORDER BY b.created_at DESC;

-- 3. JOIN с пользователями и ролями
SELECT b.number,
       b.title,
       creator.full_name AS created_by,
       creator.role AS creator_role,
       assignee.full_name AS assignee,
       s.name AS status_name
FROM bookings AS b
JOIN users AS creator ON creator.id = b.created_by_user_id
JOIN roles AS creator_role_t ON creator_role_t.code = creator.role
JOIN booking_statuses AS s ON s.code = b.status
LEFT JOIN users AS assignee ON assignee.id = b.assignee_user_id
ORDER BY b.id;

-- 4. GROUP BY по статусам с названием
SELECT s.code, s.name, COUNT(b.id) AS count
FROM booking_statuses AS s
LEFT JOIN bookings AS b ON b.status = s.code
GROUP BY s.code, s.name
ORDER BY s.code;