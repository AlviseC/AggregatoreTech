using System.Windows;

namespace NewsAggregator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Assegna il ViewModel al contesto dati della finestra
            DataContext = new MainViewModel();
        }
    }
}