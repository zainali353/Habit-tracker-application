using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using habit_tracker.Models;

namespace habit_tracker.Helpers
{
    public static class ExportHelper
    {
        public static void ExportToCsv(List<Habit> habits, string filePath)
        {
            var sb = new StringBuilder();
            
            // Write UTF-8 BOM for Excel compatibility
            sb.Append('\uFEFF');

            // Header Row
            sb.AppendLine("HabitID,HabitName,Category,Priority,DailyGoal,ReminderTime,StartDate,Status,Progress,Notes,CreatedDate");

            foreach (var habit in habits)
            {
                sb.AppendLine($"{habit.HabitID}," +
                              $"\"{EscapeCsv(habit.HabitName)}\"," +
                              $"\"{EscapeCsv(habit.Category)}\"," +
                              $"\"{EscapeCsv(habit.Priority)}\"," +
                              $"\"{EscapeCsv(habit.DailyGoal)}\"," +
                              $"\"{EscapeCsv(habit.ReminderTime)}\"," +
                              $"\"{habit.StartDate:yyyy-MM-dd}\"," +
                              $"\"{EscapeCsv(habit.Status)}\"," +
                              $"{habit.Progress}," +
                              $"\"{EscapeCsv(habit.Notes)}\"," +
                              $"\"{habit.CreatedDate:yyyy-MM-dd HH:mm:ss}\"");
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportToHtmlReport(List<Habit> habits, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("    <title>HabitFlow Report</title>");
            sb.AppendLine("    <style>");
            sb.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #F4F7FC; color: #333; margin: 0; padding: 40px; }");
            sb.AppendLine("        .container { max-width: 1000px; margin: 0 auto; background: white; padding: 30px; border-radius: 12px; box-shadow: 0 4px 6px rgba(0,0,0,0.05); }");
            sb.AppendLine("        .header { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #E5E7EB; padding-bottom: 20px; margin-bottom: 30px; }");
            sb.AppendLine("        .header h1 { margin: 0; color: #1E3A8A; font-size: 28px; }");
            sb.AppendLine("        .header p { margin: 5px 0 0 0; color: #6B7280; font-size: 14px; }");
            sb.AppendLine("        .stats { display: flex; gap: 20px; margin-bottom: 30px; }");
            sb.AppendLine("        .card { flex: 1; padding: 15px; border-radius: 8px; color: white; font-weight: bold; text-align: center; }");
            sb.AppendLine("        .card.total { background: linear-gradient(135deg, #3B82F6, #1D4ED8); }");
            sb.AppendLine("        .card.completed { background: linear-gradient(135deg, #10B981, #047857); }");
            sb.AppendLine("        .card.pending { background: linear-gradient(135deg, #F59E0B, #B45309); }");
            sb.AppendLine("        .card.rate { background: linear-gradient(135deg, #8B5CF6, #6D28D9); }");
            sb.AppendLine("        table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            sb.AppendLine("        th, td { padding: 12px 15px; text-align: left; border-bottom: 1px solid #E5E7EB; }");
            sb.AppendLine("        th { background-color: #F9FAFB; color: #374151; font-weight: 600; }");
            sb.AppendLine("        tr:hover { background-color: #F9FAFB; }");
            sb.AppendLine("        .status-badge { padding: 4px 8px; border-radius: 12px; font-size: 12px; font-weight: bold; display: inline-block; }");
            sb.AppendLine("        .status-Completed { background-color: #D1FAE5; color: #065F46; }");
            sb.AppendLine("        .status-Pending { background-color: #FEF3C7; color: #92400E; }");
            sb.AppendLine("        .status-Overdue { background-color: #FEE2E2; color: #991B1B; }");
            sb.AppendLine("        .progress-bar { background-color: #E5E7EB; border-radius: 8px; height: 10px; width: 100px; overflow: hidden; display: inline-block; vertical-align: middle; margin-right: 10px; }");
            sb.AppendLine("        .progress-fill { height: 100%; }");
            sb.AppendLine("        .footer { margin-top: 50px; text-align: center; font-size: 12px; color: #9CA3AF; }");
            sb.AppendLine("        @media print {");
            sb.AppendLine("            body { padding: 0; background: white; }");
            sb.AppendLine("            .container { box-shadow: none; border-radius: 0; padding: 0; }");
            sb.AppendLine("        }");
            sb.AppendLine("    </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("    <div class='container'>");
            sb.AppendLine("        <div class='header'>");
            sb.AppendLine("            <div>");
            sb.AppendLine("                <h1>HabitFlow Report</h1>");
            sb.AppendLine("                <p>Daily Habit Tracker Summary</p>");
            sb.AppendLine("            </div>");
            sb.AppendLine($"            <div><p>Report Generated: {DateTime.Now:yyyy-MM-dd HH:mm}</p></div>");
            sb.AppendLine("        </div>");

            int total = habits.Count;
            int completed = habits.FindAll(h => h.Status == "Completed").Count;
            int pending = habits.FindAll(h => h.Status == "Pending").Count;
            double rate = total > 0 ? Math.Round((double)completed / total * 100) : 0;

            sb.AppendLine("        <div class='stats'>");
            sb.AppendLine($"            <div class='card total'>Total Habits<br><span style='font-size: 24px;'>{total}</span></div>");
            sb.AppendLine($"            <div class='card completed'>Completed<br><span style='font-size: 24px;'>{completed}</span></div>");
            sb.AppendLine($"            <div class='card pending'>Pending / Overdue<br><span style='font-size: 24px;'>{pending}</span></div>");
            sb.AppendLine($"            <div class='card rate'>Success Rate<br><span style='font-size: 24px;'>{rate}%</span></div>");
            sb.AppendLine("        </div>");

            sb.AppendLine("        <table>");
            sb.AppendLine("            <thead>");
            sb.AppendLine("                <tr>");
            sb.AppendLine("                    <th>ID</th>");
            sb.AppendLine("                    <th>Habit Name</th>");
            sb.AppendLine("                    <th>Category</th>");
            sb.AppendLine("                    <th>Priority</th>");
            sb.AppendLine("                    <th>Goal</th>");
            sb.AppendLine("                    <th>Status</th>");
            sb.AppendLine("                    <th>Progress</th>");
            sb.AppendLine("                    <th>Start Date</th>");
            sb.AppendLine("                </tr>");
            sb.AppendLine("            </thead>");
            sb.AppendLine("            <tbody>");

            foreach (var habit in habits)
            {
                sb.AppendLine("                <tr>");
                sb.AppendLine($"                    <td>{habit.HabitID}</td>");
                sb.AppendLine($"                    <td><strong>{habit.HabitName}</strong></td>");
                sb.AppendLine($"                    <td>{habit.Category}</td>");
                sb.AppendLine($"                    <td>{habit.Priority}</td>");
                sb.AppendLine($"                    <td>{habit.DailyGoal}</td>");
                sb.AppendLine($"                    <td><span class='status-badge status-{habit.Status}'>{habit.Status}</span></td>");
                sb.AppendLine($"                    <td>");
                sb.AppendLine($"                        <div class='progress-bar'><div class='progress-fill' style='width: {habit.Progress}%; background-color: {habit.Color};'></div></div>");
                sb.AppendLine($"                        {habit.Progress}%");
                sb.AppendLine($"                    </td>");
                sb.AppendLine($"                    <td>{habit.StartDate:yyyy-MM-dd}</td>");
                sb.AppendLine("                </tr>");
            }

            sb.AppendLine("            </tbody>");
            sb.AppendLine("        </table>");
            sb.AppendLine("        <div class='footer'>");
            sb.AppendLine("            <p>HabitFlow - Built by senior Microsoft WPF developers.</p>");
            sb.AppendLine("        </div>");
            sb.AppendLine("    </div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeCsv(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("\"", "\"\"");
        }
    }
}
