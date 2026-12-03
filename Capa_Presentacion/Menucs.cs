using System;
using System.Collections.Generic;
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
        private Dictionary<string, ContextMenuStrip> _menus;

        public Menucs()
        {
            InitializeComponent();

            BackColor = Color.FromArgb(11, 18, 32);
            ForeColor = TextoBarra;

            //Contenedor : TAG del boton = menu desplegable
            _menus = new Dictionary<string, ContextMenuStrip>
            {
                { "archivo", MenuArchivo },
                { "opciones", MenuOpciones },
                { "mantenimiento", MenuMantenimiento },
                { "informe", MenuInforme},
                { "notas", MenuNotas }
            };
            // 1) Estilo común para los 4 botones
            EstiloBoton(btnarchivo, IconChar.FolderOpen);   // Archivo
            EstiloBoton(btnopciones, IconChar.Gear);         // Opciones
            EstiloBoton(btnmantenimiento, IconChar.Wrench);       // Mantenimiento
            EstiloBoton(btninformes, IconChar.ChartBar);     // Reporte
            EstiloBoton(btnnotas, IconChar.ClipboardList);     // Notas
            
            // 2) Propiedades EXTRA por botón (sobrescriben el estilo común)
            btnarchivo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnarchivo.ForeColor = Acento;

            btnmantenimiento.Padding = new Padding(0, 0, 6, 0);
            btninformes.IconSize = 15;
            btnopciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 64, 102);

            // 3) Cada botón guarda su "id" en Tag (sirve para el switch del clic)
            btnarchivo.Tag = "archivo";
            btnopciones.Tag = "opciones";
            btnmantenimiento.Tag = "mantenimiento";
            btninformes.Tag = "informe";
            btnnotas.Tag = "notas";

            btnarchivo.Click += BotonMenu_Click;
            btnopciones.Click += BotonMenu_Click;
            btnmantenimiento.Click += BotonMenu_Click;
            btninformes.Click += BotonMenu_Click;
            btnnotas.Click += BotonMenu_Click;

            // 4) Título
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Acento;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // 5) Botón de cerrar (la X)
            iconPictureBox1.BackColor = FondoBarra;
            iconPictureBox1.Cursor = Cursors.Hand;

            // 6) Menús desplegables oscuros
            foreach (var m in _menus.Values)
                EstilizarMenu(m);

            sALIRToolStripMenuItem.Click += (s, e) => Close();
        }
        private void EstilizarMenu(ContextMenuStrip menu)
        {
            menu.Renderer = new MenuOscuro();
            menu.ShowImageMargin = false;
            menu.Font = new Font("Segoe UI", 9.75F);
            foreach (ToolStripItem item in menu.Items)
            {
                item.Padding = new Padding(12, 6, 12, 6);
            }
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

            string clave = boton.Tag as String;
            
            if(clave !=null && _menus.TryGetValue(clave, out  var menu))
                menu.Show(boton, new Point(0, boton.Height));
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
