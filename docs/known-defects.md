# Известные ограничения (ЛР12)

1. JWT-ключ зашит в Program.cs и AuthController.cs.
2. /health и /info отсутствуют (есть в отчёте ЛР7).
3. Director: роль есть в roles, учётки в EF-сиде нет; фильтра по проекту/статусу нет.
4. Список показывает projectId, а не название проекта.
5. Коллекция Postman (ЛР8) не передаёт токен -> без Authorization 401.
6. Назначение в UI через prompt (числовой id).
7. TaskNew.vue шлёт force500 в теле (при USE_MOCK=false игнорируется).
8. taskStore.js не используется (остаток ЛР5).
9. role-matrix.md без столбца Director; Manager в UI может отменить New (ФТ-7).
10. architecture.md: INSERT INTO task вместо tasks.
