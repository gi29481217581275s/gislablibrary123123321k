-- Учебное пересоздание схемы (только для локальной учебной БД!)
DROP TABLE IF EXISTS bookings CASCADE;
DROP TABLE IF EXISTS resources CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS booking_statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

-- Справочник ролей
CREATE TABLE roles (
    code VARCHAR(20) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Справочник статусов брони
CREATE TABLE booking_statuses (
    code VARCHAR(20) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Пользователи
CREATE TABLE users (
    id            SERIAL PRIMARY KEY,
    login         VARCHAR(50) NOT NULL UNIQUE,
    full_name     VARCHAR(150) NOT NULL,
    role          VARCHAR(20) NOT NULL REFERENCES roles(code),
    password_hash VARCHAR(500)
);

-- Справочник ресурсов библиотеки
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
    status             VARCHAR(20) NOT NULL REFERENCES booking_statuses(code),
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    created_by_user_id INT NOT NULL REFERENCES users(id),
    assignee_user_id   INT NULL REFERENCES users(id)
);

-- Индексы
CREATE INDEX bookings_status_idx ON bookings (status);
CREATE INDEX bookings_resource_id_idx ON bookings (resource_id);
CREATE INDEX bookings_assignee_user_id_idx ON bookings (assignee_user_id);