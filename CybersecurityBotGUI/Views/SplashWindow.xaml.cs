using System.Windows;
using System.Windows.Input;

namespace CybersecurityBotGUI.Views
{
    // Interaction logic for SplashWindow.xaml
    public partial class SplashWindow : Window
    {
        public SplashWindow()
        {
            InitializeComponent();
            NameBox.Focus();
        }
        private void StartButton_Click(object sender, RoutedEventArgs e) => TryLaunch();
        private void NameBox_KeyDown(object sender, KeyEventArgs e)
        { if (e.Key == Key.Enter) TryLaunch(); }

        private void TryLaunch()
        {
            string name = NameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                NameBox.BorderBrush = System.Windows.Media.Brushes.Red;
                NameBox.Focus();
                return;
            }
            new MainWindow(name).Show();
            Close();
        }
    }
}
