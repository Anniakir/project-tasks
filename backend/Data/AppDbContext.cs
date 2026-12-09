using Microsoft.EntityFrameworkCore;
using backend.Models;
using Task = backend.Models.Task;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Task> Tasks { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настройка таблицы Tasks
        modelBuilder.Entity<Task>().ToTable("tasks");
        modelBuilder.Entity<Task>().Property(t => t.ProjectId).HasColumnName("project_id");
        modelBuilder.Entity<Task>().Property(t => t.CreatedByUserId).HasColumnName("created_by_user_id");
        modelBuilder.Entity<Task>().Property(t => t.AssigneeUserId).HasColumnName("assignee_user_id");
        modelBuilder.Entity<Task>().Property(t => t.CreatedAt).HasColumnName("created_at");
        modelBuilder.Entity<Task>().Property(t => t.ActualHours).HasColumnName("actual_hours");
        modelBuilder.Entity<Task>().Property(t => t.Number).HasColumnName("number");

        // Настройка таблиц Projects и Users
        modelBuilder.Entity<Project>().ToTable("projects");
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<User>().Property(u => u.FullName).HasColumnName("full_name");
    }
}