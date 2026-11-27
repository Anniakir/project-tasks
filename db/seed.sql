-- Очищаем таблицы перед вставкой (чтобы можно было запускать файл несколько раз)
TRUNCATE TABLE tasks RESTART IDENTITY CASCADE;
TRUNCATE TABLE projects RESTART IDENTITY CASCADE;
TRUNCATE TABLE users RESTART IDENTITY CASCADE;

-- 1. Пользователи
INSERT INTO users (full_name, role) VALUES
('Иванов Иван (Руководитель)', 'Manager'),
('Петров Петр (Сотрудник)', 'Employee'),
('Сидоров Сидор (Директор)', 'Director');

-- 2. Проекты (Справочник)
INSERT INTO projects (name) VALUES
('Разработка сайта для клиента А'),
('Мобильное приложение для клиента Б');

-- 3. Задачи (все 4 статуса)
INSERT INTO tasks (number, title, description, project_id, status, created_by_user_id, assignee_user_id, actual_hours) VALUES
('TASK-2026-0001', 'Создать дизайн', 'Нарисовать макеты главных страниц', 1, 'New', 1, NULL, NULL),
('TASK-2026-0002', 'Сверстать шапку', 'Сделать адаптивную шапку сайта', 1, 'InProgress', 1, 2, NULL),
('TASK-2026-0003', 'Настроить БД', 'Развернуть PostgreSQL на сервере', 2, 'Closed', 1, 2, 12),
('TASK-2026-0004', 'Купить домен', 'Выбрать и оплатить доменное имя', 1, 'Cancelled', 3, 2, NULL);