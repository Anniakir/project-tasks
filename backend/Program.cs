using backend.Services; // Подключаем пространство имен с нашим сервисом

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// --- РЕГИСТРАЦИЯ СЕРВИСА В DI (исправление замечания преподавателя) ---
// AddSingleton означает, что на всё время работы приложения создается один экземпляр сервиса.
// Это подходит для учебного хранения данных в памяти. Позже (с базой данных) заменим на AddScoped.
builder.Services.AddSingleton<ITaskService, TaskService>();
// ----------------------------------------------------------------------

var app = builder.Build();

// --- Служебные эндпоинты для проверки ---
app.MapGet("/health", () => Results.Ok("Healthy"));

// Обновили /info: теперь он принимает ITaskService прямо из DI-контейнера
// и выводит имя класса, чтобы доказать, что внедрение зависимостей работает.
app.MapGet("/info", (ITaskService taskService) => Results.Ok(new
{
    Application = "Task Tracker API",
    Environment = app.Environment.EnvironmentName,
    Version = "ЛР7",
    InjectedService = taskService.GetType().Name // Выведет "TaskService"
}));
// ------------------------------------------

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();