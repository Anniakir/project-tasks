using backend.Data;
using Microsoft.EntityFrameworkCore;
using backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем User Secrets явно (на случай, если dotnet ef их не видит)
builder.Configuration.AddUserSecrets<Program>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- РЕГИСТРАЦИЯ БАЗЫ ДАННЫХ ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
// -------------------------------

// --- РЕГИСТРАЦИЯ СЕРВИСА ---
builder.Services.AddScoped<ITaskService, TaskService>();
// ---------------------------

var app = builder.Build();

// --- Служебные эндпоинты для проверки ---
app.MapGet("/health", () => Results.Ok("Healthy"));

app.MapGet("/info", (ITaskService taskService) => Results.Ok(new
{
    Application = "Task Tracker API",
    Environment = app.Environment.EnvironmentName,
    Version = "ЛР10",
    InjectedService = taskService.GetType().Name 
}));
// ------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();