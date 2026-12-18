using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string Description { get; set; } = string.Empty;

    [JsonIgnore] public int StatusId { get; set; }
    [JsonIgnore] public Status StatusRef { get; set; } = null!;

    [NotMapped]
    public string Status => StatusRef?.Code ?? string.Empty;

    public int? AssigneeUserId { get; set; }
    public int CreatedByUserId { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ActualHours { get; set; }
}