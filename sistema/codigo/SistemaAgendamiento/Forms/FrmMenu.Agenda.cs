using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaAgendamiento.Datos;

namespace SistemaAgendamiento.Forms
{
    public partial class FrmMenu
    {
        private DataGridView vistaAgenda;
        private Label resumenHoy;
        private static readonly string ConsultaHuecos = @"
            WITH Digitos AS (SELECT n FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) d(n)),
            Turnos AS (
                SELECT a.n * 10 + b.n AS Posicion,
                    DATEADD(minute, 30 * (a.n * 10 + b.n), CONVERT(datetime2, @dia)) AS Inicio
                FROM Digitos a CROSS JOIN Digitos b WHERE a.n * 10 + b.n < 48
            )
            SELECT p.IdProfesional, p.Nombre, p.Activo, t.Posicion,
                CASE WHEN h.Habilitado = 1 AND p.Activo = 1 AND NOT EXISTS (
                    SELECT 1 FROM dbo.CITA c WHERE c.IdProfesional = p.IdProfesional
                    AND c.Estado NOT IN (N'Cancelada', N'Ausente')
                    AND c.FechaHoraInicio < DATEADD(minute, 30, t.Inicio) AND c.FechaHoraFin > t.Inicio
                ) THEN 1 ELSE 0 END AS Libre
            FROM dbo.PROFESIONAL p CROSS JOIN Turnos t
            OUTER APPLY dbo.TurnoHabilitado(p.IdProfesional, t.Inicio, DATEADD(minute, 30, t.Inicio)) h
            WHERE (@profesional = 0 OR p.IdProfesional = @profesional)
                AND (p.Activo = 1 OR EXISTS (
                    SELECT 1 FROM dbo.CITA c WHERE c.IdProfesional = p.IdProfesional
                    AND c.FechaHoraInicio < DATEADD(day, 1, @dia) AND c.FechaHoraFin > @dia
                ))
            ORDER BY p.Nombre, p.IdProfesional, t.Posicion";

        private static SqlParameter Parametro(string nombre, SqlDbType tipo, object valor)
        {
            return new SqlParameter(nombre, tipo) { Value = valor };
        }

        private Task<DataTable> ConsultarHuecos(DateTime dia, int profesional = 0)
        {
            return ConexionBD.ConsultarAsync(ConsultaHuecos,
                Parametro("@dia", SqlDbType.Date, dia), Parametro("@profesional", SqlDbType.Int, profesional));
        }

