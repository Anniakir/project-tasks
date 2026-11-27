namespace backend.Dtos;

public class CreateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string Description { get; set; } = string.Empty;
}