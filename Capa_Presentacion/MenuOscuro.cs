using System.Drawing;
using System.Windows.Forms;

namespace Capa_Presentacion
{
    /// <summary>
    /// Renderer oscuro para MenuStrip, ContextMenuStrip y ToolStrip.
    /// Se asigna con: menu.Renderer = new MenuOscuro();
    /// </summary>
    public class MenuOscuro : ToolStripProfessionalRenderer
    {
        public MenuOscuro() : base(new ColoresMenuOscuro())
        {
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            // Texto blanco al pasar el mouse, azulado cuando está normal
            e.TextColor = (e.Item.Selected || e.Item.Pressed)
                ? Color.White
                : Color.FromArgb(219, 231, 255);
            base.OnRenderItemText(e);
        }
    }

    /// <summary>
    /// Tabla de colores que usa el renderer.
    /// Cada propiedad sobrescrita cambia una parte concreta del menú.
    /// </summary>
    public class ColoresMenuOscuro : ProfessionalColorTable
    {
        private static readonly Color Fondo = Color.FromArgb(17, 28, 47);
        private static readonly Color Borde = Color.FromArgb(45, 64, 102);
        private static readonly Color Hover = Color.FromArgb(29, 78, 216);

        // --- Desplegables (ContextMenuStrip / submenús) ---
        public override Color ToolStripDropDownBackground => Fondo;
        public override Color ImageMarginGradientBegin => Fondo;
        public override Color ImageMarginGradientMiddle => Fondo;
        public override Color ImageMarginGradientEnd => Fondo;
        public override Color MenuBorder => Borde;
        public override Color MenuItemBorder => Hover;
        public override Color MenuItemSelected => Hover;
        public override Color MenuItemSelectedGradientBegin => Hover;
        public override Color MenuItemSelectedGradientEnd => Hover;
        public override Color MenuItemPressedGradientBegin => Fondo;
        public override Color MenuItemPressedGradientEnd => Fondo;
        public override Color SeparatorDark => Borde;
        public override Color SeparatorLight => Borde;

        // --- Barra superior (MenuStrip / ToolStrip) ---
        public override Color MenuStripGradientBegin => Fondo;
        public override Color MenuStripGradientEnd => Fondo;
        public override Color ToolStripGradientBegin => Fondo;
        public override Color ToolStripGradientMiddle => Fondo;
        public override Color ToolStripGradientEnd => Fondo;
    }
}
