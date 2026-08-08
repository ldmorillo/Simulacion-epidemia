using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Backend;
using Simulador_Paralelo;

namespace Frontend
{
    public partial class Form1 : Form
    {
        private SimuladorSecuencial simSecuencial;
        private SimuladorParalelo simParalelo;
        private System.Windows.Forms.Timer timerAnimacion;
        private int diaActual = 0;
        private const int DIAS_TOTALES = 60;
        private const int TAMANO_GRILLA = 60;

        private string carpetaFrames;

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            btnIniciar.Enabled = false;
            btnIniciar.Text = "Simulando...";

            carpetaFrames = Path.Combine(Directory.GetCurrentDirectory(), "frames_animacion");
            if (Directory.Exists(carpetaFrames))
                Directory.Delete(carpetaFrames, true);
            Directory.CreateDirectory(carpetaFrames);

            simSecuencial = new SimuladorSecuencial(TAMANO_GRILLA, TAMANO_GRILLA);
            simSecuencial.InicializarPoblacionAleatoria(0.02);

            simParalelo = new SimuladorParalelo(TAMANO_GRILLA, TAMANO_GRILLA);
            simParalelo.InicializarPoblacionAleatoria(0.02);

            diaActual = 0;
            ActualizarVisualizacion();

            timerAnimacion = new System.Windows.Forms.Timer();
            timerAnimacion.Interval = 300;
            timerAnimacion.Tick += TimerAnimacion_Tick;
            timerAnimacion.Start();
        }

        private void TimerAnimacion_Tick(object sender, EventArgs e)
        {
            if (diaActual >= DIAS_TOTALES)
            {
                timerAnimacion.Stop();
                btnIniciar.Enabled = true;
                btnIniciar.Text = "Iniciar Simulación";
                lblEstadoSecuencial.Text = $"Secuencial - Finalizado (Día {DIAS_TOTALES})";
                lblEstadoParalelo.Text = $"Paralelo - Finalizado (Día {DIAS_TOTALES})";
                return;
            }

            diaActual++;
            simSecuencial.ProcesarDia();
            simParalelo.ProcesarDia();
            ActualizarVisualizacion();
        }

        private void ActualizarVisualizacion()
        {
            var bmpSecuencial = DibujarGrilla(simSecuencial.ObtenerGrilla());
            var bmpParalelo = DibujarGrilla(simParalelo.ObtenerGrilla());

            pictureBoxSecuencial.Image?.Dispose();
            pictureBoxSecuencial.Image = (Bitmap)bmpSecuencial.Clone();

            pictureBoxParalelo.Image?.Dispose();
            pictureBoxParalelo.Image = (Bitmap)bmpParalelo.Clone();

            lblEstadoSecuencial.Text = $"Secuencial - Día {diaActual}";
            lblEstadoParalelo.Text = $"Paralelo - Día {diaActual}";

            var combinada = CombinarFrames(bmpSecuencial, bmpParalelo, diaActual);

            string nombreArchivo = Path.Combine(carpetaFrames, $"dia_{diaActual:D3}.png");
            combinada.Save(nombreArchivo, System.Drawing.Imaging.ImageFormat.Png);
        }

        private Bitmap DibujarGrilla(byte[,] grilla)
        {
            int filas = grilla.GetLength(0);
            int columnas = grilla.GetLength(1);
            var bitmap = new Bitmap(columnas, filas);

            for (int r = 0; r < filas; r++)
            {
                for (int c = 0; c < columnas; c++)
                {
                    Color color = (PersonaEstado)grilla[r, c] switch
                    {
                        PersonaEstado.Susceptible => Color.White,
                        PersonaEstado.Infectado => Color.Red,
                        PersonaEstado.Recuperado => Color.Gray,
                        PersonaEstado.Muerto => Color.Black,
                        _ => Color.White
                    };
                    bitmap.SetPixel(c, r, color);
                }
            }
            return bitmap;
        }

        private Bitmap CombinarFrames(Bitmap izquierda, Bitmap derecha, int dia)
        {
            int escala = 4;
            int anchoGrilla = izquierda.Width * escala;
            int altoGrilla = izquierda.Height * escala;
            int margenTexto = 30;

            var combinada = new Bitmap(anchoGrilla * 2 + 20, altoGrilla + margenTexto);

            using (var g = Graphics.FromImage(combinada))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.Clear(Color.White);
                g.DrawString($"Día {dia}  (Izq: Secuencial | Der: Paralelo)", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.Black, 10, 5);

                g.DrawImage(izquierda, new Rectangle(0, margenTexto, anchoGrilla, altoGrilla));
                g.DrawImage(derecha, new Rectangle(anchoGrilla + 20, margenTexto, anchoGrilla, altoGrilla));
            }

            return combinada;
        }
    }
}
