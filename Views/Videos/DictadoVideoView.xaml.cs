using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MenuPrincipal.Views.Videos
{
    public partial class DictadoVideoView : UserControl
    {
        int nivelActual = 0;

        string[] palabrasCorrectas =
{
    "Cocodrilo",
    "Gato",
    "Ornitorrinco",
    "Hipopótamo",
    "Ferrocarril"
};

        string[] videos =
{
    "Assets/Videos/cocodrilo.mp4",
    "Assets/Videos/gato.mp4",
    "Assets/Videos/ornitorrinco.mp4",
    "Assets/Videos/hipopotamo.mp4",
    "Assets/Videos/ferrocarril.mp4"
};

        public DictadoVideoView()
        {
            InitializeComponent();

            CargarNivel();
        }

        private void CargarNivel()
        {
            // LIMPIAR ICONOS
            icono1.Text = "";
            icono2.Text = "";
            icono3.Text = "";
            icono4.Text = "";

            // RESETEAR COLORES
            btnOpcion1.Background = Brushes.White;
            btnOpcion2.Background = Brushes.White;
            btnOpcion3.Background = Brushes.White;
            btnOpcion4.Background = Brushes.White;

            // OCULTAR BOTON
            btnSiguiente.Visibility = Visibility.Collapsed;

            // CARGAR VIDEO
            videoPlayer.Source = new Uri(videos[nivelActual], UriKind.Relative);

            videoPlayer.Play();

            // CAMBIAR OPCIONES
            switch (nivelActual)
            {
                // COCODRILO
                case 0:

                    btnOpcion1.Content = "Cocodrrilo";
                    btnOpcion2.Content = "Cocodilo";
                    btnOpcion3.Content = "Cocodrilo";
                    btnOpcion4.Content = "Cocodrillo";

                    break;

                // GATO
                case 1:

                    btnOpcion1.Content = "Gatto";
                    btnOpcion2.Content = "Jato";
                    btnOpcion3.Content = "Gato";
                    btnOpcion4.Content = "Gavo";

                    break;

                // ORNITORRINCO
                case 2:

                    btnOpcion1.Content = "Ornitorrinco";
                    btnOpcion2.Content = "Ornitorico";
                    btnOpcion3.Content = "Ornitorrincco";
                    btnOpcion4.Content = "Hornitorrinco";

                    break;

                // HIPOPOTAMO
                case 3:

                    btnOpcion1.Content = "Hipopótamo";
                    btnOpcion2.Content = "Hipopotamoo";
                    btnOpcion3.Content = "Hipopótano";
                    btnOpcion4.Content = "Ipopotamo";

                    break;

                // FERROCARRIL
                case 4:

                    btnOpcion1.Content = "Ferocarril";
                    btnOpcion2.Content = "Ferocaril";
                    btnOpcion3.Content = "Ferrocaril";
                    btnOpcion4.Content = "Ferrocarril";

                    break;
            }
        }

        private void Respuesta_Click(object sender, RoutedEventArgs e)
        {
            Button botonSeleccionado = (Button)sender;

            string respuesta = botonSeleccionado.Content.ToString();

            // LIMPIAR ICONOS
            icono1.Text = "";
            icono2.Text = "";
            icono3.Text = "";
            icono4.Text = "";

            // RESET COLORES
            btnOpcion1.Background = Brushes.White;
            btnOpcion2.Background = Brushes.White;
            btnOpcion3.Background = Brushes.White;
            btnOpcion4.Background = Brushes.White;

            if (respuesta == palabrasCorrectas[nivelActual])
            {
                botonSeleccionado.Background = Brushes.LightGreen;

                btnSiguiente.Visibility = Visibility.Visible;

                // PONER PALOMITA
                if (botonSeleccionado == btnOpcion1)
                    icono1.Text = "✔";

                if (botonSeleccionado == btnOpcion2)
                    icono2.Text = "✔";

                if (botonSeleccionado == btnOpcion3)
                    icono3.Text = "✔";

                if (botonSeleccionado == btnOpcion4)
                    icono4.Text = "✔";
            }
            else
            {
                botonSeleccionado.Background = Brushes.IndianRed;

                // PONER X
                if (botonSeleccionado == btnOpcion1)
                    icono1.Text = "✖";

                if (botonSeleccionado == btnOpcion2)
                    icono2.Text = "✖";

                if (botonSeleccionado == btnOpcion3)
                    icono3.Text = "✖";

                if (botonSeleccionado == btnOpcion4)
                    icono4.Text = "✖";
            }
        }

        private void btnSiguiente_Click(object sender, RoutedEventArgs e)
        {
            nivelActual++;

            if (nivelActual >= palabrasCorrectas.Length)
            {
                panelFinal.Visibility = Visibility.Visible;

                DoubleAnimation animacion = new DoubleAnimation();
                animacion.From = 0;
                animacion.To = 1;
                animacion.Duration = TimeSpan.FromSeconds(0.4);

                ScaleTransform scale = checkScale;

                DoubleAnimation scaleAnim = new DoubleAnimation();
                scaleAnim.From = 0;
                scaleAnim.To = 1;
                scaleAnim.Duration = TimeSpan.FromSeconds(0.5);

                scale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnim);
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnim);

                return;
            }

            CargarNivel();
        }
        private void VolverMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventana = (MainWindow)Application.Current.MainWindow;
            ventana.MainContent.Content = new HubView();
        }
    }
}