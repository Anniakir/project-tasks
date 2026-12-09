using backend.Dtos;
using backend.Models;

namespace backend.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> CreateAsync(CreateTaskRequest request);
    Task<TaskItem> AssignAsync(int id, AssignRequest request);
    Task<TaskItem> ChangeStatusAsync(int id, StatusRequest request);
}