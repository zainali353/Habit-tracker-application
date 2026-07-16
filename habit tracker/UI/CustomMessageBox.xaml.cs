using System.Windows;
using System.Windows.Controls;

namespace habit_tracker.UI
{
    public partial class CustomMessageBox : Window
    {
        public bool Result { get; private set; } = false;

        public CustomMessageBox(string message, string title, bool showCancel, string icon = "ℹ", string theme = "light")
        {
            InitializeComponent();
            TxtMessage.Text = message;
            TxtTitle.Text = title;
            TxtIcon.Text = icon;

            if (showCancel)
            {
                BtnCancel.Visibility = Visibility.Visible;
            }

            // Set icon color based on icon type
            if (icon == "✔") TxtIcon.Foreground = System.Windows.Media.Brushes.Green;
            else if (icon == "⚠") TxtIcon.Foreground = System.Windows.Media.Brushes.Orange;
            else if (icon == "❌") TxtIcon.Foreground = System.Windows.Media.Brushes.Red;
            else TxtIcon.Foreground = System.Windows.Media.Brushes.DodgerBlue;

            if (theme == "dark")
            {
                // Simple dark style override
                var converter = new System.Windows.Media.BrushConverter();
                var darkBg = (System.Windows.Media.Brush?)converter.ConvertFromString("#1F2937");
                var textCol = (System.Windows.Media.Brush?)converter.ConvertFromString("#F9FAFB");
                var footerBg = (System.Windows.Media.Brush?)converter.ConvertFromString("#111827");
                
                if (this.Content is Border mainBorder)
                {
                    if (darkBg != null) mainBorder.Background = darkBg;
                    mainBorder.BorderBrush = (System.Windows.Media.Brush?)converter.ConvertFromString("#374151");
                    
                    TxtMessage.Foreground = textCol;
                    
                    if (mainBorder.Child is Grid grid)
                    {
                        foreach (UIElement child in grid.Children)
                        {
                            if (child is Border footer && Grid.GetRow(footer) == 2)
                            {
                                if (footerBg != null) footer.Background = footerBg;
                            }
                        }
                    }
                }
            }
        }

        public static bool Show(string message, string title = "HabitFlow", bool showCancel = false, string icon = "ℹ", Window? owner = null, string theme = "light")
        {
            var msgBox = new CustomMessageBox(message, title, showCancel, icon, theme);
            if (owner != null)
            {
                msgBox.Owner = owner;
            }
            msgBox.ShowDialog();
            return msgBox.Result;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            Result = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Result = false;
            Close();
        }
    }
}
