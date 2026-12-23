-- Учебное пересоздание схемы
DROP TABLE IF EXISTS bookings CASCADE;
DROP TABLE IF EXISTS resources CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- Пользователи: читатель, библиотекарь, заведующий
CREATE TABLE users (
    id        SERIAL PRIMARY KEY,
    login     VARCHAR(50) NOT NULL UNIQUE,
    full_name VARCHAR(150) NOT NULL,
    role      VARCHAR(20) NOT NULL
        CHECK (role IN ('Reader', 'Librarian', 'Manager'))
);

-- Справочник ресурсов библиотеки (книга или рабочее место)
CREATE TABLE resources (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL UNIQUE
);

-- Главный объект: бронь
CREATE TABLE bookings (
    id                 SERIAL PRIMARY KEY,
    number             VARCHAR(20) NOT NULL UNIQUE,
    title              VARCHAR(80) NOT NULL CHECK (char_length(title) BETWEEN 5 AND 80),
    description        VARCHAR(500) NOT NULL CHECK (char_length(description) BETWEEN 10 AND 500),
    resource_id        INT NOT NULL REFERENCES resources(id),
    status             VARCHAR(20) NOT NULL
        CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    created_by_user_id INT NOT NULL REFERENCES users(id),
    assignee_user_id   INT NULL REFERENCES users(id)
);

-- Индексы:
-- ускоряет фильтр WHERE status = ... и группировку GROUP BY status
CREATE INDEX bookings_status_idx ON bookings (status);
-- ускоряет JOIN с resources и выборку броней по конкретному ресурсу
CREATE INDEX bookings_resource_id_idx ON bookings (resource_id);
-- ускоряет поиск броней, назначенных конкретному библиотекарю
CREATE INDEX bookings_assignee_user_id_idx ON bookings (assignee_user_id);