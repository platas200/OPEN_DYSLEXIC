using MenuPrincipal.Views.Imagenes;
using MenuPrincipal.Views.Videos;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MenuPrincipal.Views.Cuento;
using MenuPrincipal.Views.Fonologia;
using MenuPrincipal.Views.Decodificacion;

namespace MenuPrincipal.Views
{
    public partial class HubView : UserControl
    {
        public HubView()
        {
            InitializeComponent();
        }

        // VIDEOS
        private void Videos_Click(object sender, MouseButtonEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new DictadoVideoView();
        }

        // IMÁGENES
        private void Imagenes_Click(object sender, MouseButtonEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new ConstruccionPalabraView();
        }

        // REGRESAR
        private void btnRegresar_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new InicioView();
        }

        // CUENTO
        private void Cuento_Click(object sender, MouseButtonEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content = new CuentoView();
        }
        private void Fonologia_Click(object sender, MouseButtonEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new FonologiaView();
        }
        private void Decodificacion_Click(object sender, MouseButtonEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new DecodificacionView();
        }
    }
}
