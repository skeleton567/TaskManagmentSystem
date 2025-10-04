using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Entities;


namespace TaskManagementAPI.Data
{
    public class TaskManagementDbContext : DbContext
    {
        public TaskManagementDbContext(DbContextOptions<TaskManagementDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<UserTask> UserTasks { get; set; } = null!;
        public DbSet<TaskComment> TaskComments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserTask>()
                .HasOne(t => t.Category)
                .WithMany()
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserTask>()
                .HasOne(t => t.AssignedTo)
                .WithMany()
                .HasForeignKey(t => t.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserTask>()
                .HasOne(t => t.CreatedBy)
                .WithMany()
                .HasForeignKey(t => t.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskComment>()
                .HasOne(tc => tc.UserTask)
                .WithMany()
                .HasForeignKey(tc => tc.UserTaskId);

            modelBuilder.Entity<TaskComment>()
                .HasOne(tc => tc.User)
                .WithMany()
                .HasForeignKey(tc => tc.UserId);

            var adminId = Guid.Parse("977e39cb-70da-4051-9e17-c2b444c6c906");
            var managerId = Guid.Parse("9328147a-c2de-4352-90bd-95a30ea725e7");
            var userId = Guid.Parse("e6350093-0f16-4084-a7ca-2c8ef013d160");

            var categoryId = Guid.Parse("cb8ccd2c-cc60-48d5-8eb5-1698e786657a");
            var taskId = Guid.Parse("f74f4ac3-8834-493f-9d0f-eb85348fc4b0");

            var createdAt = new DateTime(2025, 10, 4, 14, 57, 46, DateTimeKind.Utc);
            var updatedAt = createdAt;
            var dueDate = createdAt.AddDays(7);

            var adminHash = "$2a$11$WPV32Vel1YKSHbuovaLI0efw9HNBTMAaMx4UqJvJK18ANvT2Uv62S";
            var managerHash = "$2a$11$hzh5iJKjSw8R/Ad6/QDPR.CJHko/GO1qdiFl1NZP0mOujGNbhBvNu";
            var userHash = "$2a$11$FX7rKfjxb3xW2aL7eRIMEeVDylE5BZu9A/k7SXGzb2QBGpnbToGH.";

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = adminId,
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = adminHash,
                    Role = UserRole.Admin,
                    CreatedAt = createdAt,
                    UpdatedAt = updatedAt
                },
                new User
                {
                    Id = managerId,
                    Username = "manager",
                    Email = "manager@example.com",
                    PasswordHash = managerHash,
                    Role = UserRole.Manager,
                    CreatedAt = createdAt,
                    UpdatedAt = updatedAt
                },
                new User
                {
                    Id = userId,
                    Username = "user",
                    Email = "user@example.com",
                    PasswordHash = userHash,
                    Role = UserRole.User,
                    CreatedAt = createdAt,
                    UpdatedAt = updatedAt
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = categoryId,
                    Name = "Development",
                    Description = "Tasks related to software development",
                    Color = "#FF5733",
                    CreatedAt = createdAt
                }
            );

            modelBuilder.Entity<UserTask>().HasData(
                new UserTask
                {
                    Id = taskId,
                    Title = "Initial Setup",
                    Description = "Setup database and project structure",
                    CategoryId = categoryId,
                    AssignedToUserId = userId,
                    CreatedByUserId = adminId,
                    Priority = UserTaskPriority.High,
                    Status = UserTaskStatus.Pending,
                    DueDate = dueDate,
                    CreatedAt = createdAt,
                    UpdatedAt = updatedAt
                }
            );

        }
    }
    
}
