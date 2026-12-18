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

    public async Task<IEnumerable<TaskItem>> GetAllAsync(int currentUserId, string currentRole)
    {
        var query = _context.Tasks.Include(t => t.StatusRef).AsQueryable();

        if (currentRole == "Employee")
            query = query.Where(t => t.AssigneeUserId == currentUserId);

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
        => await _context.Tasks.Include(t => t.StatusRef).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<TaskItem> CreateAsync(CreateTaskRequest request, int createdByUserId)
    {
        var newStatus = await _context.Statuses.SingleAsync(s => s.Code == "New");

        var task = new TaskItem
        {
            Title = request.Title,
            ProjectId = request.ProjectId,
            Description = request.Description,
            StatusId = newStatus.Id,
            StatusRef = newStatus,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        task.Number = $"TASK-{DateTime.UtcNow.Year}-{task.Id:D4}";
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<TaskItem> AssignAsync(int id, AssignRequest request)
    {
        var task = await _context.Tasks.Include(t => t.StatusRef)
                                       .FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) throw new KeyNotFoundException("Задача не найдена");
        if (task.StatusRef.Code != "New")
            throw new InvalidOperationException("Назначать исполнителя можно только на задачу в статусе New");

        var userExists = await _context.Users.AnyAsync(u => u.Id == request.AssigneeUserId);
        if (!userExists) throw new KeyNotFoundException("Пользователь не найден");

        task.AssigneeUserId = request.AssigneeUserId;
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem> ChangeStatusAsync(int id, StatusRequest request)
    {
        var task = await _context.Tasks.Include(t => t.StatusRef)
                                       .FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) throw new KeyNotFoundException("Задача не найдена");

        var target = await _context.Statuses.FirstOrDefaultAsync(s => s.Code == request.Status);
        if (target == null) throw new ArgumentException("Недопустимый статус");

        var from = task.StatusRef.Code;

        bool allowed = from switch
        {
            "New"        => request.Status is "InProgress" or "Cancelled",
            "InProgress" => request.Status is "Closed" or "Cancelled",
            _            => false
        };
        if (!allowed)
            throw new InvalidOperationException($"Из статуса {from} нельзя перейти в {request.Status}. " +
                                                "Допустимые переходы: New→InProgress/Cancelled, InProgress→Closed/Cancelled");

        if (request.Status is "InProgress" or "Closed" && task.AssigneeUserId == null)
            throw new InvalidOperationException($"Нельзя перевести задачу в {request.Status} без исполнителя");

        if (request.Status == "Closed")
        {
            if (request.ActualHours is null || request.ActualHours <= 0)
                throw new ArgumentException("Для закрытия задачи укажите затраченные часы (actualHours > 0)");
            task.ActualHours = request.ActualHours;
        }

        task.StatusId = target.Id;
        task.StatusRef = target;
        await _context.SaveChangesAsync();
        return task;
    }
}