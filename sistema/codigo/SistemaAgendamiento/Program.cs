using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaAgendamiento
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var bienvenida = new Forms.FrmBienvenida(cierreAutomatico: false))
            {
                bool lista = false;
                bienvenida.Shown += async (sender, args) =>
                {
                    bienvenida.Enabled = false;
                    try
                    {
                        await Task.Run((Action)Datos.ConexionBD.PrepararBase);
                        lista = true;
                    }
                    catch (Datos.EsquemaIncompatibleException ex)
                    {
                        MessageBox.Show(bienvenida, ex.Message, "Configuración de SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    catch (Exception ex)
                    {
                        Trace.TraceError("Error al preparar SQL Server: {0}", ex);
                        MessageBox.Show(bienvenida,
                            "No se pudo preparar la base. Comprueba el servidor, el catálogo y los permisos. " +
                            "Si es una instalación nueva, un administrador puede ejecutar el instalador SQL.",
                            "Configuración de SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    finally { if (!bienvenida.IsDisposed) bienvenida.Close(); }
                };
                bienvenida.ShowDialog();
                if (!lista) return;
            }
            Application.Run(new Forms.FrmMenu());
        }
    }
}
