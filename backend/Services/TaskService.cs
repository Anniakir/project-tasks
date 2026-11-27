using backend.Dtos;
using Task = backend.Models.Task; // Говорим, что Task - это наша модель

namespace backend.Services;

public class TaskService : ITaskService
{
    private readonly List<Task> _tasks = new();
    private int _nextId = 1;

    public TaskService()
    {
        _tasks.Add(new Task
        {
            Id = _nextId++,
            Number = "TASK-2026-0001",
            Title = "Подготовить смету",
            ProjectId = 1,
            Description = "Начальное описание",
            Status = "New"
        });
    }

    public IEnumerable<Task> GetAll() => _tasks;

    public Task? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

    public Task Create(CreateTaskRequest request)
    {
        var task = new Task
        {
            Id = _nextId,
            Number = $"TASK-2026-{_nextId:D4}",
            Title = request.Title,
            ProjectId = request.ProjectId,
            Description = request.Description,
            Status = "New",
            AssigneeUserId = null
        };
        _nextId++;
        _tasks.Add(task);
        return task;
    }

    public Task Assign(int id, AssignRequest request)
    {
        var task = GetById(id);
        if (task == null) throw new KeyNotFoundException("Задача не найдена");

        task.AssigneeUserId = request.AssigneeUserId;
        return task;
    }

    public Task ChangeStatus(int id, StatusRequest request)
    {
        var task = GetById(id);
        if (task == null) throw new KeyNotFoundException("Задача не найдена");

        var allowedStatuses = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!allowedStatuses.Contains(request.Status))
            throw new ArgumentException("Недопустимый статус");

        if (request.Status == "InProgress" && task.AssigneeUserId == null)
            throw new InvalidOperationException("Нельзя перевести в работу задачу без исполнителя");

        task.Status = request.Status;
        return task;
    }
}