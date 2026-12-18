# Система учёта рабочего времени и задач сотрудников проектной организации

Курс: Б1.В.ДЭ.01.02.02 · КГЭУ · семестр 1 · 2026/2027
Студент: Кириллова Анна Сергеевна, группа ТРИС-1-23
Тема: Разработка системы учёта рабочего времени и задач сотрудников проектной организации
Организация: ООО «Кейсистемс»
Стек: Vue 3 + Vite (JavaScript), ASP.NET Core (net10.0), PostgreSQL 16

## Порты
- Vue (frontend): http://localhost:5173
- ASP.NET Core (backend): http://localhost:5000
- PostgreSQL: localhost:5432, база task_tracker

## Развёртывание

1. База:
   createdb task_tracker
   cd backend
   dotnet ef database update
   (или SQL: psql -d task_tracker -f db/schema.sql, затем psql -d task_tracker -f db/seed.sql)

2. Строка подключения (user-secrets, не в Git):
   cd backend
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=task_tracker;Username=postgres;Password=ВАШ_ПАРОЛЬ"
   В Git — только appsettings.json и appsettings.Development.json.example без секретов.

3. Backend:
   cd backend
   dotnet restore
   dotnet run
   Сервер: http://localhost:5000. Swagger (Development): http://localhost:5000/swagger.
   /health и /info не реализованы (описаны в отчёте ЛР7).

4. Frontend:
   cd frontend
   cp .env.example .env
   npm install
   npm run dev
   Открыть http://localhost:5173. В .env: VITE_API_BASE_URL=http://localhost:5000.

## Учебные учётные записи
- manager / password — Manager (руководитель)
- employee / password — Employee (сотрудник)
Пароли в PostgreSQL — BCrypt-хэш.

## Проверочный сценарий
1. http://localhost:5173/login -> manager / password.
2. /new -> создать задачу (тема 5-80, projectId=1, описание 10-500) -> Создать.
3. У строки New -> Назначить -> 2 (employee).
4. Выйти -> employee / password.
5. В работу (InProgress) -> Закрыть -> часы (8) -> Closed.
6. SQL: SELECT t."Id", t.number, t."Title", s.code AS status, t.assignee_user_id, t.actual_hours FROM tasks t JOIN statuses s ON s."Id" = t.status_id WHERE t."Id" = 2;
7. Рестарт API — запись в PostgreSQL остаётся.

## Правила
- Статусы: New, InProgress, Closed, Cancelled. New -> Closed — 409. InProgress без исполнителя — 409. Закрытие — с actualHours > 0.
- Назначение и статус — два PATCH (/assignee, /status). DELETE нет.
- Роли/статусы — справочники roles/statuses + FK (Issue 9.3).
- Employee видит только свои; Manager/Director — все. Создавать/назначать — только Manager.

Известные ограничения — docs/known-defects.md.
