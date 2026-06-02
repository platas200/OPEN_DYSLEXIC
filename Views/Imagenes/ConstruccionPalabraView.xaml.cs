using MenuPrincipal.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace MenuPrincipal.Views.Imagenes
{
    public partial class ConstruccionPalabraView : UserControl
    {
        public class NivelImagen
        {
            public string Palabra { get; set; } = "";
            public string Imagen { get; set; } = "";
        }

        private List<NivelImagen> niveles = new List<NivelImagen>()
{
    new NivelImagen()
    {
        Palabra = "AUTOMÓVIL",
        Imagen = "/Assets/Imagenes/AUTOMOVIL.png"
    },

    new NivelImagen()
    {
        Palabra = "HELICÓPTERO",
        Imagen = "/Assets/Imagenes/HELICOPTERO.png"
    },

    new NivelImagen()
    {
        Palabra = "LLAVES",
        Imagen = "/Assets/Imagenes/LLAVES.png"
    },

    new NivelImagen()
    {
        Palabra = "TELEVISIÓN",
        Imagen = "/Assets/Imagenes/TELEVISION.png"
    },

    new NivelImagen()
    {
        Palabra = "TORTILLAS",
        Imagen = "/Assets/Imagenes/TORTILLAS.png"
    }
};

        private int nivelActual = 0;

        private List<Border> casillasRespuesta =
            new List<Border>();

        public ConstruccionPalabraView()
        {
            InitializeComponent();

            CargarNivel();
        }

        private void CargarNivel()
        {
            panelRespuesta.Children.Clear();
            panelLetras.Children.Clear();

            casillasRespuesta.Clear();

            btnSiguiente.Visibility =
                Visibility.Collapsed;

            NivelImagen nivel =
                niveles[nivelActual];

            txtNivel.Text =
                $"Nivel {nivelActual + 1}";

            imgNivel.Source =
                new BitmapImage(
                    new Uri(nivel.Imagen,
                    UriKind.Relative));

            string palabra =
                nivel.Palabra;

            // CASILLAS
            foreach (char letra in palabra)
            {
                Border casilla = new Border()
                {
                    Width = 65,
                    Height = 65,
                    Margin = new Thickness(6),
                    CornerRadius = new CornerRadius(18),
                    Background = Brushes.White
                };

                casilla.Effect =
                    new System.Windows.Media.Effects.DropShadowEffect()
                    {
                        BlurRadius = 10,
                        ShadowDepth = 3,
                        Opacity = 0.18
                    };

                TextBlock txt = new TextBlock()
                {
                    FontSize = 28,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Black,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextAlignment = TextAlignment.Center
                };

                casilla.Child = txt;

                panelRespuesta.Children.Add(casilla);

                casillasRespuesta.Add(casilla);
            }

            // LETRAS
            List<char> letras =
                palabra.ToList();

            string distractores =
                "QWERTYUIOPASDFGHJKLZXCVBNM";

            Random rnd = new Random();

            while (letras.Count < palabra.Length + 5)
            {
                letras.Add(
                    distractores[rnd.Next(distractores.Length)]);
            }

            letras =
                letras.OrderBy(x => rnd.Next()).ToList();

            foreach (char letra in letras)
            {
                Border btnLetra =
                    CrearBotonLetra(letra.ToString());

                panelLetras.Children.Add(btnLetra);
            }
        }

        private Border CrearBotonLetra(string letra)
        {
            Border border = new Border()
            {
                Width = 65,
                Height = 65,
                Margin = new Thickness(8),
                CornerRadius = new CornerRadius(18),
                Cursor = Cursors.Hand
            };

            LinearGradientBrush gradiente =
                new LinearGradientBrush();

            gradiente.StartPoint =
                new Point(0, 0);

            gradiente.EndPoint =
                new Point(0, 1);

            gradiente.GradientStops.Add(
                new GradientStop(
                    (Color)ColorConverter.ConvertFromString("#FFCB57"),
                    0));

            gradiente.GradientStops.Add(
                new GradientStop(
                    (Color)ColorConverter.ConvertFromString("#FF9A1F"),
                    1));

            border.Background = gradiente;

            border.Effect =
                new System.Windows.Media.Effects.DropShadowEffect()
                {
                    BlurRadius = 10,
                    ShadowDepth = 3,
                    Opacity = 0.20
                };

            TextBlock txt = new TextBlock()
            {
                Text = letra,
                FontSize = 28,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };

            border.Child = txt;

            border.MouseLeftButtonDown += Letra_Click;

            return border;
        }

        private void Letra_Click(object sender, MouseButtonEventArgs e)
        {
            Border letraSeleccionada =
                sender as Border;

            if (letraSeleccionada == null)
                return;

            TextBlock txtLetra =
                letraSeleccionada.Child as TextBlock;

            if (txtLetra == null)
                return;

            // BUSCAR CASILLA VACÍA
            foreach (Border casilla in casillasRespuesta)
            {
                TextBlock txtCasilla =
                    casilla.Child as TextBlock;

                if (txtCasilla != null &&
                    txtCasilla.Text == "")
                {
                    txtCasilla.Text =
                        txtLetra.Text;

                    // GUARDAR REFERENCIA
                    txtCasilla.Tag =
                        letraSeleccionada;

                    letraSeleccionada.Visibility =
                        Visibility.Hidden;

                    // EVENTO PARA BORRAR
                    casilla.MouseLeftButtonDown -= Casilla_Click;
                    casilla.MouseLeftButtonDown += Casilla_Click;

                    break;
                }
            }
        }

        private void Casilla_Click(object sender, MouseButtonEventArgs e)
        {
            Border casilla =
                sender as Border;

            if (casilla == null)
                return;

            TextBlock txt =
                casilla.Child as TextBlock;

            if (txt == null)
                return;

            if (txt.Text == "")
                return;

            // RECUPERAR BOTÓN ORIGINAL
            Border letraOriginal =
                txt.Tag as Border;

            if (letraOriginal != null)
            {
                letraOriginal.Visibility =
                    Visibility.Visible;
            }

            // LIMPIAR CASILLA
            txt.Text = "";
            txt.Tag = null;
        }

        private void btnVerificar_Click(object sender, RoutedEventArgs e)
        {
            string respuesta = "";

            foreach (Border casilla in casillasRespuesta)
            {
                TextBlock txt =
                    casilla.Child as TextBlock;

                if (txt != null)
                {
                    respuesta += txt.Text;
                }
            }

            string palabraCorrecta =
                niveles[nivelActual].Palabra;

            if (respuesta == palabraCorrecta)
            {
                btnSiguiente.Visibility =
                    Visibility.Visible;
            }
            else
            {
                MessageBox.Show(
                    "Respuesta incorrecta");
            }
        }

        private void btnSiguiente_Click(object sender, RoutedEventArgs e)
        {
            nivelActual++;

            if (nivelActual >= niveles.Count)
            {
                MostrarPantallaFinal();
                return;
            }

            CargarNivel();
        }

        private void MostrarPantallaFinal()
        {
            panelFinal.Visibility =
                Visibility.Visible;

            DoubleAnimation fade =
                new DoubleAnimation(
                    0,
                    1,
                    TimeSpan.FromSeconds(0.4));

            panelFinal.BeginAnimation(
                OpacityProperty,
                fade);

            DoubleAnimation scaleAnim =
                new DoubleAnimation(
                    0.7,
                    1,
                    TimeSpan.FromSeconds(0.4));

            scaleFinal.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                scaleAnim);

            scaleFinal.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                scaleAnim);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new HubView();
        }
    }
}
