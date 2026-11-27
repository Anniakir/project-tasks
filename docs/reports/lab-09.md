# Отчет по ЛР9: PostgreSQL и SQL

## 1. Результаты работы
- Создана база данных `task_tracker`.
- Написаны скрипты `schema.sql`, `seed.sql`, `queries.sql`.
- Схема включает таблицы `tasks`, `projects`, `users`, внешние ключи и ограничение `CHECK` на статусы.
- Созданы индексы `tasks_status_idx` и `tasks_project_id_idx`.

## 2. Проверка ограничения CHECK
При попытке вставить задачу со статусом `Done` база данных выдала ошибку:
`ERROR: new row for relation "tasks" violates check constraint "tasks_status_check"`.
Это доказывает, что база данных защищена от неверных статусов.

## 3. Обязательные запросы
*(Сюда можно вставить скриншоты или результаты вывода терминала из `queries.sql`)*
1. Фильтр и сортировка выполнены.
2. JOIN связывает задачи и проекты, выводя название проекта.
3. GROUP BY выводит 4 строки со статусами New, InProgress, Closed, Cancelled и их количеством.