using System.Windows;
using MenuPrincipal.Views;

namespace MenuPrincipal
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainContent.Content = new InicioView();
        }
    }
}