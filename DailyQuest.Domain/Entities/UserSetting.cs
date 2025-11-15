using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyQuest.Domain.Entities
{
    public class UserSetting
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public TimeOnly? DailyReminderTime { get; set; }
        public bool EnableReminder { get; set; } = true;

        public string Theme { get; set; } = "light";
        public string AvatarStyle { get; set; } = "default";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
