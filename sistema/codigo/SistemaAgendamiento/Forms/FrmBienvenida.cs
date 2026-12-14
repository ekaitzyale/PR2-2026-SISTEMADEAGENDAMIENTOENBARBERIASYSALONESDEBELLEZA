using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaAgendamiento.Forms
{
    public sealed class FrmBienvenida : Form
    {
        private readonly Timer temporizador;

        public FrmBienvenida(bool cierreAutomatico = true)
        {
            Text = "Barber & Beauty";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(660, 320);
            BackColor = Estilo.Fondo;
            ShowInTaskbar = false;
            Font = new Font("Segoe UI", 10);

            var portada = new Estilo.Portada { Dock = DockStyle.Fill };
            portada.Controls.Add(new Label
            {
                Text = "Barber & Beauty", UseMnemonic = false,
                ForeColor = Estilo.Texto, BackColor = Color.Transparent, Font = Estilo.Titulo(37),
                Bounds = new Rectangle(40, 92, 580, 78)
            });
            portada.Controls.Add(new Label
            {
                Text = "Gestión de citas y servicios", ForeColor = Estilo.Secundario,
                BackColor = Color.Transparent, Bounds = new Rectangle(44, 177, 440, 28)
            });
            portada.Controls.Add(new Panel
            {
                BackColor = Estilo.Oro, Bounds = new Rectangle(45, 226, 60, 2)
            });
            Controls.Add(portada);

            temporizador = new Timer { Interval = 650 };
            temporizador.Tick += (s, e) =>
            {
                temporizador.Stop();
                Close();
            };
            if (cierreAutomatico) Shown += (s, e) => temporizador.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) temporizador.Dispose();
            base.Dispose(disposing);
        }
    }
}
