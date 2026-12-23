-- 1. Новые брони, сначала свежие
SELECT number, title, status, created_at
FROM bookings
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. Показать название ресурса
SELECT b.number, b.title, r.name AS resource_name, b.status
FROM bookings AS b
JOIN resources AS r ON r.id = b.resource_id
ORDER BY b.created_at DESC;

-- Кто создал и кому назначено
SELECT b.number,
       b.title,
       creator.full_name AS created_by,
       assignee.full_name AS assignee,
       b.status
FROM bookings AS b
JOIN users AS creator ON creator.id = b.created_by_user_id
LEFT JOIN users AS assignee ON assignee.id = b.assignee_user_id
ORDER BY b.id;

-- 4. Количество броней по статусам
SELECT status, COUNT(*) AS count
FROM bookings
GROUP BY status
ORDER BY status;