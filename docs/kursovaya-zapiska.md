# Пояснительная записка курсовой работы

Дисциплина: Б1.В.ДЭ.01.02.02
Студент / группа: Кириллова Анна Сергеевна, ТРИС-1-23
Тема: Разработка системы учёта рабочего времени и задач сотрудников проектной организации
Руководитель: —
Год: 2026/2027

## 1. Анализ и требования

Предметная область — проектная организация ООО «Кейсистемс». Задачи раздаются в чатах, часы ведутся в личных Excel-файлах; нет единой записи «кто ведёт задачу, в каком она состоянии, сколько часов ушло». Система автоматизирует постановку задач и учёт затраченного времени.

Роли: руководитель проекта (Manager) — создаёт и назначает; сотрудник (Employee) — двигает только назначенную ему задачу; директор (Director) — смотрит (в текущей реализации ограничение: нет учётки/фильтра, см. known-defects.md). Граница MVP: задача, назначение, статусы New/InProgress/Closed/Cancelled, три экрана, PostgreSQL. В запас ВКР вынесены: история изменений, учёт план/факт, интеграция с 1С:ЗУП, календарь, тонкие роли, многокомпанейский режим.

Артефакты: docs/project-proposal.md, docs/lab-01-requirements.md.

Три критерия приёмки (дано / когда / тогда):
1. Создать: руководитель вошёл; заполнил title, projectId, description; POST 201, статус New, номер TASK-2026-XXXX.
2. Назначить: задача в New; выбран исполнитель; assignee сохранён, статус остался New.
3. В работу: вошёл назначенный сотрудник; выбран InProgress; статус изменён, чужой — 403.

## 2. Проектирование и архитектура

Три узла: Vue 3 + Vite (http://localhost:5173) → ASP.NET Core (http://localhost:5000) → PostgreSQL (localhost:5432). Это архитектура web-ИС семестра. Браузер не обращается к БД напрямую: правила проверяются только на сервере.

ER: Task (id PK, number UNIQUE, title, description, status_id FK, project_id FK, created_by_user_id FK, assignee_user_id FK nullable, actual_hours), Project (id, name), User (id, full_name, username, password_hash, role_id FK), справочники roles (id, code, name) и statuses (id, code, name). Связи 1:N: Project→Task, User→Task (создатель/исполнитель), Role→User, Status→Task. Назначение и смена статуса — разные действия (два PATCH).

REST: GET /api/tasks, GET /api/tasks/{id}, POST /api/tasks, PATCH /api/tasks/{id}/assignee, PATCH /api/tasks/{id}/status, POST /api/auth/login. DELETE нет (отмена — статус Cancelled).

Артефакты: docs/architecture.md, docs/data-model.md, docs/api-contract.md, docs/requirements-matrix.md.

## 3. Клиентская часть (UI)

Vue 3 + Vite, JavaScript (не TypeScript), vue-router. Экраны: / (список), /new (создание), /login (вход). Клиентская проверка полей: title 5–80, projectId > 0, description 10–500. Запросы через fetch в src/api/tasks.js (getTasks, createTask, assignTask, changeTaskStatus); состояния списка: loading / empty / data / error. Семантика: main, form, label, table. Вывод пользовательского текста — через {{ }} (без v-html).

Артефакты: frontend/src/pages/TaskList.vue, TaskNew.vue, Login.vue; frontend/src/components/TaskTable.vue, AppHeader.vue; frontend/src/api/tasks.js; frontend/src/services/auth.js.

## 4. Сервер и программный интерфейс (API)

ASP.NET Core (net10.0): Controllers (TasksController, AuthController), Dtos (CreateTaskRequest, AssignRequest, StatusRequest, LoginRequest), Services (ITaskService, TaskService), Models (TaskItem, Project, User, Role, Status), Data (AppDbContext). Тонкий контроллер, правила — в сервисе. Коды: 200, 201, 400, 401, 403, 404, 409. Два PATCH: /assignee и /status. Коллекция запросов ЛР8 — docs/api-collection/tasks.postman_collection.json (без токена; см. known-defects).

Артефакты: backend/Controllers, backend/Services, backend/Dtos, backend/Models.

## 5. База данных

PostgreSQL, база task_tracker. 3НФ: название проекта хранится один раз в projects, в tasks — project_id; роли и статусы вынесены в справочники roles/statuses с FK (Issue 9.3; CHECK заменён FK на справочник). EF Core, миграции в Git: InitialCreate, AddAuthFields, AddRoleStatusDictionaries. Строка подключения — в user-secrets (не в Git); в Git — appsettings.json и appsettings.Development.json.example без секретов. Доказательство сохранности: рестарт API → GET /api/tasks/3 возвращает ту же запись.

Артефакты: db/schema.sql, db/seed.sql, db/queries.sql, backend/Migrations/.

## 6. Безопасность и тестирование

Аутентификация — JWT (2 часа), пароли — BCrypt-хэш. Без входа: POST /api/tasks → 401. Роль Employee не создаёт задачу → 403; чужая задача → 403. XSS: <script>alert(1)</script> в описании выводится как текст через {{ }}. Матрица ролей — docs/role-matrix.md. Позитив/негатив по трём критериям: создание, назначение, InProgress; отказы 401/403/409.

Артефакты: docs/role-matrix.md, docs/known-defects.md, .gitignore.

## 7. Поставка и вывод

README — деплой-минимум: createdb, user-secrets (ConnectionStrings:Default, Jwt:Key), dotnet ef database update, dotnet run, npm install, npm run dev; порты 5173/5000/5432; учебные учётки manager/password, employee/password. Выполнены: три критерия, 401/403, сохранность после рестарта, справочники ролей/статусов с FK, /health и /info. Известные ограничения: Director/фильтр ФТ-11, название проекта в списке (projectId), Postman без токена и др. — docs/known-defects.md. Запас под ВКР — см. project-proposal.md.

Артефакты: README.md, docs/acceptance-check.md, docs/predefense-check.md, docs/reports/lab-12.md, docs/reports/lab-13.md. Ссылка на коммит демо — в истории Git (main).

## Приложение А. Таблица трассировки

| Критерий ЛР1 | Где в UI | Запрос API | Где в БД |
|---|---|---|---|
| 1. Создать | /new (TaskNew.vue), кнопка «Создать» | POST /api/tasks | tasks: id=3, number=TASK-2026-0003, status_id=1 |
| 2. Назначить | TaskTable, кнопка «Назначить» | PATCH /api/tasks/3/assignee | tasks.assignee_user_id=2 |
| 3. В работу | TaskTable, кнопка «В работу» | PATCH /api/tasks/3/status | tasks.status_id=2 (InProgress) |

## Приложение Б. Словарь своей темы

Ticket → Задача (Task); Site → Проект (Project); User → Пользователь; /api/tickets → /api/tasks; siteId → projectId; New → Новая; InProgress → В работе; Closed → Выполнена; Cancelled → Отменена; id — машинный ключ, number — человеческий номер TASK-2026-XXXX.
