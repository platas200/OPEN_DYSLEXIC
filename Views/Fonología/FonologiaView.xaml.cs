using MenuPrincipal.Views;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MenuPrincipal.Views.Fonologia
{
    public partial class FonologiaView : UserControl
    {
        // =========================
        // INTRUSO
        // =========================

        private int intrusoActual = 0;

        private List<(string audio,
                      string op1,
                      string op2,
                      string op3,
                      string correcta)> intrusos =

            new List<(string, string, string, string, string)>
        {
            ("Assets/Audios/Fonologia/INTRUSO1.mp3",
             "Mesa",
             "Melón",
             "Zapato",
             "Zapato"),

            ("Assets/Audios/Fonologia/INTRUSO2.mp3",
             "Pala",
             "Pato",
             "Casa",
             "Casa"),

            ("Assets/Audios/Fonologia/INTRUSO3.mp3",
             "Tomate",
             "Manzana",
             "Toro",
             "Manzana"),

            ("Assets/Audios/Fonologia/INTRUSO4.mp3",
             "Camisa",
             "Pelota",
             "Cama",
             "Pelota"),

            ("Assets/Audios/Fonologia/INTRUSO5.mp3",
             "Silla",
             "Lupa",
             "Luna",
             "Silla")
        };

        // =========================
        // GOLPES
        // =========================

        private int golpesActual = 0;

        private List<(string audio, int respuesta)> golpes =
            new List<(string, int)>
        {
            ("Assets/Audios/Fonologia/GOLPES1.mp3", 2),
            ("Assets/Audios/Fonologia/GOLPES2.mp3", 3),
            ("Assets/Audios/Fonologia/GOLPES3.mp3", 4),
            ("Assets/Audios/Fonologia/GOLPES4.mp3", 5),
            ("Assets/Audios/Fonologia/GOLPES5.mp3", 1)
        };

        public FonologiaView()
        {
            InitializeComponent();

            CargarIntruso();
        }

        // =========================
        // INTRUSO
        // =========================

        private void CargarIntruso()
        {
            txtNivelIntruso.Text =
                $"Ejercicio {intrusoActual + 1} de 5";

            btnIntruso1.Content =
                intrusos[intrusoActual].op1;

            btnIntruso2.Content =
                intrusos[intrusoActual].op2;

            btnIntruso3.Content =
                intrusos[intrusoActual].op3;

            txtResultadoIntruso.Visibility =
                Visibility.Collapsed;

            btnSiguienteIntruso.Visibility =
                Visibility.Collapsed;

            audioPlayer.Source =
                new Uri(
                    intrusos[intrusoActual].audio,
                    UriKind.Relative);
        }

        private void BtnAudioIntruso_Click(object sender, RoutedEventArgs e)
        {
            audioPlayer.Stop();
            audioPlayer.Play();
        }

        private void BtnIntruso_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            string seleccion =
                btn.Content.ToString();

            string correcta =
                intrusos[intrusoActual].correcta;

            txtResultadoIntruso.Visibility =
                Visibility.Visible;

            if (seleccion == correcta)
            {
                txtResultadoIntruso.Text = "✔";
                txtResultadoIntruso.Foreground =
                    Brushes.LimeGreen;

                btnSiguienteIntruso.Visibility =
                    Visibility.Visible;
            }
            else
            {
                txtResultadoIntruso.Text = "✖";
                txtResultadoIntruso.Foreground =
                    Brushes.Red;
            }
        }

        private void BtnSiguienteIntruso_Click(object sender, RoutedEventArgs e)
        {
            intrusoActual++;

            if (intrusoActual >= intrusos.Count)
            {
                panelIntruso.Visibility =
                    Visibility.Collapsed;

                panelGolpes.Visibility =
                    Visibility.Visible;

                CargarGolpes();

                return;
            }

            CargarIntruso();
        }

        // =========================
        // GOLPES
        // =========================

        private void CargarGolpes()
        {
            txtNivelGolpes.Text =
                $"Ejercicio {golpesActual + 1} de 5";

            txtResultadoGolpes.Visibility =
                Visibility.Collapsed;

            btnSiguienteGolpes.Visibility =
                Visibility.Collapsed;

            audioPlayer.Source =
                new Uri(
                    golpes[golpesActual].audio,
                    UriKind.Relative);
        }

        private void BtnAudioGolpes_Click(object sender, RoutedEventArgs e)
        {
            audioPlayer.Stop();
            audioPlayer.Play();
        }

        private void BtnNumero_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            int seleccion =
                int.Parse(btn.Tag.ToString());

            int correcta =
                golpes[golpesActual].respuesta;

            txtResultadoGolpes.Visibility =
                Visibility.Visible;

            if (seleccion == correcta)
            {
                txtResultadoGolpes.Text = "✔";
                txtResultadoGolpes.Foreground =
                    Brushes.LimeGreen;

                btnSiguienteGolpes.Visibility =
                    Visibility.Visible;
            }
            else
            {
                txtResultadoGolpes.Text = "✖";
                txtResultadoGolpes.Foreground =
                    Brushes.Red;
            }
        }

        private void BtnSiguienteGolpes_Click(object sender, RoutedEventArgs e)
        {
            golpesActual++;

            if (golpesActual >= golpes.Count)
            {
                MostrarFinal();
                return;
            }

            CargarGolpes();
        }

        // =========================
        // FINAL
        // =========================

        private void MostrarFinal()
        {
            panelGolpes.Visibility =
                Visibility.Collapsed;

            panelFinal.Visibility =
                Visibility.Visible;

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

        private void BtnVolverMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow ventana =
                (MainWindow)Application.Current.MainWindow;

            ventana.MainContent.Content =
                new HubView();
        }
    }
}