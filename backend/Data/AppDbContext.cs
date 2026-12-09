using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // --- Настройка таблицы Tasks ---
        modelBuilder.Entity<TaskItem>().ToTable("tasks");
        modelBuilder.Entity<TaskItem>().Property(t => t.ProjectId).HasColumnName("project_id");
        modelBuilder.Entity<TaskItem>().Property(t => t.CreatedByUserId).HasColumnName("created_by_user_id");
        modelBuilder.Entity<TaskItem>().Property(t => t.AssigneeUserId).HasColumnName("assignee_user_id");
        modelBuilder.Entity<TaskItem>().Property(t => t.CreatedAt).HasColumnName("created_at");
        modelBuilder.Entity<TaskItem>().Property(t => t.ActualHours).HasColumnName("actual_hours");
        modelBuilder.Entity<TaskItem>().Property(t => t.Number).HasColumnName("number");

        // --- Настройка таблицы Projects ---
        modelBuilder.Entity<Project>().ToTable("projects");

        // --- Настройка таблицы Users ---
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<User>().Property(u => u.FullName).HasColumnName("full_name");
        modelBuilder.Entity<User>().Property(u => u.Username).HasColumnName("username");
        modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasColumnName("password_hash");
        modelBuilder.Entity<User>().Property(u => u.Role).HasColumnName("role");

        // --- НАЧАЛЬНЫЕ ДАННЫЕ (Seed) ---
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Иванов Иван", Username = "manager", PasswordHash = "$2a$11$r9Wq5Yq1r.t5U9i.2QZ/1e0mK5pD5x5P9yX6T4Q3w2E1r0T9y8U7i", Role = "Manager" },
            new User { Id = 2, FullName = "Петров Петр", Username = "employee", PasswordHash = "$2a$11$r9Wq5Yq1r.t5U9i.2QZ/1e0mK5pD5x5P9yX6T4Q3w2E1r0T9y8U7i", Role = "Employee" }
        );
    }
}