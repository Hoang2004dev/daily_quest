using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyQuest.Domain.Entities
{
    public class UserBadge
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public Guid BadgeId { get; set; }
        public Badge? Badge { get; set; }

        public DateTime UnlockedAt { get; set; } = DateTime.UtcNow;
    }
}
