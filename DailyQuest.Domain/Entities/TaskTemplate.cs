using DailyQuest.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyQuest.Domain.Entities
{
    public class TaskTemplate
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public string Title { get; set; } = default!;
        public string? Description { get; set; }

        public TaskDifficulty Difficulty { get; set; } = TaskDifficulty.Medium;

        public RepeatType RepeatType { get; set; } = RepeatType.Daily;
        public string? RepeatCustomCron { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public List<DailyTask>? DailyTasks { get; set; }

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
