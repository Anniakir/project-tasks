namespace backend.Dtos;

public class StatusRequest
{
    public string Status { get; set; } = string.Empty;
    public int? ActualHours { get; set; }
}