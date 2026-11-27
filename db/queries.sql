-- Запрос 1: Фильтр и сортировка (выбрать все новые задачи, сначала свежие)
SELECT number, title, status, created_at
FROM tasks
WHERE status = 'New'
ORDER BY created_at DESC;

-- Запрос 2: JOIN (выбрать задачи с названиями их проектов)
SELECT t.number, t.title, p.name AS project_name, t.status
FROM tasks AS t
JOIN projects AS p ON p.id = t.project_id
ORDER BY t.created_at DESC;

-- Запрос 3: GROUP BY (посчитать, сколько задач в каждом статусе)
SELECT status, COUNT(*) AS count
FROM tasks
GROUP BY status
ORDER BY status;