        private async Task CargarResumenHoy(FlowLayoutPanel destino)
        {
            var hoy = DateTime.Today;
            var citas = await ConexionBD.ConsultarAsync(@"
                SELECT c.FechaHoraInicio, c.Estado, cl.Nombre, p.Nombre AS Profesional
                FROM dbo.CITA c JOIN dbo.CLIENTE cl ON cl.IdCliente = c.IdCliente
                JOIN dbo.PROFESIONAL p ON p.IdProfesional = c.IdProfesional
                WHERE c.FechaHoraInicio >= @hoy AND c.FechaHoraInicio < DATEADD(day, 1, @hoy)
                ORDER BY c.FechaHoraInicio", Parametro("@hoy", SqlDbType.Date, hoy));
            var huecos = await ConsultarHuecos(hoy);
            if (IsDisposed || destino != tarjetasInicio) return;
            var ahora = DateTime.Now;
            var pendientes = citas.Rows.Cast<DataRow>().Where(f =>
                (string)f["Estado"] == "Programada" || (string)f["Estado"] == "Llegó").ToArray();
            var proxima = pendientes.FirstOrDefault(f => (DateTime)f["FechaHoraInicio"] >= ahora);
            int libres = huecos.Rows.Cast<DataRow>().Count(f => (int)f["Libre"] == 1 &&
                hoy.AddMinutes(30 * (int)f["Posicion"]) > ahora);
            resumenHoy.Text = (proxima == null ? "Sin próximas citas hoy" :
                string.Format("Próxima · {0:HH:mm} · {1} con {2}", proxima["FechaHoraInicio"], proxima["Nombre"], proxima["Profesional"]))
                + "\r\n" + pendientes.Length + " por atender · " + libres + " huecos de 30 min";
            estado.Text = "Agenda de hoy actualizada.";
        }

        private DataGridView CrearVistaAgenda()
        {
            var vista = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false, RowHeadersVisible = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                EnableHeadersVisualStyles = false, BackgroundColor = Estilo.Fondo, GridColor = Estilo.Linea,
                BorderStyle = BorderStyle.None, ColumnHeadersHeight = 44, RowTemplate = { Height = 47 },
                DefaultCellStyle = { BackColor = Estilo.Superficie, ForeColor = Estilo.Texto,
                    SelectionBackColor = Estilo.Seleccion, SelectionForeColor = Estilo.Texto, WrapMode = DataGridViewTriState.True,
                    Padding = new Padding(7, 0, 6, 0) },
                ColumnHeadersDefaultCellStyle = { BackColor = Estilo.Elevado, ForeColor = Estilo.Oro }
            };
            vista.CellMouseClick += async (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.ColumnIndex > 0 && e.RowIndex >= 0)
                    await ActivarCeldaAgenda(e.ColumnIndex, e.RowIndex);
            };
            vista.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter || vista.CurrentCell == null) return;
                e.SuppressKeyPress = true;
                await AbrirDetalleVisual();
            };
            return vista;
        }

        private async Task CargarVistaAgenda(DateTime dia, int profesional, DataTable citas, int version)
        {
            var vista = vistaAgenda;
            var huecos = await ConsultarHuecos(dia, profesional);
            if (IsDisposed || vista != vistaAgenda || version != versionConsulta) return;
            vista.SuspendLayout();
            try
            {
                vista.Columns.Clear();
                vista.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Hora", Width = 66, Frozen = true, SortMode = DataGridViewColumnSortMode.NotSortable
                });
                vista.Rows.Add(48);
                int horaActual = dia == DateTime.Today ? (int)DateTime.Now.TimeOfDay.TotalMinutes / 30 : -1;
                for (int fila = 0; fila < 48; fila++)
                {
                    var celda = vista[0, fila];
                    celda.Value = dia.AddMinutes(fila * 30).ToString("HH:mm");
                    celda.Style.BackColor = fila == horaActual ? Estilo.Oro : Estilo.Elevado;
                    celda.Style.ForeColor = fila == horaActual ? Estilo.Fondo : Estilo.Secundario;
                }
                foreach (var agenda in huecos.Rows.Cast<DataRow>().GroupBy(f => (int)f["IdProfesional"]))
                {
                    int columna = vista.Columns.Add(new DataGridViewTextBoxColumn
                    {
                        HeaderText = (string)agenda.First()["Nombre"], Width = 173,
                        SortMode = DataGridViewColumnSortMode.NotSortable
                    });
                    var reservas = citas.Rows.Cast<DataRow>().Where(f => (int)f["IdProfesional"] == agenda.Key &&
                        (string)f["Estado"] != "Cancelada" && (string)f["Estado"] != "Ausente").ToArray();
                    foreach (var tramo in agenda)
                    {
                        int fila = (int)tramo["Posicion"];
                        DateTime inicio = dia.AddMinutes(fila * 30);
                        var activas = reservas.Where(f => (DateTime)f["FechaHoraInicio"] < inicio.AddMinutes(30) &&
                            (DateTime)f["FechaHoraFin"] > inicio).ToArray();
                        bool libre = (int)tramo["Libre"] == 1 && inicio > DateTime.Now;
                        var celda = vista[columna, fila];
                        celda.Tag = new CeldaAgenda(inicio, agenda.Key, libre, activas);
                        if (activas.Length == 0)
                        {
                            celda.Value = libre ? "+ Reservar" : "";
                            celda.Style.ForeColor = Estilo.Secundario;
                            continue;
                        }
                        var cita = activas[0];
                        celda.Value = activas.Length > 1 ? activas.Length + " citas" : cita["Cliente"] + "\n" + cita["Servicio"];
                        celda.Style.BackColor = ColorEstado((string)cita["Estado"]);
                    }
                }
                vista.FirstDisplayedScrollingRowIndex = horaActual >= 0 ? Math.Max(0, horaActual - 1) : 16;
            }
            finally { vista.ResumeLayout(); }
        }

        private static Color ColorEstado(string estadoCita)
        {
            switch (estadoCita)
            {
                case "Llegó": return Color.FromArgb(43, 75, 65);
                case "Atendida": return Color.FromArgb(53, 58, 71);
                default: return Estilo.Seleccion;
            }
        }

        private Task AbrirDetalleVisual()
        {
            var celda = vistaAgenda.CurrentCell;
            return celda == null ? Task.CompletedTask : ActivarCeldaAgenda(celda.ColumnIndex, celda.RowIndex);
        }

        private async Task ActivarCeldaAgenda(int columna, int fila)
        {
            if (columna <= 0 || fila < 0 || !(vistaAgenda[columna, fila].Tag is CeldaAgenda celda)) return;
            if (celda.Citas.Length == 1) await AbrirDetalle(celda.Citas[0]);
            else if (celda.Citas.Length > 1)
            {
                using (var menu = new ContextMenuStrip())
                {
                    foreach (var cita in celda.Citas)
                        menu.Items.Add(cita["Inicio"] + " · " + cita["Cliente"], null, async (s, e) => await AbrirDetalle(cita));
                    var cerrado = new TaskCompletionSource<bool>();
                    menu.Closed += (s, e) => cerrado.TrySetResult(true);
                    menu.Show(Cursor.Position);
                    await cerrado.Task;
                }
            }
            else if (celda.Libre)
            {
                using (var formulario = new FrmCita(turno: celda.Inicio, profesional: celda.Profesional))
                    if (formulario.ShowDialog(this) == DialogResult.OK) await CargarTabla();
            }
        }

        private async Task AbrirDetalle(DataRow cita)
        {
            int id = (int)cita["IdCita"];
            string anterior = (string)cita["Estado"];
            using (var dialogo = CrearDialogo("Detalle de cita", new Size(610, 365)))
            {
                var detalle = new Label
                {
                    Bounds = new Rectangle(24, 20, 562, 162), ForeColor = Estilo.Texto,
                    Text = string.Format("{0}\r\n{1:ddd dd/MM/yyyy · HH:mm} – {2:HH:mm}\r\n{3} · {4}\r\nEstado: {5}\r\n{6}",
                        cita["Cliente"], cita["FechaHoraInicio"], cita["FechaHoraFin"], cita["Profesional"],
                        cita["Servicio"], anterior, cita["Observacion"])
                };
                dialogo.Controls.Add(detalle);
                var acciones = new FlowLayoutPanel { Bounds = new Rectangle(24, 190, 562, 152) };
                dialogo.Controls.Add(acciones);
                string siguiente = null;
                bool editar = false;
                bool eliminar = false;
                acciones.Controls.Add(BotonBarra("WhatsApp", (s, e) => AbrirWhatsApp(dialogo, cita)));
                if (anterior == "Programada" || anterior == "Llegó")
                {
                    acciones.Controls.Add(BotonBarra("Editar cita", (s, e) => { editar = true; dialogo.Close(); }, true));
                    foreach (string estadoCita in anterior == "Programada"
                        ? new[] { "Llegó", "Atendida", "Ausente", "Cancelada" }
                        : new[] { "Atendida", "Cancelada" })
                    {
                        acciones.Controls.Add(BotonBarra(estadoCita, (s, e) =>
                        {
                            if (MessageBox.Show(dialogo, "¿Cambiar el estado a «" + estadoCita + "»?", "Actualizar cita",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                            siguiente = estadoCita;
                            dialogo.Close();
                        }));
                    }
                }
                acciones.Controls.Add(BotonBarra("Eliminar cita", (s, e) => { eliminar = true; dialogo.Close(); }));
                dialogo.ShowDialog(this);
                if (eliminar) await EliminarRegistroAsync("Citas", cita);
                else if (editar)
                {
                    using (var editor = new FrmCita(id))
                        if (editor.ShowDialog(this) == DialogResult.OK) await CargarTabla();
                }
                else if (siguiente != null)
                {
                    try
                    {
                        int filas = await CambiarEstadoCitaAsync(cita, siguiente);
                        if (filas == 0) MessageBox.Show(this, "La cita cambió desde que abriste el detalle. Revisa la agenda y vuelve a abrirla.");
                        await CargarTabla();
                    }
                    catch (Exception ex) { MostrarError("No se pudo actualizar la cita.", ex); }
                }
            }
        }

        private static Task<int> CambiarEstadoCitaAsync(DataRow original, string siguiente)
        {
            return EjecutarAsync(@"UPDATE dbo.CITA SET Estado=@siguiente WHERE IdCita=@id AND Estado=@anterior
                AND NOT EXISTS (
                    SELECT IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin,
                           CONVERT(VARBINARY(500), Observacion), DATALENGTH(Observacion)
                    EXCEPT
                    SELECT @cliente, @profesional, @servicio, @inicio, @fin,
                           CONVERT(VARBINARY(500), @nota), DATALENGTH(@nota))",
                Parametro("@id", SqlDbType.Int, original["IdCita"]),
                Parametro("@anterior", SqlDbType.NVarChar, original["Estado"]),
                Parametro("@siguiente", SqlDbType.NVarChar, siguiente),
                Parametro("@cliente", SqlDbType.Int, original["IdCliente"]),
                Parametro("@profesional", SqlDbType.Int, original["IdProfesional"]),
                Parametro("@servicio", SqlDbType.Int, original["IdServicio"]),
                Parametro("@inicio", SqlDbType.DateTime2, original["FechaHoraInicio"]),
                Parametro("@fin", SqlDbType.DateTime2, original["FechaHoraFin"]),
                Parametro("@nota", SqlDbType.NVarChar, original["Observacion"]));
        }

        private static void AbrirWhatsApp(IWin32Window owner, DataRow cita)
        {
            string telefono = Convert.ToString(cita["Telefono"]).Trim();
            string digitos = DigitosTelefono(telefono);
            if (!telefono.StartsWith("+") || digitos.Length < 8 || digitos.Length > 15 || digitos[0] == '0')
            {
                MessageBox.Show(owner, "Guarda el teléfono con código de país, por ejemplo +591, antes de abrir WhatsApp.");
                return;
            }
            string mensaje = string.Format("Hola, {0}. Confirmamos tu cita en Barber & Beauty el {1:dd/MM/yyyy} a las {1:HH:mm} con {2}. Servicio: {3}.",
                cita["Cliente"], cita["FechaHoraInicio"], cita["Profesional"], cita.IsNull("Servicio") ? "por confirmar" : cita["Servicio"]);
            try
            {
                Process.Start(new ProcessStartInfo("https://wa.me/" + digitos + "?text=" + Uri.EscapeDataString(mensaje))
                    { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al abrir WhatsApp: {0}", ex);
                MessageBox.Show(owner, "No se pudo abrir WhatsApp en el navegador.");
            }
        }

        private static async Task<int> EjecutarAsync(string sql, params SqlParameter[] parametros)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            using (var cmd = new SqlCommand(sql, conexion))
            {
                cmd.Parameters.AddRange(parametros);
                await conexion.OpenAsync();
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        private void MostrarError(string mensaje, Exception ex)
        {
            Trace.TraceError("{0} {1}", mensaje, ex);
            if (!IsDisposed) MessageBox.Show(this, mensaje);
        }

        private static Form CrearDialogo(string titulo, Size tamano)
        {
            return new Form
            {
                Text = titulo, ClientSize = tamano, StartPosition = FormStartPosition.CenterParent,
                BackColor = Estilo.Fondo, ForeColor = Estilo.Texto, Font = new Font("Segoe UI", 10),
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false
            };
        }

        private sealed class CeldaAgenda
        {
            internal readonly DateTime Inicio;
            internal readonly int Profesional;
            internal readonly bool Libre;
            internal readonly DataRow[] Citas;

            internal CeldaAgenda(DateTime inicio, int profesional, bool libre, DataRow[] citas)
            {
                Inicio = inicio;
                Profesional = profesional;
                Libre = libre;
                Citas = citas;
            }
        }
    }
}
