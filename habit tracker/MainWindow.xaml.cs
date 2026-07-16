using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using habit_tracker.Database;
using habit_tracker.Models;
using habit_tracker.Helpers;
using habit_tracker.UI;

namespace habit_tracker
{
    public partial class MainWindow : Window
    {
        private List<Habit> _habitsList = new List<Habit>();
        private DispatcherTimer _liveTimer = new DispatcherTimer();
        private bool _isDarkMode = false;

        private readonly string[] _quotes = new string[]
        {
            "\"Your habits will determine your future.\" — Jack Canfield",
            "\"We are what we repeatedly do. Excellence, then, is not an act, but a habit.\" — Aristotle",
            "\"Motivation is what gets you started. Habit is what keeps you going.\" — Jim Ryun",
            "\"Small daily improvements over time lead to stunning results.\" — Robin Sharma",
            "\"It is easier to prevent bad habits than to break them.\" — Benjamin Franklin"
        };

        public MainWindow()
        {
            InitializeComponent();
            InitializeLiveDateTime();
            
            // Set start date to today
            DateStart.SelectedDate = DateTime.Today;

            // Load Database
            try
            {
                DbConnection.InitializeDatabase();
                TxtDbStatus.Text = "Connected 🟢";
                TxtDbStatus.Foreground = System.Windows.Media.Brushes.Green;
            }
            catch (Exception ex)
            {
                TxtDbStatus.Text = "Disconnected 🔴";
                TxtDbStatus.Foreground = System.Windows.Media.Brushes.Red;
                CustomMessageBox.Show($"Could not connect to SQL Server database.\nError: {ex.Message}", "Database Error", false, "❌", this);
            }

            // Load initial habits list
            LoadHabits();
            UpdateDashboardStats();
            SelectQuote();
        }

        private void InitializeLiveDateTime()
        {
            _liveTimer.Interval = TimeSpan.FromSeconds(1);
            _liveTimer.Tick += (s, e) =>
            {
                TxtLiveDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
                TxtLiveTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            };
            _liveTimer.Start();
        }

        private void SelectQuote()
        {
            var rand = new Random();
            TxtQuote.Text = _quotes[rand.Next(_quotes.Length)];
        }

        private void LoadHabits()
        {
            try
            {
                _habitsList.Clear();
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT * FROM Habits ORDER BY HabitID DESC";
                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var habit = new Habit
                            {
                                HabitID = Convert.ToInt32(reader["HabitID"]),
                                HabitName = reader["HabitName"].ToString() ?? string.Empty,
                                Category = reader["Category"].ToString() ?? string.Empty,
                                Priority = reader["Priority"].ToString() ?? string.Empty,
                                DailyGoal = reader["DailyGoal"].ToString() ?? string.Empty,
                                ReminderTime = reader["ReminderTime"].ToString() ?? string.Empty,
                                StartDate = Convert.ToDateTime(reader["StartDate"]),
                                Notes = reader["Notes"] == DBNull.Value ? string.Empty : reader["Notes"].ToString() ?? string.Empty,
                                Color = reader["Color"].ToString() ?? "#3B82F6",
                                Status = reader["Status"].ToString() ?? "Pending",
                                Progress = Convert.ToInt32(reader["Progress"]),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            };
                            _habitsList.Add(habit);
                        }
                    }
                }
                
                GridHabits.ItemsSource = null;
                GridHabits.ItemsSource = _habitsList;

