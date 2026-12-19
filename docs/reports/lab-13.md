# Отчёт по ЛР13: Предзащита

## 1. Цель
Проверить стенд по README, устранить дефекты по приоритету, повторить три критерия на новом id, подготовить демо на 7 минут и пояснительную записку.

## 2. Что сделали
- Исправлен D-01: добавлены GET /health (Healthy) и GET /info (JSON) в Program.cs.
- Исправлен D-02: JWT-ключ вынесен из кода в конфигурацию Jwt:Key (user-secrets).
- Исправлен D-03: frontend/index.html — lang="ru", title «Учёт задач».
- Ранее (ЛР12) закрыт D-04: адрес API в auth.js берётся из VITE_API_BASE_URL.
- Повтор трёх критериев на новом id=3 (TASK-2026-0003): создание → назначение → InProgress.
- Проверены 401 без токена, 403 для employee на создание, сохранность после рестарта API.
- Подготовлены docs/acceptance-check.md, docs/predefense-check.md, docs/known-defects.md, docs/kursovaya-zapiska.md.

## 3. Доказательство успеха

| Что проверяли | Как | Результат |
|---|---|---|
| /health | curl http://localhost:5000/health | Healthy |
| /info | curl http://localhost:5000/info | {"app":"project-tasks","environment":"Development","version":"ЛР13"} |
| Создание | POST /api/tasks (manager) | 201, id=3, TASK-2026-0003, New |
| Назначение | PATCH /api/tasks/3/assignee (manager) | 200, assigneeUserId=2, статус New |
| В работу | PATCH /api/tasks/3/status (employee) | 200, status=InProgress |
| SQL | SELECT ... WHERE t."Id" = 3 | 3 | TASK-2026-0003 | Задача ЛР13 | InProgress | 2 |
| Рестарт API | Ctrl+C → dotnet run → GET /api/tasks/3 | тот же объект (id=3, InProgress, assignee=2) |

## 4. Доказательство отказа
- POST /api/tasks без токена → HTTP/1.1 401 Unauthorized.
- POST /api/tasks с токеном employee → 403 Forbidden.
- Смена статуса чужой задачи employee → 403 (Forbid в TasksController).

## 5. Что осталось
- Director: учётка в EF-сиде и фильтрация ФТ-11 (проект/статус).
- Вывод названия проекта в списке вместо projectId.
- Коллекция Postman: добавить Bearer-токен.
- Косметика: prompt для назначения, force500 в теле, неиспользуемый taskStore.js.

## 6. Запуск
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=task_tracker;Username=annakirillova;Password="
dotnet user-secrets set "Jwt:Key" "super_secret_key_1234567890123456"
dotnet ef database update
dotnet run

cd frontend
npm install
npm run dev

Открыть http://localhost:5173; учётки manager/password, employee/password.
