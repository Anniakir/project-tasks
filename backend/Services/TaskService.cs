using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _context.Tasks.ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks.FindAsync(id);
    }

    public async Task<TaskItem> CreateAsync(CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            ProjectId = request.ProjectId,
            Description = request.Description,
            Status = "New",
            CreatedByUserId = 1
        };
        
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        task.Number = $"TASK-2026-{task.Id:D4}";
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<TaskItem> AssignAsync(int id, AssignRequest request)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) throw new KeyNotFoundException("Задача не найдена");

        task.AssigneeUserId = request.AssigneeUserId;
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem> ChangeStatusAsync(int id, StatusRequest request)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) throw new KeyNotFoundException("Задача не найдена");

        var allowedStatuses = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!allowedStatuses.Contains(request.Status))
            throw new ArgumentException("Недопустимый статус");

        if (request.Status == "InProgress" && task.AssigneeUserId == null)
            throw new InvalidOperationException("Нельзя перевести в работу задачу без исполнителя");

        task.Status = request.Status;
        await _context.SaveChangesAsync();
        return task;
    }
}