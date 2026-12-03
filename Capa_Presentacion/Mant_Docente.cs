using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace Capa_Presentacion
{
    public partial class Mant_Docente : Form
    {
        public Mant_Docente()
        {
            InitializeComponent();
            // DataGridView oscuro
            grid.BackgroundColor = Color.FromArgb(17, 28, 47);
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(27, 42, 68);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 46;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 35, 58);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(143, 180, 232);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            grid.DefaultCellStyle.BackColor = Color.FromArgb(17, 28, 47);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(219, 231, 255);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 78, 216);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(15, 26, 44);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {

        }

        private void grip_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
