using System;

namespace habit_tracker.Models
{
    public class Habit
    {
        public int HabitID { get; set; }
        public string HabitName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string DailyGoal { get; set; } = string.Empty;
        public string ReminderTime { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Today;
        public string Notes { get; set; } = string.Empty;
        public string Color { get; set; } = "#3B82F6"; // default blue
        public string Status { get; set; } = "Pending"; // Pending, Completed, Overdue
        public int Progress { get; set; } = 0; // 0 to 100
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
