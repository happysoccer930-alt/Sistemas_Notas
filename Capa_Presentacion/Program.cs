using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa_Presentacion
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var splash = new Pantalla_Carga())
            {
                splash.Show();
                Application.DoEvents();

                // Tareas pesadas aquí (BD, config, caché, etc.)
                // System.Threading.Thread.Sleep(3000);

                while (splash.Visible)
                    Application.DoEvents();
            }

            Application.Run(new Login());
        }
    }
}
