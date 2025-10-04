using System;

namespace TaskManagementAPI.Entities
{
    public class TaskComment
    {
        public Guid Id { get; set; }
        public Guid UserTaskId { get; set; }
        public UserTask UserTask { get; set; } = null!;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
