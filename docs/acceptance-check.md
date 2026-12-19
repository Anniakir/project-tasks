# Чек-лист приёмки (ЛР12–ЛР13)

Стенд: Vue http://localhost:5173, API http://localhost:5000, PostgreSQL task_tracker (5432).

## Три критерия ТЗ — повтор на предзащите (ЛР13), id = 3

- [x] Критерий 1. Создать задачу: manager вошёл, /new → POST /api/tasks 201, id=3, number=TASK-2026-0003, status=New.
- [x] Критерий 2. Назначить: PATCH /api/tasks/3/assignee 200, assigneeUserId=2, статус остался New.
- [x] Критерий 3. В работу: employee, PATCH /api/tasks/3/status 200 → InProgress.

## Один id — UI, Network, SQL, рестарт

- id = 3, number = TASK-2026-0003, title = «Задача ЛР13».
- UI: строка TASK-2026-0003, статус «В работе», исполнитель 2.
- Network: POST /api/tasks 201; PATCH /api/tasks/3/assignee 200; PATCH /api/tasks/3/status 200.
- SQL:
  SELECT t."Id", t.number, t."Title", s.code AS status, t.assignee_user_id, t.actual_hours
  FROM tasks t JOIN statuses s ON s."Id" = t.status_id WHERE t."Id" = 3;
  Результат: 3 | TASK-2026-0003 | Задача ЛР13 | InProgress | 2 |
- После рестарта API (Ctrl+C → dotnet run): GET /api/tasks/3 возвращает тот же объект (id=3, InProgress, assigneeUserId=2).

## Безопасность

- POST /api/tasks без токена → 401 Unauthorized.
- POST /api/tasks с токеном employee → 403 Forbidden.
- Смена статуса чужой задачи employee → 403 (проверка в TasksController.ChangeStatus: Employee && AssigneeUserId != currentUserId → Forbid; продемонстрировано в ЛР11).

## Служебные адреса

- GET /health → 200, «Healthy» (liveness, не создание задачи).
- GET /info → JSON: app, environment, version.

## ЛР12 (ранее)

- id = 2, TASK-2026-0002, Closed, assigneeUserId=2, actualHours=8; после рестарта запись на месте.
