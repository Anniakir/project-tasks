# Отчёт по ЛР12: Сквозная сборка

## Стенд
- Vue 3 + Vite — :5173 (USE_MOCK=false, VITE_API_BASE_URL=http://localhost:5000).
- ASP.NET Core — :5000.
- PostgreSQL 16 — task_tracker, миграция AddRoleStatusDictionaries.

## Сценарий
1. manager / password вошёл.
2. /new: тема «Задача», projectId=1, описание «Выполнить до определенного числа» -> 201, id=2, TASK-2026-0002, New.
3. Manager назначил исполнителя 2 -> 200, статус New, assigneeUserId=2.
4. employee / password вошёл — видит только свою.
5. New -> InProgress -> 200.
6. InProgress -> Closed, actualHours=8 -> 200, «Выполнена», часы 8.

## Один id в UI, Network, SQL
- UI: TASK-2026-0002 — «Выполнена», 2, 8.
- Network: POST 201, PATCH 200.
- SQL:
  SELECT t."Id", t.number, t."Title", s.code AS status, t.assignee_user_id, t.actual_hours
  FROM tasks t JOIN statuses s ON s."Id" = t.status_id WHERE t."Id" = 2;
  Результат: 2 | TASK-2026-0002 | Задача | Closed | 2 | 8.

## Рестарт API
Ctrl+C -> dotnet run -> GET /api/tasks возвращает TASK-2026-0002 (id=2) со статусом Closed, assigneeUserId=2, actualHours=8.
