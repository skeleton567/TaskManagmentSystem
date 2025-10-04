using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskManagmentSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedToUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserTasks_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserTasks_Users_AssignedToUserId",
                        column: x => x.AssignedToUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserTasks_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaskComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskComments_UserTasks_UserTaskId",
                        column: x => x.UserTaskId,
                        principalTable: "UserTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskComments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Color", "CreatedAt", "Description", "Name" },
                values: new object[] { new Guid("cb8ccd2c-cc60-48d5-8eb5-1698e786657a"), "#FF5733", new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "Tasks related to software development", "Development" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "PasswordHash", "Role", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { new Guid("9328147a-c2de-4352-90bd-95a30ea725e7"), new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "manager@example.com", "$2a$11$hzh5iJKjSw8R/Ad6/QDPR.CJHko/GO1qdiFl1NZP0mOujGNbhBvNu", 1, new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "manager" },
                    { new Guid("977e39cb-70da-4051-9e17-c2b444c6c906"), new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "admin@example.com", "$2a$11$WPV32Vel1YKSHbuovaLI0efw9HNBTMAaMx4UqJvJK18ANvT2Uv62S", 0, new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "admin" },
                    { new Guid("e6350093-0f16-4084-a7ca-2c8ef013d160"), new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "user@example.com", "$2a$11$FX7rKfjxb3xW2aL7eRIMEeVDylE5BZu9A/k7SXGzb2QBGpnbToGH.", 2, new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), "user" }
                });

            migrationBuilder.InsertData(
                table: "UserTasks",
                columns: new[] { "Id", "AssignedToUserId", "CategoryId", "CreatedAt", "CreatedByUserId", "Description", "DueDate", "Priority", "Status", "Title", "UpdatedAt" },
                values: new object[] { new Guid("f74f4ac3-8834-493f-9d0f-eb85348fc4b0"), new Guid("e6350093-0f16-4084-a7ca-2c8ef013d160"), new Guid("cb8ccd2c-cc60-48d5-8eb5-1698e786657a"), new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc), new Guid("977e39cb-70da-4051-9e17-c2b444c6c906"), "Setup database and project structure", new DateTime(2025, 10, 11, 14, 57, 46, 0, DateTimeKind.Utc), 2, 0, "Initial Setup", new DateTime(2025, 10, 4, 14, 57, 46, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_UserId",
                table: "TaskComments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_UserTaskId",
                table: "TaskComments",
                column: "UserTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTasks_AssignedToUserId",
                table: "UserTasks",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTasks_CategoryId",
                table: "UserTasks",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTasks_CreatedByUserId",
                table: "UserTasks",
                column: "CreatedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskComments");

            migrationBuilder.DropTable(
                name: "UserTasks");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
