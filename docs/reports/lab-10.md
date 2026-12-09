# Отчёт по ЛР10: EF Core и PostgreSQL

## 1. Подключение базы данных
Установлены пакеты `Microsoft.EntityFrameworkCore.Design` и `Npgsql.EntityFrameworkCore.PostgreSQL`.
Создан `AppDbContext` с маппингом под snake_case (как в SQL-схеме ЛР9).
Строка подключения сохранена в `user-secrets` (пароль отсутствует в Git).

## 2. Миграции
Создана и применена миграция `InitialCreate`.
В папке `backend/Migrations` лежат сгенерированные файлы миграций.

## 3. Рестарт-тест (Главное доказательство)
1. Запущен сервер (`dotnet run`).
2. Через POST создана задача (id = 1, title = "Тест перезапуска").
3. Сервер остановлен (Ctrl + C).
4. Сервер запущен заново (`dotnet run`).
5. Выполнен GET /api/tasks/1.
**Результат:** задача найдена с тем же id=1 и title. Данные хранятся в PostgreSQL и не пропадают после перезапуска.

**Проверка через psql:**