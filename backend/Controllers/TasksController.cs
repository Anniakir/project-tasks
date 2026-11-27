using Microsoft.AspNetCore.Mvc;
using backend.Dtos;
using backend.Services;
using Task = backend.Models.Task; // Говорим, что Task - это наша модель

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Task>> GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Task> GetById(int id)
    {
        var task = _taskService.GetById(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTaskRequest request)
    {
        if (request.Title.Trim().Length < 5 || request.Title.Trim().Length > 80)
            return BadRequest(new { error = "Тема: от 5 до 80 символов" });
        if (request.ProjectId <= 0)
            return BadRequest(new { error = "Номер проекта должен быть больше 0" });
        if (request.Description.Trim().Length < 10 || request.Description.Trim().Length > 500)
            return BadRequest(new { error = "Описание: от 10 до 500 символов" });

        if (request.Title == "ERROR")
        {
            _logger.LogError("CreateTask failed; projectId={ProjectId}; error=InvalidOperationException", request.ProjectId);
            return StatusCode(500, new { error = "Сервер не смог обработать запрос" });
        }

        var created = _taskService.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id}/assignee")]
    public IActionResult Assign(int id, [FromBody] AssignRequest request)
    {
        try
        {
            return Ok(_taskService.Assign(id, request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPatch("{id}/status")]
    public IActionResult ChangeStatus(int id, [FromBody] StatusRequest request)
    {
        try
        {
            return Ok(_taskService.ChangeStatus(id, request));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}