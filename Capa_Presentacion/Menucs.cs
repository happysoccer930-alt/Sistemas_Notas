using System;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace Capa_Presentacion
{
    public partial class Menucs : Form
    {
        // Paleta de la barra
        private static readonly Color FondoBarra = Color.FromArgb(17, 28, 47);
        private static readonly Color TextoBarra = Color.FromArgb(219, 231, 255);
        private static readonly Color IconoBarra = Color.FromArgb(143, 180, 232);
        private static readonly Color Acento = Color.FromArgb(56, 189, 248);

        public Menucs()
        {
            InitializeComponent();

            BackColor = Color.FromArgb(11, 18, 32);
            ForeColor = TextoBarra;

            // 1) Estilo común para los 4 botones
            EstiloBoton(iconButton1, IconChar.FolderOpen);   // Archivo
            EstiloBoton(iconButton2, IconChar.Gear);         // Opciones
            EstiloBoton(iconButton3, IconChar.Wrench);       // Mantenimiento
            EstiloBoton(iconButton4, IconChar.ChartBar);     // Reporte

            // 2) Propiedades EXTRA por botón (sobrescriben el estilo común)
            iconButton1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            iconButton1.ForeColor = Acento;

            iconButton3.Padding = new Padding(0, 0, 6, 0);
            iconButton4.IconSize = 15;
            iconButton2.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 64, 102);

            // 3) Cada botón guarda su "id" en Tag (sirve para el switch del clic)
            iconButton1.Tag = "archivo";
            iconButton2.Tag = "opciones";
            iconButton3.Tag = "mantenimiento";
            iconButton4.Tag = "reporte";

            iconButton1.Click += BotonMenu_Click;
            iconButton2.Click += BotonMenu_Click;
            iconButton3.Click += BotonMenu_Click;
            iconButton4.Click += BotonMenu_Click;

            // 4) Título
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Acento;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // 5) Botón de cerrar (la X)
            iconPictureBox1.BackColor = FondoBarra;
            iconPictureBox1.Cursor = Cursors.Hand;

            // 6) Menú desplegable oscuro
            contextMenuStrip1.Renderer = new MenuOscuro();
            contextMenuStrip1.ShowImageMargin = false;
            contextMenuStrip1.Font = new Font("Segoe UI", 9.75F);
            sALIRToolStripMenuItem.Padding = new Padding(12, 6, 12, 6);
            sALIRToolStripMenuItem.Click += (s, e) => Close();
        }

        private void EstiloBoton(IconButton boton, IconChar icono)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(27, 41, 66);
            boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            boton.BackColor = FondoBarra;          // un Button NO acepta Transparent
            boton.ForeColor = TextoBarra;
            boton.Font = new Font("Segoe UI", 9.75F);
            boton.Cursor = Cursors.Hand;
            boton.Margin = new Padding(4, 10, 4, 10);
            boton.TextImageRelation = TextImageRelation.ImageBeforeText;
            boton.IconChar = icono;
            boton.IconSize = 16;
            boton.IconColor = IconoBarra;
        }

        private void BotonMenu_Click(object sender, EventArgs e)
        {
            var boton = (IconButton)sender;

            switch (boton.Tag as string)
            {
                case "archivo":
                    contextMenuStrip1.Show(boton, new Point(0, boton.Height));
                    break;

                case "opciones":
                    // aquí abrirás el formulario de configuración
                    break;

                case "mantenimiento":
                    // aquí abrirás Docente / Estudiante / Curso
                    break;

                case "reporte":
                    // aquí abrirás los reportes
                    break;
            }
        }

        private void Menucs_Load(object sender, EventArgs e)
        {
        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
