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

namespace FocusTimer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private int seconds = 0;

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            ComboBox.Items.Add(15);
            ComboBox.Items.Add(25);
            ComboBox.Items.Add(45);
            ComboBox.SelectedIndex = 1;

            int minutes = (int)ComboBox.SelectedItem;
            seconds = minutes * 60;
            VremLBL.Content = $"{minutes:D2}:00";
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            seconds--;

            if (seconds <= 0)
            {
                timer.Stop();
                StartBTN.Content = "Старт";
                MessageBox.Show("Время вышло!");
                return;
            }
            int min = seconds / 60;
            int sec = seconds % 60;
            VremLBL.Content = $"{min:D2}:{sec:D2}";
        }

        private void StartBTN_Click(object sender, RoutedEventArgs e)
        {
            if (StartBTN.Content.ToString() == "Старт")
            {
                timer.Start();
                StartBTN.Content = "Стоп";
            }
            else
            {
                timer.Stop();
                StartBTN.Content = "Старт";
            }
        }

        private void SbrosBTN_Click(object sender, RoutedEventArgs e)
        {
            timer.Stop();
            if (ComboBox.SelectedItem != null)
            {
                int min = (int)ComboBox.SelectedItem;
                seconds = min * 60;
                VremLBL.Content = $"{min:D2}:00";
            }
            StartBTN.Content = "Старт";
        }
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int min = (int)ComboBox.SelectedItem;
            seconds = min * 60;
            VremLBL.Content = $"{min:D2}:00";
        }
    }
}
        