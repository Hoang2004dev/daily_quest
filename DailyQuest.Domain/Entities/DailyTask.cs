namespace DailyQuest.Domain.Entities
{
    public class DailyTask
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public Guid TaskTemplateId { get; set; }
        public TaskTemplate? TaskTemplate { get; set; }

        public DateOnly Date { get; set; }  // ngày thực tế

        public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Incomplete;

        public DateTime? CompletedAt { get; set; }

        public int ExpReward { get; set; }    // snapshot EXP từ difficulty

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
