using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SistemaAgendamiento.Forms
{
    internal static class Estilo
    {
        internal static readonly Color Fondo = Color.FromArgb(23, 21, 20);
        internal static readonly Color Superficie = Color.FromArgb(34, 30, 27);
        internal static readonly Color Elevado = Color.FromArgb(45, 39, 34);
        internal static readonly Color Linea = Color.FromArgb(72, 61, 50);
        internal static readonly Color Oro = Color.FromArgb(229, 194, 133);
        internal static readonly Color Texto = Color.FromArgb(249, 242, 229);
        internal static readonly Color Secundario = Color.FromArgb(197, 184, 169);
        internal static readonly Color Seleccion = Color.FromArgb(85, 65, 43);

        internal static Font Titulo(float puntos) => new Font("Georgia", puntos);

        internal static void Boton(Button boton, bool primario)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.UseVisualStyleBackColor = false;
            boton.BackColor = primario ? Oro : Superficie;
            boton.ForeColor = primario ? Fondo : Texto;
            boton.FlatAppearance.BorderSize = primario ? 0 : 1;
            boton.FlatAppearance.BorderColor = Linea;
            boton.FlatAppearance.MouseOverBackColor = primario ? Color.FromArgb(245, 216, 165) : Elevado;
            boton.FlatAppearance.MouseDownBackColor = primario ? Color.FromArgb(207, 169, 109) : Seleccion;
            boton.Cursor = Cursors.Hand;
        }

        internal static void Campo(TextBox campo)
        {
            campo.BackColor = Elevado;
            campo.ForeColor = Texto;
            campo.BorderStyle = BorderStyle.FixedSingle;
        }

        internal sealed class Portada : Panel
        {
            internal Portada()
            {
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                BackColor = Superficie;
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                var area = ClientRectangle;
                if (area.Width == 0 || area.Height == 0) return;
                using (var fondo = new LinearGradientBrush(area, Superficie, Seleccion, 12f))
                    e.Graphics.FillRectangle(fondo, area);

                var modoOriginal = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int diametro = Math.Min(area.Width / 2, area.Height * 2);
                if (diametro > 0)
                {
                    using (var trazo = new Pen(Color.FromArgb(58, Oro)))
                        for (int i = 0; i < 7; i++)
                            e.Graphics.DrawEllipse(trazo, area.Right - diametro + 36 + i * 13,
                                -diametro / 3 + i * 9, diametro, diametro);
                }
                e.Graphics.SmoothingMode = modoOriginal;
                using (var borde = new Pen(Linea))
                    e.Graphics.DrawRectangle(borde, 0, 0, area.Width - 1, area.Height - 1);
            }
        }
    }
}
