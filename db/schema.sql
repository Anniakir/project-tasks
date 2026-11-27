-- Пересоздание таблиц (безопасный перезапуск схемы)
DROP TABLE IF EXISTS tasks CASCADE;
DROP TABLE IF EXISTS projects CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- 1. Справочник проектов
CREATE TABLE projects (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL
);

-- 2. Пользователи
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(255) NOT NULL,
    role VARCHAR(50) NOT NULL CHECK (role IN ('Manager', 'Employee', 'Director'))
);

-- 3. Главный объект: Задачи
CREATE TABLE tasks (
    id SERIAL PRIMARY KEY,
    number VARCHAR(50) NOT NULL UNIQUE, -- Уникальный человеческий номер
    title VARCHAR(80) NOT NULL,
    description VARCHAR(500) NOT NULL,
    project_id INT NOT NULL REFERENCES projects(id), -- Внешний ключ
    status VARCHAR(20) NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INT NOT NULL REFERENCES users(id),
    assignee_user_id INT REFERENCES users(id), -- Может быть NULL (не назначен)
    actual_hours INT
);

-- Индексы для ускорения запросов
-- Ускоряет запрос: SELECT * FROM tasks WHERE status = 'New';
CREATE INDEX tasks_status_idx ON tasks (status); 

-- Ускоряет запрос: SELECT * FROM tasks WHERE project_id = 1;
CREATE INDEX tasks_project_id_idx ON tasks (project_id);