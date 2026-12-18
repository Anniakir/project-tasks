TRUNCATE TABLE tasks RESTART IDENTITY CASCADE;
TRUNCATE TABLE projects RESTART IDENTITY CASCADE;
TRUNCATE TABLE users RESTART IDENTITY CASCADE;
TRUNCATE TABLE roles RESTART IDENTITY CASCADE;
TRUNCATE TABLE statuses RESTART IDENTITY CASCADE;

INSERT INTO roles (id, code, name) VALUES
(1, 'Manager',  'Руководитель'),
(2, 'Employee', 'Сотрудник'),
(3, 'Director', 'Директор');

INSERT INTO statuses (id, code, name) VALUES
(1, 'New',        'Новая'),
(2, 'InProgress', 'В работе'),
(3, 'Closed',     'Выполнена'),
(4, 'Cancelled',  'Отменена');

INSERT INTO users (full_name, username, password_hash, role_id) VALUES
('Иванов Иван (Руководитель)', 'manager',  '$2a$11$VZ513oXHGfJV/pmqwST49.eZr3Y7PRa.Qm5J9ws8K5hj926Wl9Y42', 1),
('Петров Петр (Сотрудник)',    'employee', '$2a$11$1qlwvzABhILu4t0IJkxQR.D8NI3g9PDB7WG39l4tmFii/i9uCbEZS', 2),
('Сидоров Сидор (Директор)',   'director', '$2a$11$1qlwvzABhILu4t0IJkxQR.D8NI3g9PDB7WG39l4tmFii/i9uCbEZS', 3);

INSERT INTO projects (name) VALUES
('Разработка сайта для клиента А'),
('Мобильное приложение для клиента Б');

INSERT INTO tasks (number, title, description, project_id, status_id, created_by_user_id, assignee_user_id, actual_hours) VALUES
('TASK-2026-0001', 'Создать дизайн',  'Нарисовать макеты главных страниц', 1, 1, 1, NULL, NULL),
('TASK-2026-0002', 'Сверстать шапку', 'Сделать адаптивную шапку сайта',     1, 2, 1, 2, NULL),
('TASK-2026-0003', 'Настроить БД',    'Развернуть PostgreSQL на сервере',   2, 3, 1, 2, 12),
('TASK-2026-0004', 'Купить домен',    'Выбрать и оплатить доменное имя',    1, 4, 1, 2, NULL);
