using MenuPrincipal.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace MenuPrincipal.Views.Cuento
{
    public partial class CuentoView : UserControl
    {
        private int preguntaActual = 0;

        private List<string> ordenCorrecto = new List<string>()
{
    "🍎 Había una manzana",
    "🐶 El perro vio la fruta",
    "🐐 La cabra empujó el árbol",
    "🐷 El cerdo tuvo una idea",
    "🤝 Todos trabajaron juntos"
};

        private Dictionary<string, string> relaciones =
    new Dictionary<string, string>()
{
    { "🐶 Perro", "Vio la manzana" },
    { "🐐 Cabra", "Empujó el árbol" },
    { "🐷 Cerdo", "Tuvo la idea" }
};

        private List<(string pregunta, List<string> respuestas)> preguntas =
    new List<(string, List<string>)>
{
    (
        "¿Qué fruta querían comer los animales?",
        new List<string>
        {
            "manzana"
        }
    ),

    (
        "¿Qué animal descubrió primero la fruta en el árbol?",
        new List<string>
        {
            "perro"
        }
    ),

    (
        "¿Con qué parte de su cuerpo empujó la cabra el árbol?",
        new List<string>
        {
            "cuernos",
            "los cuernos"
        }
    ),

    (
        "¿A qué animal se le ocurrió la idea para alcanzar la fruta?",
        new List<string>
        {
            "cerdo"
        }
    ),

    (
        "¿Qué valor o método utilizaron los animales para tener éxito?",
        new List<string>
        {
            "trabajo",
            "trabajo en equipo",
            "equipo"
        }
    )
};

        public CuentoView()
        {
            InitializeComponent();

            videoCuento.Source =
                new Uri("Assets/Videos/CUENTO.mp4", UriKind.Relative);
        }

        private void BtnReproducir_Click(object sender, RoutedEventArgs e)
        {
            videoCuento.Play();
        }

        private void BtnContinuar_Click(object sender, RoutedEventArgs e)
        {
            videoCuento.Stop();

            panelVideo.Visibility = Visibility.Collapsed;
            panelPreguntas.Visibility = Visibility.Visible;

            CargarPregunta();
        }

        private void CargarPregunta()
        {
            txtPregunta.Text =
                preguntas[preguntaActual].pregunta;

            txtRespuesta.Text = "";

            txtRespuesta.Focus();
        }

        private void BtnVerificar_Click(object sender, RoutedEventArgs e)
        {
            string respuestaUsuario =
                txtRespuesta.Text
                .Trim()
                .ToLower()
                .Replace("á", "a")
                .Replace("é", "e")
                .Replace("í", "i")
                .Replace("ó", "o")
                .Replace("ú", "u");

            List<string> respuestasCorrectas =
                preguntas[preguntaActual].respuestas;

            bool correcta = false;

            foreach (string respuesta in respuestasCorrectas)
            {
                string limpia =
                    respuesta.ToLower()
                    .Replace("á", "a")
                    .Replace("é", "e")
                    .Replace("í", "i")
                    .Replace("ó", "o")
                    .Replace("ú", "u");

                if (respuestaUsuario == limpia)
                {
                    correcta = true;
                    break;
                }
            }

            if (correcta)
            {
                txtEstadoPregunta.Text = "✔ CORRECTO";
                txtEstadoPregunta.Foreground = Brushes.LimeGreen;
                txtEstadoPregunta.Visibility = Visibility.Visible;

                txtRespuesta.Background =
                    new SolidColorBrush(Color.FromRgb(220, 255, 220));

                preguntaActual++;

                DispatcherTimer timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);

                timer.Tick += (s, ev) =>
                {
                    timer.Stop();

                    txtEstadoPregunta.Visibility =
                        Visibility.Collapsed;

                    txtRespuesta.Background =
                        Brushes.White;

                    if (preguntaActual >= preguntas.Count)
                    {
                        panelPreguntas.Visibility =
                            Visibility.Collapsed;

                        panelActividad2.Visibility =
                            Visibility.Visible;

                        CargarActividad2();
                    }
                    else
                    {
                        CargarPregunta();
                    }
                };

                timer.Start();
            }
            else
            {
                txtEstadoPregunta.Text = "✖ INCORRECTO";
                txtEstadoPregunta.Foreground = Brushes.Red;
                txtEstadoPregunta.Visibility = Visibility.Visible;

                txtRespuesta.Background =
                    new SolidColorBrush(Color.FromRgb(255, 220, 220));
            }
        }

        private void BtnVolverMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new HubView();
        }
        private void CargarActividad2()
        {
            panelOpciones.Children.Clear();
            panelOrden.Children.Clear();

            Random random = new Random();

            List<string> mezcladas =
                ordenCorrecto.OrderBy(x => random.Next()).ToList();

            foreach (string texto in mezcladas)
            {
                Border tarjeta = CrearTarjeta(texto);

                panelOpciones.Children.Add(tarjeta);
            }

            for (int i = 0; i < ordenCorrecto.Count; i++)
            {
                Border zona = CrearZona();

                panelOrden.Children.Add(zona);
            }
        }

        private Border CrearTarjeta(string texto)
        {
            TextBlock txt = new TextBlock
            {
                Text = texto,
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };

            Border border = new Border
            {
                Width = 380,
                Height = 70,
                Margin = new Thickness(0, 0, 0, 15),
                CornerRadius = new CornerRadius(18),
                Background =
                    new LinearGradientBrush(
                        Color.FromRgb(0, 184, 255),
                        Color.FromRgb(0, 120, 255),
                        90),
                Child = txt,
                Cursor = Cursors.Hand
            };

            border.MouseMove += Tarjeta_MouseMove;
            border.MouseLeftButtonDown += Tarjeta_DoubleClick;

            return border;
        }

        private Border CrearZona()
        {
            Border zona = new Border
            {
                Width = 380,
                Height = 70,
                Margin = new Thickness(0, 0, 0, 15),
                CornerRadius = new CornerRadius(18),
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(2),
                Background = Brushes.WhiteSmoke,
                AllowDrop = true
            };

            zona.Drop += Zona_Drop;

            return zona;
        }

        private void Tarjeta_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Border tarjeta = sender as Border;

                DragDrop.DoDragDrop(
                    tarjeta,
                    tarjeta,
                    DragDropEffects.Move);
            }
        }

        private void Tarjeta_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                Border tarjeta = sender as Border;

                DependencyObject padre =
                    VisualTreeHelper.GetParent(tarjeta);

                if (padre is Border zona)
                {
                    zona.Child = null;

                    panelOpciones.Children.Add(tarjeta);
                }
            }
        }

        private void Zona_Drop(object sender, DragEventArgs e)
        {
            Border zona = sender as Border;

            Border tarjeta =
                e.Data.GetData(typeof(Border)) as Border;

            if (zona.Child == null && tarjeta != null)
            {
                Panel padre =
                    tarjeta.Parent as Panel;

                padre.Children.Remove(tarjeta);

                zona.Child = tarjeta;
            }
        }

        private void BtnVerificarOrden_Click(object sender, RoutedEventArgs e)
        {
            List<string> respuestaUsuario = new List<string>();

            bool correcto = true;

            for (int i = 0; i < panelOrden.Children.Count; i++)
            {
                Border zona =
                    (Border)panelOrden.Children[i];

                if (zona.Child is Border tarjeta)
                {
                    TextBlock txt =
                        (TextBlock)tarjeta.Child;

                    respuestaUsuario.Add(txt.Text);

                    if (txt.Text != ordenCorrecto[i])
                    {
                        correcto = false;

                        tarjeta.Background =
                            new SolidColorBrush(
                                Color.FromRgb(220, 50, 50));
                    }
                    else
                    {
                        tarjeta.Background =
                            new SolidColorBrush(
                                Color.FromRgb(50, 180, 80));
                    }
                }
                else
                {
                    correcto = false;
                }
            }

            if (correcto)
            {
                DispatcherTimer timer =
                    new DispatcherTimer();

                timer.Interval =
                    TimeSpan.FromSeconds(1);

                timer.Tick += (s, ev) =>
                {
                    timer.Stop();

                    MostrarFinalActividad2();
                };

                timer.Start();
            }
        }

        private void MostrarFinalActividad2()
        {
            panelActividad2.Visibility = Visibility.Collapsed;

            panelActividad3.Visibility = Visibility.Visible;

            CargarActividad3();
        }

        private void CargarActividad3()
        {
            panelPersonajes.Children.Clear();
            panelAcciones.Children.Clear();

            foreach (var item in relaciones)
            {
                Border personaje = CrearCajaPersonaje(item.Key);

                panelPersonajes.Children.Add(personaje);
            }

            Random random = new Random();

            List<string> acciones =
                relaciones.Values
                .OrderBy(x => random.Next())
                .ToList();

            foreach (string accion in acciones)
            {
                Border accionBox = CrearCajaAccion(accion);

                panelAcciones.Children.Add(accionBox);
            }
        }

        private Border CrearCajaPersonaje(string texto)
        {
            TextBlock txt = new TextBlock
            {
                Text = texto,
                FontSize = 28,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            Border contenedorInterno = new Border
            {
                Child = txt,
                Background = Brushes.Transparent
            };

            Border border = new Border
            {
                Width = 420,
                Height = 90,
                Margin = new Thickness(0, 0, 0, 20),
                CornerRadius = new CornerRadius(22),
                Background =
                    new LinearGradientBrush(
                        Color.FromRgb(124, 77, 255),
                        Color.FromRgb(81, 45, 168),
                        90),
                Child = contenedorInterno,
                AllowDrop = true,
                Tag = txt
            };

            border.Drop += Personaje_Drop;

            return border;
        }

        private Border CrearCajaAccion(string texto)
        {
            TextBlock txt = new TextBlock
            {
                Text = texto,
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            Border border = new Border
            {
                Width = 420,
                Height = 90,
                Margin = new Thickness(0, 0, 0, 20),
                CornerRadius = new CornerRadius(22),
                Background =
                    new LinearGradientBrush(
                        Color.FromRgb(0, 184, 255),
                        Color.FromRgb(0, 120, 255),
                        90),
                Child = txt,
                Cursor = Cursors.Hand
            };

            border.MouseMove += Accion_MouseMove;

            return border;
        }

        private void Accion_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Border accion = sender as Border;

                DragDrop.DoDragDrop(
                    accion,
                    accion,
                    DragDropEffects.Move);
            }
        }

        private void Personaje_Drop(object sender, DragEventArgs e)
        {
            Border personaje = sender as Border;

            Border accion =
                e.Data.GetData(typeof(Border)) as Border;

            if (accion == null)
                return;

            Panel padre =
                accion.Parent as Panel;

            if (padre != null)
            {
                padre.Children.Remove(accion);
            }

            personaje.Child = accion;
        }

        private void BtnVerificarActividad3_Click(object sender, RoutedEventArgs e)
        {
            bool correcto = true;

            foreach (Border personaje in panelPersonajes.Children)
            {
                if (personaje.Child is Border accion)
                {
                    TextBlock txtPersonajeOriginal =
                        personaje.Tag as TextBlock;

                    TextBlock txtAccion =
                        accion.Child as TextBlock;

                    string personajeTexto =
                        txtPersonajeOriginal.Text;

                    string accionTexto =
                        txtAccion.Text;

                    if (relaciones[personajeTexto] != accionTexto)
                    {
                        correcto = false;

                        accion.Background =
                            new SolidColorBrush(
                                Color.FromRgb(220, 50, 50));
                    }
                    else
                    {
                        accion.Background =
                            new SolidColorBrush(
                                Color.FromRgb(50, 180, 80));
                    }
                }
                else
                {
                    correcto = false;
                }
            }

            if (correcto)
            {
                DispatcherTimer timer =
                    new DispatcherTimer();

                timer.Interval =
                    TimeSpan.FromSeconds(1);

                timer.Tick += (s, ev) =>
                {
                    timer.Stop();

                    MostrarFinalCompleto();
                };

                timer.Start();
            }
        }

        private void MostrarFinalCompleto()
        {
            panelActividad3.Visibility = Visibility.Collapsed;

            panelFinal.Visibility = Visibility.Visible;

            DoubleAnimation fade =
                new DoubleAnimation(0, 1,
                TimeSpan.FromSeconds(0.5));

            panelFinal.BeginAnimation(
                OpacityProperty,
                fade);

            DoubleAnimation scale =
                new DoubleAnimation(0.7, 1,
                TimeSpan.FromSeconds(0.4));

            scaleFinal.BeginAnimation(
                ScaleTransform.ScaleXProperty,
                scale);

            scaleFinal.BeginAnimation(
                ScaleTransform.ScaleYProperty,
                scale);
        }
    }


}