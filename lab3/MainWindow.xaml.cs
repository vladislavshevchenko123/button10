using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace lab3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void TimerButton_Click(object sender, RoutedEventArgs e)
        {
            TimerButton.IsEnabled = false;

            for (int i = 10; i > 0; i--)
            {
                TimerButton.Content = $"({i})";
                await Task.Delay(1000);
            }

            TimerButton.Content = "Нажми меня";
            TimerButton.IsEnabled = true;
        }
    }
}