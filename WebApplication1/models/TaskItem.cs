using System;

namespace WebApplication1.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        public string Description { get; set; } = null!;

        // Priority 1..5
        public int Priority { get; set; }

        public bool IsHandled { get; set; }

        public string? Location { get; set; }

        // נוספה — שה־Controller משתמש בה בעת יצירה וב־seed
        public DateTime CreatedAt { get; set; }
    }
}