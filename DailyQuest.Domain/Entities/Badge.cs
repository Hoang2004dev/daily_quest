using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyQuest.Domain.Entities
{
    public class Badge
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Icon { get; set; } = default!;

        public int ConditionValue { get; set; }   // Ví dụ: 7 (7-day streak)
        public string ConditionType { get; set; } = default!; // "Streak" | "Tasks" | "Level"
    }
}
