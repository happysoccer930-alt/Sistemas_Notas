using System;
using System.Windows.Forms;

namespace Capa_Presentacion
{
    public partial class Pantalla_Carga : Form
    {
        public Pantalla_Carga()
        {
            InitializeComponent();

            barra.Style = ProgressBarStyle.Continuous;
            barra.Minimum = 0;
            barra.Maximum = 100;
            barra.Value = 0;
            barra.ForeColor = System.Drawing.Color.FromArgb(29, 78, 216);
            barra.BackColor = System.Drawing.Color.FromArgb(27, 41, 66);

            var timer = new Timer { Interval = 30 };   // 30 ms
            int pasos = 0;
            timer.Tick += (s, e) =>
            {
                pasos++;
                if (pasos <= 100)
                    barra.Value = pasos;   // llega exacto a 100

                if (pasos >= 100)         // cierra al 100%
                {
                    timer.Stop();
                    Close();             // solo cierra el splash
                }
            };
            timer.Start();
        }

        private void lblSub_Click(object sender, EventArgs e) { }
        private void lblTitulo_Click(object sender, EventArgs e) { }
        private void Pantalla_Carga_Load(object sender, EventArgs e) { }
    }
}
