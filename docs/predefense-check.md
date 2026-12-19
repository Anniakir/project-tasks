# Чек-лист предзащиты (ЛР13)

## Доказательства

| Артефакт | Доказательство | Статус |
|---|---|---|
| запуск | README содержит команды: createdb, user-secrets, dotnet ef database update, dotnet run, npm install, npm run dev; проверено локально | ок |
| создание | UI /new → POST /api/tasks 201 → id=3, TASK-2026-0003 → SQL строка id=3 | ок |
| назначение | PATCH /api/tasks/3/assignee 200 → assignee_user_id=2 у того же id=3 | ок |
| в работу | PATCH /api/tasks/3/status 200 → status_id=2 (InProgress) у id=3 | ок |
| безопасность | POST без входа → 401; POST employee → 403; чужая задача employee → 403 | ок |
| сохранность | рестарт API → GET /api/tasks/3 возвращает id=3, InProgress, assignee=2 | ок |
| дефекты | D-01..D-04 закрыты (см. known-defects.md); D-05..D-11 открыты и описаны | ок |
| демо | план на 7 минут (ниже) | ок |

## Повтор трёх критериев (id = 3)

| Критерий | Дано | Когда | Тогда | Факт |
|---|---|---|---|---|
| создать | manager вошёл | заполнил форму /new | POST 201, New | id=3, TASK-2026-0003, New |
| назначить | запись New | выбрал исполнителя 2 | assignee сохранён | assigneeUserId=2, статус New |
| в работу | employee вошёл | выбрал InProgress | статус изменён | status=InProgress |

Экран: список задач (TaskList.vue / TaskTable.vue).
Network: POST /api/tasks, PATCH /api/tasks/3/assignee, PATCH /api/tasks/3/status.
PostgreSQL: SELECT ... WHERE t."Id" = 3 → 3 | TASK-2026-0003 | Задача ЛР13 | InProgress | 2 |.
После рестарта: GET /api/tasks/3 — тот же объект.

## План демо на 7 минут

- 0:00–0:30 — контекст: ООО «Кейсистемс», главный объект — задача (Task), сценарий: создать → назначить → в работу.
- 0:30–4:30 — основной путь: вход manager → создание через UI → 201 и id в Network → тот же id в SQL → назначение исполнителя → вход employee → InProgress.
- 4:30–6:30 — защита и сохранность: POST без входа → 401; POST employee → 403; перезапуск API → запись сохранилась.
- 6:30–7:00 — завершение: один известный предел (Director/фильтр ФТ-11 не реализованы), остановиться, принять вопросы.
