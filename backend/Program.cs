using backend.Services; // Подключаем пространство имен с нашим сервисом

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// --- НАСТРОЙКА SWAGGER UI (исправление замечания 7.2) ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// -------------------------------------------------------

// --- РЕГИСТРАЦИЯ СЕРВИСА В DI (исправление замечания 7.1) ---
builder.Services.AddSingleton<ITaskService, TaskService>();
// -----------------------------------------------------------

var app = builder.Build();

// --- Служебные эндпоинты для проверки ---
app.MapGet("/health", () => Results.Ok("Healthy"));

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
    // --- ВКЛЮЧАЕМ SWAGGER UI (исправление замечания 7.2) ---
    app.UseSwagger();
    app.UseSwaggerUI();
    // -------------------------------------------------------
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();