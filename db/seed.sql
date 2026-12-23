-- Пользователи
INSERT INTO users (id, login, full_name, role) VALUES
    (1, 'reader1',    'Иванов Иван (читатель)',          'Reader'),
    (2, 'librarian1', 'Петрова Анна (библиотекарь)',     'Librarian'),
    (3, 'manager1',   'Сидоров Олег (заведующий)',       'Manager'),
    (4, 'librarian2', 'Кузнецов Дмитрий (библиотекарь)', 'Librarian');

-- Справочник ресурсов
INSERT INTO resources (id, name) VALUES
    (1, 'Книга: Алгоритмы и структуры данных'),
    (2, 'Книга: Базы данных для инженеров'),
    (3, 'Рабочее место №12 (у окна)'),
    (4, 'Рабочее место №07 (читальный зал)');

-- Брони: все четыре статуса представлены
INSERT INTO bookings (id, number, title, description, resource_id, status, created_at, created_by_user_id, assignee_user_id) VALUES
    (1, 'BR-0001', 'Бронь на среду',
     'Нужна книга по алгоритмам на один день', 1, 'New',
     NOW() - INTERVAL '3 day', 1, NULL),

    (2, 'BR-0002', 'Учебник по базам данных',
     'Рабочее место у окна на пару часов', 2, 'InProgress',
     NOW() - INTERVAL '2 day', 1, 2),

    (3, 'BR-0003', 'Место для подготовки к экзамену',
     'Читальный зал, тихое рабочее место на вечер', 3, 'Closed',
     NOW() - INTERVAL '5 day', 1, 4),

    (4, 'BR-0004', 'Бронь книги по сетям',
     'Хотел взять на пятницу, но передумал', 2, 'Cancelled',
     NOW() - INTERVAL '1 day', 1, NULL);

SELECT setval(pg_get_serial_sequence('users', 'id'),    (SELECT MAX(id) FROM users));
SELECT setval(pg_get_serial_sequence('resources', 'id'),(SELECT MAX(id) FROM resources));
SELECT setval(pg_get_serial_sequence('bookings', 'id'), (SELECT MAX(id) FROM bookings));