                if (_habitsList.Count == 0)
                {
                    PanelEmptyState.Visibility = Visibility.Visible;
                }
                else
                {
                    PanelEmptyState.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show($"Failed to load habits.\n{ex.Message}", "Error", false, "❌", this);
            }
        }

        private void UpdateDashboardStats()
        {
            int total = _habitsList.Count;
            int completed = _habitsList.FindAll(h => h.Status == "Completed").Count;
            double completionRate = total > 0 ? ((double)completed / total) * 100 : 0;

            TxtTotalHabits.Text = total.ToString();
            TxtHabitsCompleted.Text = completed.ToString();
            TxtCompletionPercent.Text = $"{Math.Round(completionRate)}%";
            
            // Mock streaks for demo
            TxtTodayStreak.Text = completed > 0 ? $"{completed} Days" : "0 Days";
            TxtLongestStreak.Text = total > 0 ? $"{total} Days" : "0 Days";

            ProgressToday.Value = completionRate;
            ProgressMonthly.Value = completionRate;
            TxtProgressTodayLabel.Text = $"{Math.Round(completionRate)}% Completed Today";

            // Achievements Unlocking Logic
            Badge1Status.Text = total > 0 ? "Unlocked ✔" : "Locked 🔒";
            Badge1Status.Foreground = total > 0 ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Gray;

            Badge2Status.Text = completed >= 2 ? "Unlocked ✔" : "Locked 🔒";
            Badge2Status.Foreground = completed >= 2 ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Gray;

            Badge3Status.Text = (completionRate == 100 && total > 0) ? "Unlocked ✔" : "Locked 🔒";
            Badge3Status.Foreground = (completionRate == 100 && total > 0) ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Gray;

            Badge4Status.Text = total >= 5 ? "Unlocked ✔" : "Locked 🔒";
            Badge4Status.Foreground = total >= 5 ? System.Windows.Media.Brushes.Green : System.Windows.Media.Brushes.Gray;
        }

        // NAVIGATION HANDLERS
        private void BtnNav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button clickedButton)
            {
                // Reset visual highlight for all navigation buttons
                BtnNavDashboard.Tag = null;
                BtnNavHabits.Tag = null;
                BtnNavCalendar.Tag = null;
                BtnNavReports.Tag = null;
                BtnNavAchievements.Tag = null;
                BtnNavSettings.Tag = null;

                // Highlight clicked button
                clickedButton.Tag = "Active";

                // Change Selected Tab
                if (clickedButton == BtnNavDashboard) MainTabControl.SelectedIndex = 0;
                else if (clickedButton == BtnNavHabits) MainTabControl.SelectedIndex = 1;
                else if (clickedButton == BtnNavCalendar) MainTabControl.SelectedIndex = 2;
                else if (clickedButton == BtnNavReports) MainTabControl.SelectedIndex = 3;
                else if (clickedButton == BtnNavAchievements) MainTabControl.SelectedIndex = 4;
                else if (clickedButton == BtnNavSettings) MainTabControl.SelectedIndex = 5;
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            bool confirm = CustomMessageBox.Show("Are you sure you want to exit HabitFlow?", "Exit HabitFlow", true, "⚠", this, _isDarkMode ? "dark" : "light");
            if (confirm)
            {
                Application.Current.Shutdown();
            }
        }

        // THEME TOGGLE
        private void BtnThemeToggle_Click(object sender, RoutedEventArgs e)
        {
            _isDarkMode = !_isDarkMode;

            var converter = new System.Windows.Media.BrushConverter();
            if (_isDarkMode)
            {
                BtnThemeToggle.Content = "☀️ Mode";
                Application.Current.Resources["WindowBackgroundBrush"] = converter.ConvertFromString("#111827");
                Application.Current.Resources["CardBackgroundBrush"] = converter.ConvertFromString("#1F2937");
                Application.Current.Resources["CardBorderBrush"] = converter.ConvertFromString("#374151");
                Application.Current.Resources["PrimaryTextBrush"] = converter.ConvertFromString("#F9FAFB");
                Application.Current.Resources["SecondaryTextBrush"] = converter.ConvertFromString("#9CA3AF");
                Application.Current.Resources["SidebarBackgroundBrush"] = converter.ConvertFromString("#1F2937");
                Application.Current.Resources["SidebarTextBrush"] = converter.ConvertFromString("#D1D5DB");
                Application.Current.Resources["GridHeaderBackgroundBrush"] = converter.ConvertFromString("#111827");
                Application.Current.Resources["GridRowAlternateBrush"] = converter.ConvertFromString("#1F2937");
            }
            else
            {
                BtnThemeToggle.Content = "🌙 Mode";
                Application.Current.Resources["WindowBackgroundBrush"] = converter.ConvertFromString("#F4F7FC");
                Application.Current.Resources["CardBackgroundBrush"] = converter.ConvertFromString("#FFFFFF");
                Application.Current.Resources["CardBorderBrush"] = converter.ConvertFromString("#E5E7EB");
                Application.Current.Resources["PrimaryTextBrush"] = converter.ConvertFromString("#1F2937");
                Application.Current.Resources["SecondaryTextBrush"] = converter.ConvertFromString("#6B7280");
                Application.Current.Resources["SidebarBackgroundBrush"] = converter.ConvertFromString("#FFFFFF");
                Application.Current.Resources["SidebarTextBrush"] = converter.ConvertFromString("#374151");
                Application.Current.Resources["GridHeaderBackgroundBrush"] = converter.ConvertFromString("#F3F4F6");
                Application.Current.Resources["GridRowAlternateBrush"] = converter.ConvertFromString("#F9FAFB");
            }

            // Reload colors on GUI
            LoadHabits();
        }

        // CRUD LOGIC
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtHabitName.Text))
            {
                CustomMessageBox.Show("Please enter a Habit Name.", "Input Validation", false, "⚠", this, _isDarkMode ? "dark" : "light");
                return;
            }

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // Duplicate Checking
                    string checkSql = "SELECT COUNT(*) FROM Habits WHERE HabitName = @HabitName";
                    using (var checkCmd = new SqlCommand(checkSql, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@HabitName", TxtHabitName.Text.Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            CustomMessageBox.Show("A habit with this name already exists.", "Duplicate Habit", false, "⚠", this, _isDarkMode ? "dark" : "light");
                            return;
                        }
                    }

                    string category = (ComboCategory.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Routine";
                    string priority = (ComboPriority.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Medium";
                    string dailyGoal = TxtDailyGoal.Text.Trim();
                    string reminderTime = TxtReminderTime.Text.Trim();
                    DateTime startDate = DateStart.SelectedDate ?? DateTime.Today;
                    string notes = TxtNotes.Text.Trim();
                    string color = (ComboColor.SelectedItem as ComboBoxItem)?.Tag.ToString() ?? "#3B82F6";
                    string status = (ComboStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Pending";
                    int progress = status == "Completed" ? 100 : 0;

                    string insertSql = @"
                        INSERT INTO Habits (HabitName, Category, Priority, DailyGoal, ReminderTime, StartDate, Notes, Color, Status, Progress)
                        VALUES (@HabitName, @Category, @Priority, @DailyGoal, @ReminderTime, @StartDate, @Notes, @Color, @Status, @Progress)";

                    using (var cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@HabitName", TxtHabitName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@Priority", priority);
                        cmd.Parameters.AddWithValue("@DailyGoal", dailyGoal);
                        cmd.Parameters.AddWithValue("@ReminderTime", reminderTime);
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@Notes", notes);
                        cmd.Parameters.AddWithValue("@Color", color);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Progress", progress);

                        cmd.ExecuteNonQuery();
                    }
                }

                CustomMessageBox.Show("Habit added successfully!", "Success", false, "✔", this, _isDarkMode ? "dark" : "light");
                ClearForm();
                LoadHabits();
                UpdateDashboardStats();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show($"Failed to save habit.\n{ex.Message}", "Error", false, "❌", this, _isDarkMode ? "dark" : "light");
            }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxtHabitId.Text))
            {
                CustomMessageBox.Show("Please select a habit from the list to update.", "Selection Required", false, "ℹ", this, _isDarkMode ? "dark" : "light");
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtHabitName.Text))
            {
                CustomMessageBox.Show("Please enter a Habit Name.", "Input Validation", false, "⚠", this, _isDarkMode ? "dark" : "light");
                return;
            }

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string category = (ComboCategory.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Routine";
                    string priority = (ComboPriority.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Medium";
                    string dailyGoal = TxtDailyGoal.Text.Trim();
                    string reminderTime = TxtReminderTime.Text.Trim();
                    DateTime startDate = DateStart.SelectedDate ?? DateTime.Today;
                    string notes = TxtNotes.Text.Trim();
                    string color = (ComboColor.SelectedItem as ComboBoxItem)?.Tag.ToString() ?? "#3B82F6";
                    string status = (ComboStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Pending";
                    int progress = status == "Completed" ? 100 : 0;
                    int habitId = int.Parse(TxtHabitId.Text);

                    string updateSql = @"
                        UPDATE Habits
                        SET HabitName = @HabitName, Category = @Category, Priority = @Priority, DailyGoal = @DailyGoal, 
                            ReminderTime = @ReminderTime, StartDate = @StartDate, Notes = @Notes, Color = @Color, 
                            Status = @Status, Progress = @Progress
                        WHERE HabitID = @HabitID";

                    using (var cmd = new SqlCommand(updateSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@HabitName", TxtHabitName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@Priority", priority);
                        cmd.Parameters.AddWithValue("@DailyGoal", dailyGoal);
                        cmd.Parameters.AddWithValue("@ReminderTime", reminderTime);
                        cmd.Parameters.AddWithValue("@StartDate", startDate);
                        cmd.Parameters.AddWithValue("@Notes", notes);
                        cmd.Parameters.AddWithValue("@Color", color);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@Progress", progress);
                        cmd.Parameters.AddWithValue("@HabitID", habitId);

                        cmd.ExecuteNonQuery();
                    }
                }

                CustomMessageBox.Show("Habit updated successfully!", "Success", false, "✔", this, _isDarkMode ? "dark" : "light");
                ClearForm();
                LoadHabits();
                UpdateDashboardStats();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show($"Failed to update habit.\n{ex.Message}", "Error", false, "❌", this, _isDarkMode ? "dark" : "light");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxtHabitId.Text))
            {
                CustomMessageBox.Show("Please select a habit from the list to delete.", "Selection Required", false, "ℹ", this, _isDarkMode ? "dark" : "light");
                return;
            }

            bool confirm = CustomMessageBox.Show("Are you sure you want to delete this habit permanently?", "Confirm Delete", true, "❌", this, _isDarkMode ? "dark" : "light");
            if (!confirm) return;

            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string deleteSql = "DELETE FROM Habits WHERE HabitID = @HabitID";
                    using (var cmd = new SqlCommand(deleteSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@HabitID", int.Parse(TxtHabitId.Text));
                        cmd.ExecuteNonQuery();
                    }
                }

                CustomMessageBox.Show("Habit deleted successfully.", "Success", false, "✔", this, _isDarkMode ? "dark" : "light");
                ClearForm();
                LoadHabits();
                UpdateDashboardStats();
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show($"Failed to delete habit.\n{ex.Message}", "Error", false, "❌", this, _isDarkMode ? "dark" : "light");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            TxtHabitId.Text = string.Empty;
            TxtHabitName.Text = string.Empty;
            ComboCategory.SelectedIndex = 0;
            ComboPriority.SelectedIndex = 0;
            TxtDailyGoal.Text = "1 Time";
            TxtReminderTime.Text = "08:00 AM";
            DateStart.SelectedDate = DateTime.Today;
            TxtNotes.Text = string.Empty;
            ComboColor.SelectedIndex = 0;
            ComboStatus.SelectedIndex = 0;
            GridHabits.SelectedItem = null;
        }

        private void GridHabits_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridHabits.SelectedItem is Habit selectedHabit)
            {
                TxtHabitId.Text = selectedHabit.HabitID.ToString();
                TxtHabitName.Text = selectedHabit.HabitName;
                
                // Select Category
                foreach (ComboBoxItem item in ComboCategory.Items)
                {
                    if (item.Content.ToString() == selectedHabit.Category)
                    {
                        ComboCategory.SelectedItem = item;
                        break;
                    }
                }

                // Select Priority
                foreach (ComboBoxItem item in ComboPriority.Items)
                {
                    if (item.Content.ToString() == selectedHabit.Priority)
                    {
                        ComboPriority.SelectedItem = item;
                        break;
                    }
                }

                TxtDailyGoal.Text = selectedHabit.DailyGoal;
                TxtReminderTime.Text = selectedHabit.ReminderTime;
                DateStart.SelectedDate = selectedHabit.StartDate;
                TxtNotes.Text = selectedHabit.Notes;

                // Select Color
                foreach (ComboBoxItem item in ComboColor.Items)
                {
                    if (item.Tag.ToString() == selectedHabit.Color)
                    {
                        ComboColor.SelectedItem = item;
                        break;
                    }
                }

                // Select Status
                foreach (ComboBoxItem item in ComboStatus.Items)
                {
                    if (item.Content.ToString() == selectedHabit.Status)
                    {
                        ComboStatus.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        // QUICK ACTION: MARK COMPLETED
        private void BtnMarkComplete_Click(object sender, RoutedEventArgs e)
        {
            if (GridHabits.SelectedItem is Habit selectedHabit)
            {
                try
                {
                    using (var conn = DbConnection.GetConnection())
                    {
                        conn.Open();
                        string sql = "UPDATE Habits SET Status = 'Completed', Progress = 100 WHERE HabitID = @HabitID";
                        using (var cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@HabitID", selectedHabit.HabitID);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadHabits();
                    UpdateDashboardStats();
                    CustomMessageBox.Show("Habit marked as completed! Keep going! 🎉", "Habit Completed", false, "✔", this, _isDarkMode ? "dark" : "light");
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show($"Failed to mark complete.\n{ex.Message}", "Error", false, "❌", this, _isDarkMode ? "dark" : "light");
                }
            }
            else
            {
                CustomMessageBox.Show("Please select a habit from the grid first.", "Selection Required", false, "ℹ", this, _isDarkMode ? "dark" : "light");
            }
        }

        // SEARCH & FILTER LOGIC
        private void SearchFilter_Changed(object sender, EventArgs e)
        {
            if (GridHabits == null) return; // Prevent calls during UI components initialization

            string searchKeyword = TxtSearchKeyword.Text.Trim().ToLower();
            string selectedCat = (ComboFilterCategory.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All Categories";
            string selectedPriority = (ComboFilterPriority.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All Priorities";
            string selectedStatus = (ComboFilterStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All Statuses";

            var filtered = _habitsList.FindAll(h =>
            {
                bool matchesKeyword = string.IsNullOrEmpty(searchKeyword) || 
                                     h.HabitName.ToLower().Contains(searchKeyword) ||
                                     h.Notes.ToLower().Contains(searchKeyword);
                
                bool matchesCat = selectedCat == "All Categories" || h.Category == selectedCat;
                bool matchesPriority = selectedPriority == "All Priorities" || h.Priority == selectedPriority;
                bool matchesStatus = selectedStatus == "All Statuses" || h.Status == selectedStatus;

                return matchesKeyword && matchesCat && matchesPriority && matchesStatus;
            });

            GridHabits.ItemsSource = null;
            GridHabits.ItemsSource = filtered;

            if (filtered.Count == 0) PanelEmptyState.Visibility = Visibility.Visible;
            else PanelEmptyState.Visibility = Visibility.Collapsed;
        }

        private void BtnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            TxtSearchKeyword.Text = string.Empty;
            ComboFilterCategory.SelectedIndex = 0;
            ComboFilterPriority.SelectedIndex = 0;
            ComboFilterStatus.SelectedIndex = 0;
            LoadHabits();
        }

        // DATA INTEGRATION / EXPORTS
        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (_habitsList.Count == 0)
            {
                CustomMessageBox.Show("No habits to export.", "Export Information", false, "ℹ", this, _isDarkMode ? "dark" : "light");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = "HabitFlow_Export.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    ExportHelper.ExportToCsv(_habitsList, saveFileDialog.FileName);
                    CustomMessageBox.Show("Data exported successfully to CSV!", "Success", false, "✔", this, _isDarkMode ? "dark" : "light");
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show($"Failed to export CSV.\n{ex.Message}", "Error", false, "❌", this, _isDarkMode ? "dark" : "light");
                }
            }
        }

        private void BtnExportPdf_Click(object sender, RoutedEventArgs e)
        {
            if (_habitsList.Count == 0)
            {
                CustomMessageBox.Show("No habits to export.", "Export Information", false, "ℹ", this, _isDarkMode ? "dark" : "light");
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "HTML Page (*.html)|*.html",
                FileName = "HabitFlow_Report.html"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    ExportHelper.ExportToHtmlReport(_habitsList, saveFileDialog.FileName);
                    CustomMessageBox.Show("PDF report generated as HTML page! Open it in your web browser and press Ctrl+P to save as PDF.", "Success", false, "✔", this, _isDarkMode ? "dark" : "light");
                    
                    // Option to open report in default browser immediately
                    bool open = CustomMessageBox.Show("Would you like to open the report in your web browser now?", "Open Report", true, "ℹ", this, _isDarkMode ? "dark" : "light");
                    if (open)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show($"Failed to generate HTML report.\n{ex.Message}", "Error", false, "❌", this, _isDarkMode ? "dark" : "light");
                }
            }
        }

        // SETTINGS TAB BUTTONS
        private void BtnTestDbConnection_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    CustomMessageBox.Show("Connection to SQL Server (LocalDB) successful!\nDatabase: HabitTrackerDB", "Connection Tester", false, "✔", this, _isDarkMode ? "dark" : "light");
                }
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show($"Connection failed!\nError: {ex.Message}", "Connection Tester", false, "❌", this, _isDarkMode ? "dark" : "light");
            }
        }
    }
}