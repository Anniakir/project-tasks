SELECT t.number, t.title, s.code AS status, t.created_at
FROM tasks t JOIN statuses s ON s.id = t.status_id
WHERE s.code = 'New'
ORDER BY t.created_at DESC;

SELECT t.number, t.title, p.name AS project_name, s.code AS status
FROM tasks t
JOIN projects p ON p.id = t.project_id
JOIN statuses s ON s.id = t.status_id
ORDER BY t.created_at DESC;

SELECT s.code AS status, COUNT(*) AS count
FROM tasks t JOIN statuses s ON s.id = t.status_id
GROUP BY s.code ORDER BY s.code;
