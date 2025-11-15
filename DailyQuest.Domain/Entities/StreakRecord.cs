using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyQuest.Domain.Entities
{
    public class StreakRecord
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public DateOnly Date { get; set; }       // Ngày được tính streak
        public bool Success { get; set; }        // true = giữ streak

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
