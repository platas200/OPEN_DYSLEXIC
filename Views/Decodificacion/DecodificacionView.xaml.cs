using MenuPrincipal.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MenuPrincipal.Views.Decodificacion
{
    public partial class DecodificacionView : UserControl
    {
        // =========================
        // SUBSECCIÓN 1
        // DESCIFRA LA PALABRA
        // =========================

        private List<(string palabra, string incompleta, List<string> opciones)> niveles1 =
            new List<(string, string, List<string>)>
        {
            ("ELEFANTE", "E _ E _ A N T E", new List<string>{ "K", "L", "LL", "N", "F","P","M" }),
            ("MARIPOSA", "M A _ I _ O _ A", new List<string>{ "R", "Q", "B", "P", "O", "S","X" }),
            ("BIBLIOTECA", "B I _ L I O _ E C A", new List<string>{ "P", "W", "B", "J", "T","P","R" }),
            ("HELICÓPTERO", "H E _ I _ Ó P T E _ O", new List<string>{ "Y", "C", "L","K", "RR", "R","M" }),
            ("FERROCARRIL", "F E _ R O _ A R R I L", new List<string>{ "K","RR","C","LL", "R", "G", "I" })
        };

        // =========================
        // SUBSECCIÓN 2
        // PALABRA CORRUPTA
        // =========================

        private List<(string incorrecta, string correcta, List<string> opciones)> niveles2 =
            new List<(string, string, List<string>)>
        {
            ("ELEFONTE", "ELEFANTE", new List<string>{ "S","R","X","P", "A", "E", "U" }),
            ("MARIXOSA", "MARIPOSA", new List<string>{ "Q","M","P","T", "D","X", "C"}),
            ("BIBLIOTOCA", "BIBLIOTECA", new List<string>{ "W","E","P","M", "Z", "T", "F" }),
            ("HELICÓMTERO", "HELICÓPTERO", new List<string>{ "G","R","P","N", "H", "L", "K" }),
            ("FERROXARRIL", "FERROCARRIL", new List<string>{ "C","T","M","P", "K", "R", "Z" })
        };

        private int nivelActual = 0;
        private List<Button> espacios = new List<Button>();
        private bool subseccion2 = false;

        private string respuestaUsuario = "";

        public DecodificacionView()
        {
            InitializeComponent();

            CargarNivel1();
        }

        // =========================
        // CARGAR SUBSECCIÓN 1
        // =========================

        private void CargarNivel1()
        {
            txtResultado.Visibility = Visibility.Collapsed;
            btnSiguiente.Visibility = Visibility.Collapsed;

            panelPalabra.Children.Clear();
            panelOpciones.Children.Clear();

            txtNivel.Text =
                $"Descifra la palabra - Nivel {nivelActual + 1}";

            var nivel = niveles1[nivelActual];

            respuestaUsuario = "";

            string[] partes =
                nivel.incompleta.Split(' ');

            foreach (string letra in partes)
            {
                Border caja = CrearCajaLetra(letra);

                panelPalabra.Children.Add(caja);

                respuestaUsuario += letra;
            }

            foreach (string opcion in nivel.opciones)
            {
                Button btn = CrearBotonOpcion(opcion);

                panelOpciones.Children.Add(btn);
            }
        }

        // =========================
        // CARGAR SUBSECCIÓN 2
        // =========================

        private void CargarNivel2()
        {
            txtResultado.Visibility = Visibility.Collapsed;
            btnSiguiente.Visibility = Visibility.Collapsed;

            panelPalabra.Children.Clear();
            panelOpciones.Children.Clear();

            txtNivel.Text =
                $"Palabra corrupta - Nivel {nivelActual + 1}";

            var nivel = niveles2[nivelActual];

            respuestaUsuario = nivel.incorrecta;

            foreach (char letra in nivel.incorrecta)
            {
                Border caja = CrearCajaLetra(letra.ToString());

                panelPalabra.Children.Add(caja);
            }

            foreach (string opcion in nivel.opciones)
            {
                Button btn = CrearBotonOpcion(opcion);

                panelOpciones.Children.Add(btn);
            }
        }

        // =========================
        // CREAR CAJAS
        // =========================

        private Border CrearCajaLetra(string letra)
        {
            TextBlock txt = new TextBlock
            {
                Text = letra,
                FontSize = 34,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Border border = new Border
            {
                Width = 60,
                Height = 70,
                Margin = new Thickness(8),
                CornerRadius = new CornerRadius(18),
                Background =
                    new LinearGradientBrush(
                        Color.FromRgb(124, 77, 255),
                        Color.FromRgb(81, 45, 168),
                        90),
                Child = txt,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            border.MouseLeftButtonDown += Caja_Click;

            return border;
        }

        // =========================
        // BOTONES OPCIONES
        // =========================

        private Button CrearBotonOpcion(string letra)
        {
            Button btn = new Button
            {
                Content = letra,
                Width = 90,
                Height = 90,
                Margin = new Thickness(10),
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand,
                Background =
                    new LinearGradientBrush(
                        Color.FromRgb(0, 184, 255),
                        Color.FromRgb(0, 120, 255),
                        90)
            };

            btn.Click += Opcion_Click;

            return btn;
        }

        // =========================
        // CLICK OPCIONES
        // =========================

        private void Opcion_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            string letra =
                btn.Content.ToString();

            if (!subseccion2)
            {
                for (int i = 0; i < panelPalabra.Children.Count; i++)
                {
                    Border caja =
                        panelPalabra.Children[i] as Border;

                    TextBlock txt =
                        caja.Child as TextBlock;

                    if (txt.Text == "_")
                    {
                        txt.Text = letra;
                        break;
                    }
                }
            }
            else
            {
                for (int i = 0; i < panelPalabra.Children.Count; i++)
                {
                    Border caja =
                        panelPalabra.Children[i] as Border;

                    TextBlock txt =
                        caja.Child as TextBlock;

                    string palabraIncorrecta =
                        niveles2[nivelActual].incorrecta;

                    string palabraCorrecta =
                        niveles2[nivelActual].correcta;

                    if (txt.Text != palabraCorrecta[i].ToString())
                    {
                        txt.Text = letra;
                        break;
                    }
                }
            }
        }

        private void Caja_Click(object sender,
    System.Windows.Input.MouseButtonEventArgs e)
        {
            Border caja = sender as Border;

            TextBlock txt =
                caja.Child as TextBlock;

            // =========================
            // SUBSECCIÓN 1
            // =========================

            if (!subseccion2)
            {
                string original =
                    niveles1[nivelActual]
                    .incompleta
                    .Replace(" ", "");

                int index =
                    panelPalabra.Children
                    .IndexOf(caja);

                // SOLO BORRAR letras agregadas
                if (original[index] == '_')
                {
                    txt.Text = "_";
                }
            }

            // =========================
            // SUBSECCIÓN 2
            // =========================

            else
            {
                string incorrecta =
                    niveles2[nivelActual]
                    .incorrecta;

                int index =
                    panelPalabra.Children
                    .IndexOf(caja);

                txt.Text =
                    incorrecta[index].ToString();
            }

            txtResultado.Visibility =
                Visibility.Collapsed;

            btnSiguiente.Visibility =
                Visibility.Collapsed;
        }

        // =========================
        // VERIFICAR
        // =========================

        private void BtnVerificar_Click(object sender, RoutedEventArgs e)
        {
            string palabra = "";

            foreach (Border caja in panelPalabra.Children)
            {
                TextBlock txt =
                    caja.Child as TextBlock;

                palabra += txt.Text;
            }

            bool correcto = false;

            if (!subseccion2)
            {
                correcto =
                    palabra ==
                    niveles1[nivelActual].palabra;
            }
            else
            {
                correcto =
                    palabra ==
                    niveles2[nivelActual].correcta;
            }

            txtResultado.Visibility = Visibility.Visible;

            if (correcto)
            {
                txtResultado.Text = "✔ CORRECTO";
                txtResultado.Foreground =
                    Brushes.LimeGreen;

                btnSiguiente.Visibility =
                    Visibility.Visible;
            }
            else
            {
                txtResultado.Text = "✖ INCORRECTO";
                txtResultado.Foreground =
                    Brushes.Red;
            }
        }

        // =========================
        // SIGUIENTE
        // =========================

        private void BtnSiguiente_Click(object sender, RoutedEventArgs e)
        {
            nivelActual++;

            // TERMINÓ SUBSECCIÓN 1

            if (!subseccion2 &&
                nivelActual >= niveles1.Count)
            {
                subseccion2 = true;
                nivelActual = 0;

                CargarNivel2();

                return;
            }

            // TERMINÓ TODO

            if (subseccion2 &&
                nivelActual >= niveles2.Count)
            {
                MostrarFinal();

                return;
            }

            // CONTINUAR

            if (!subseccion2)
            {
                CargarNivel1();
            }
            else
            {
                CargarNivel2();
            }
        }

        // =========================
        // FINAL
        // =========================

        private void MostrarFinal()
        {
            Grid overlay = new Grid
            {
                Background =
                    new SolidColorBrush(
                        Color.FromArgb(200, 0, 0, 0))
            };

            Border panel = new Border
            {
                Width = 550,
                Height = 350,
                Background = Brushes.White,
                CornerRadius = new CornerRadius(30),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            StackPanel stack = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            TextBlock check = new TextBlock
            {
                Text = "✔",
                FontSize = 120,
                Foreground = Brushes.LimeGreen,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            TextBlock texto = new TextBlock
            {
                Text = "¡DECODIFICACIÓN COMPLETADA!",
                FontSize = 30,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                Margin = new Thickness(20),
                TextAlignment = TextAlignment.Center
            };

            Button volver = new Button
            {
                Content = "VOLVER AL MENÚ",
                Width = 280,
                Height = 65,
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Background =
                    new LinearGradientBrush(
                        Color.FromRgb(124, 77, 255),
                        Color.FromRgb(81, 45, 168),
                        90)
            };

            volver.Click += Volver_Click;

            stack.Children.Add(check);
            stack.Children.Add(texto);
            stack.Children.Add(volver);

            panel.Child = stack;

            overlay.Children.Add(panel);

            this.Content = overlay;

            DoubleAnimation fade =
                new DoubleAnimation(0, 1,
                TimeSpan.FromSeconds(0.5));

            overlay.BeginAnimation(
                OpacityProperty,
                fade);
        }

        // =========================
        // VOLVER
        // =========================

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new HubView();
        }
    }
}