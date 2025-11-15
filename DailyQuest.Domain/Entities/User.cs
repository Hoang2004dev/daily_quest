using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyQuest.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;

        public int Level { get; set; } = 1;
        public int Exp { get; set; } = 0;

        public int CurrentStreak { get; set; } = 0;
        public int LongestStreak { get; set; } = 0;

        // Navigation
        public List<TaskTemplate>? TaskTemplates { get; set; }
        public List<DailyTask>? DailyTasks { get; set; }
        public List<UserBadge>? UserBadges { get; set; }
        public List<StreakRecord>? StreakRecords { get; set; }
        public List<HeatmapRecord>? HeatmapRecords { get; set; }
        public List<LevelHistory>? LevelHistories { get; set; }
        public UserSetting? UserSetting { get; set; }

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
