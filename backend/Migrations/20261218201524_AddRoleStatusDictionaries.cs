using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleStatusDictionaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Справочники
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(type: "text", nullable: false),
                    name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statuses", x => x.Id);
                });

            // 2. Заполняем справочники
            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "Id", "code", "name" },
                values: new object[,]
                {
                    { 1, "Manager", "Руководитель" },
                    { 2, "Employee", "Сотрудник" },
                    { 3, "Director", "Директор" }
                });

            migrationBuilder.InsertData(
                table: "statuses",
                columns: new[] { "Id", "code", "name" },
                values: new object[,]
                {
                    { 1, "New", "Новая" },
                    { 2, "InProgress", "В работе" },
                    { 3, "Closed", "Выполнена" },
                    { 4, "Cancelled", "Отменена" }
                });

            // 3. Новые колонки-ссылки
            migrationBuilder.AddColumn<int>(
                name: "role_id",
                table: "users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "status_id",
                table: "tasks",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // 4. Перенос старых строковых значений в FK
            migrationBuilder.Sql(@"
                UPDATE users
                SET role_id = CASE role
                    WHEN 'Manager'  THEN 1
                    WHEN 'Employee' THEN 2
                    WHEN 'Director' THEN 3
                    ELSE 1
                END;
            ");

            migrationBuilder.Sql(@"
                UPDATE tasks
                SET status_id = CASE ""Status""
                    WHEN 'New'        THEN 1
                    WHEN 'InProgress' THEN 2
                    WHEN 'Closed'     THEN 3
                    WHEN 'Cancelled'  THEN 4
                    ELSE 1
                END;
            ");

            // 5. Настоящие BCrypt-хэши для учебных учёток
            migrationBuilder.Sql(@"
                UPDATE users SET password_hash = '$2a$11$VZ513oXHGfJV/pmqwST49.eZr3Y7PRa.Qm5J9ws8K5hj926Wl9Y42'
                WHERE username = 'manager';
            ");

            migrationBuilder.Sql(@"
                UPDATE users SET password_hash = '$2a$11$1qlwvzABhILu4t0IJkxQR.D8NI3g9PDB7WG39l4tmFii/i9uCbEZS'
                WHERE username = 'employee';
            ");

            // 6. Удаляем старые строковые колонки (после переноса!)
            migrationBuilder.DropColumn(
                name: "role",
                table: "users");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "tasks");

            // 7. Индексы
            migrationBuilder.CreateIndex(
                name: "IX_users_role_id",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_username",
                table: "users",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tasks_assignee_user_id",
                table: "tasks",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tasks_created_by_user_id",
                table: "tasks",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "tasks_project_id_idx",
                table: "tasks",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "tasks_status_idx",
                table: "tasks",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_roles_code",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_statuses_code",
                table: "statuses",
                column: "code",
                unique: true);

            // 8. Внешние ключи
            migrationBuilder.AddForeignKey(
                name: "FK_tasks_projects_project_id",
                table: "tasks",
                column: "project_id",
                principalTable: "projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_statuses_status_id",
                table: "tasks",
                column: "status_id",
                principalTable: "statuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_users_assignee_user_id",
                table: "tasks",
                column: "assignee_user_id",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_users_created_by_user_id",
                table: "tasks",
                column: "created_by_user_id",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_users_roles_role_id",
                table: "users",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tasks_projects_project_id",
                table: "tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_tasks_statuses_status_id",
                table: "tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_tasks_users_assignee_user_id",
                table: "tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_tasks_users_created_by_user_id",
                table: "tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_users_roles_role_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_role_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_username",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_tasks_assignee_user_id",
                table: "tasks");

            migrationBuilder.DropIndex(
                name: "IX_tasks_created_by_user_id",
                table: "tasks");

            migrationBuilder.DropIndex(
                name: "tasks_project_id_idx",
                table: "tasks");

            migrationBuilder.DropIndex(
                name: "tasks_status_idx",
                table: "tasks");

            migrationBuilder.DropIndex(
                name: "IX_roles_code",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "IX_statuses_code",
                table: "statuses");

            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "tasks");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "tasks",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}