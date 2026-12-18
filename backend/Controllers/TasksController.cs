using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using backend.Dtos;
using backend.Services;
using backend.Models;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetCurrentRole()  => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
    {
        var items = await _taskService.GetAllAsync(GetCurrentUserId(), GetCurrentRole());
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        if (request.Title.Trim().Length < 5 || request.Title.Trim().Length > 80)
            return BadRequest(new { error = "Тема: от 5 до 80 символов" });
        if (request.ProjectId <= 0)
            return BadRequest(new { error = "Номер проекта должен быть больше 0" });
        if (request.Description.Trim().Length < 10 || request.Description.Trim().Length > 500)
            return BadRequest(new { error = "Описание: от 10 до 500 символов" });

        var created = await _taskService.CreateAsync(request, GetCurrentUserId());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id}/assignee")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Assign(int id, [FromBody] AssignRequest request)
    {
        try { return Ok(await _taskService.AssignAsync(id, request)); }
        catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { error = ex.Message }); }
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Manager,Employee")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] StatusRequest request)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null) return NotFound();

        if (User.IsInRole("Employee") && task.AssigneeUserId != GetCurrentUserId())
            return Forbid();

        try { return Ok(await _taskService.ChangeStatusAsync(id, request)); }
        catch (KeyNotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { error = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
    }
}