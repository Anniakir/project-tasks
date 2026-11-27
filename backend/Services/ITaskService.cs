using backend.Dtos;
using Task = backend.Models.Task; // Говорим, что Task - это наша модель

namespace backend.Services;

public interface ITaskService
{
    IEnumerable<Task> GetAll();
    Task? GetById(int id);
    Task Create(CreateTaskRequest request);
    Task Assign(int id, AssignRequest request);
    Task ChangeStatus(int id, StatusRequest request);
}