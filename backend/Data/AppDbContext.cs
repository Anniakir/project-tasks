using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Status> Statuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // --- Справочник ролей ---
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<Role>().Property(r => r.Code).HasColumnName("code").IsRequired();
        modelBuilder.Entity<Role>().Property(r => r.Name).HasColumnName("name").IsRequired();
        modelBuilder.Entity<Role>().HasIndex(r => r.Code).IsUnique();
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Code = "Manager",  Name = "Руководитель" },
            new Role { Id = 2, Code = "Employee", Name = "Сотрудник" },
            new Role { Id = 3, Code = "Director", Name = "Директор" }
        );

        // --- Справочник статусов ---
        modelBuilder.Entity<Status>().ToTable("statuses");
        modelBuilder.Entity<Status>().Property(s => s.Code).HasColumnName("code").IsRequired();
        modelBuilder.Entity<Status>().Property(s => s.Name).HasColumnName("name").IsRequired();
        modelBuilder.Entity<Status>().HasIndex(s => s.Code).IsUnique();
        modelBuilder.Entity<Status>().HasData(
            new Status { Id = 1, Code = "New",        Name = "Новая" },
            new Status { Id = 2, Code = "InProgress", Name = "В работе" },
            new Status { Id = 3, Code = "Closed",     Name = "Выполнена" },
            new Status { Id = 4, Code = "Cancelled",  Name = "Отменена" }
        );

        // --- Projects ---
        modelBuilder.Entity<Project>().ToTable("projects");

        // --- Users ---
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<User>().Property(u => u.FullName).HasColumnName("full_name");
        modelBuilder.Entity<User>().Property(u => u.Username).HasColumnName("username");
        modelBuilder.Entity<User>().Property(u => u.PasswordHash).HasColumnName("password_hash");
        modelBuilder.Entity<User>().Property(u => u.RoleId).HasColumnName("role_id");
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.RoleRef).WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);

        // --- Tasks ---
        modelBuilder.Entity<TaskItem>().ToTable("tasks");
        modelBuilder.Entity<TaskItem>().Property(t => t.ProjectId).HasColumnName("project_id");
        modelBuilder.Entity<TaskItem>().Property(t => t.CreatedByUserId).HasColumnName("created_by_user_id");
        modelBuilder.Entity<TaskItem>().Property(t => t.AssigneeUserId).HasColumnName("assignee_user_id");
        modelBuilder.Entity<TaskItem>().Property(t => t.CreatedAt).HasColumnName("created_at");
        modelBuilder.Entity<TaskItem>().Property(t => t.ActualHours).HasColumnName("actual_hours");
        modelBuilder.Entity<TaskItem>().Property(t => t.Number).HasColumnName("number");
        modelBuilder.Entity<TaskItem>().Property(t => t.StatusId).HasColumnName("status_id");

        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.StatusRef).WithMany(s => s.Tasks)
            .HasForeignKey(t => t.StatusId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>()
            .HasOne<Project>().WithMany()
            .HasForeignKey(t => t.ProjectId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>()
            .HasOne<User>().WithMany()
            .HasForeignKey(t => t.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>()
            .HasOne<User>().WithMany()
            .HasForeignKey(t => t.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskItem>().HasIndex(t => t.StatusId).HasDatabaseName("tasks_status_idx");
        modelBuilder.Entity<TaskItem>().HasIndex(t => t.ProjectId).HasDatabaseName("tasks_project_id_idx");

        // --- Seed: пользователи (RoleId вместо строки) ---
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Иванов Иван", Username = "manager",  RoleId = 1, PasswordHash = "$2a$11$VZ513oXHGfJV/pmqwST49.eZr3Y7PRa.Qm5J9ws8K5hj926Wl9Y42" },
            new User { Id = 2, FullName = "Петров Петр", Username = "employee", RoleId = 2, PasswordHash = "$2a$11$1qlwvzABhILu4t0IJkxQR.D8NI3g9PDB7WG39l4tmFii/i9uCbEZS" }
        );
    }
}