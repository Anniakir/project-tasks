using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace backend.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    [JsonIgnore] public int RoleId { get; set; }
    [JsonIgnore] public Role RoleRef { get; set; } = null!;

    [NotMapped, JsonIgnore]
    public string Role => RoleRef?.Code ?? string.Empty;
}