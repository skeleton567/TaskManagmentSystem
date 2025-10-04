using System;

namespace TaskManagementAPI.Entities
{
    public enum UserTaskPriority { Low, Medium, High }
    public enum UserTaskStatus { Pending, InProgress, Completed }

    public class UserTask
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public Guid AssignedToUserId { get; set; }
        public User AssignedTo { get; set; } = null!;

        public Guid CreatedByUserId { get; set; }
        public User CreatedBy { get; set; } = null!;

        public UserTaskPriority Priority { get; set; }
        public UserTaskStatus Status { get; set; } = UserTaskStatus.Pending;
        public DateTime DueDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
