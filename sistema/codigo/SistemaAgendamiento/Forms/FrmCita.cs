using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaAgendamiento.Datos;

namespace SistemaAgendamiento.Forms
{
    // Alta y modificación de reservas con verificación de disponibilidad en una transacción.
    public sealed class FrmCita : Form
    {
        private readonly int? idCita;
        private readonly Button guardar;
        private DateTime? inicioOriginal;
        private TimeSpan? intervaloOriginal;
        private int? servicioOriginal;
        private bool guardando;
        private readonly ComboBox clientes = new ComboBox(), profesionales = new ComboBox(), servicios = new ComboBox();
        private readonly DateTimePicker fecha = new DateTimePicker(), hora = new DateTimePicker();
        private readonly TextBox observacion = new EntradaConLimite();
        private readonly Label resumen = new Label();
        private readonly Color fondo = Color.FromArgb(17, 23, 32), panel = Color.FromArgb(27, 35, 46), oro = Color.FromArgb(214, 179, 113);

        public FrmCita(int? cita = null)
        {
            idCita = cita;
            Text = cita.HasValue ? "Editar cita" : "Nueva cita";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            ClientSize = new Size(520, 650);
            BackColor = fondo; ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);
            var cabecera = new Panel { Bounds = new Rectangle(0, 0, 520, 75), BackColor = panel };
            cabecera.Controls.Add(new Label { Text = cita.HasValue ? "EDITAR RESERVA" : "NUEVA RESERVA", ForeColor = oro, Font = new Font("Segoe UI", 18, FontStyle.Bold), Bounds = new Rectangle(24, 12, 470, 36) });
            cabecera.Controls.Add(new Label { Text = "BARBER & BEAUTY  /  AGENDA", ForeColor = Color.FromArgb(158, 171, 186), Font = new Font("Segoe UI", 9), Bounds = new Rectangle(25, 48, 460, 20) });
            Controls.Add(cabecera);
            int y = 95;
            AgregarTitulo("CLIENTE", ref y); AgregarControl(clientes, ref y);
            AgregarTitulo("PROFESIONAL", ref y); AgregarControl(profesionales, ref y);
            AgregarTitulo("SERVICIO", ref y); AgregarControl(servicios, ref y);
            AgregarTitulo("FECHA", ref y); AgregarControl(fecha, ref y);
            AgregarTitulo("HORA", ref y); AgregarControl(hora, ref y);
            AgregarTitulo("OBSERVACIONES (OPCIONAL)", ref y); AgregarControl(observacion, ref y);
            resumen.SetBounds(24, y + 4, 465, 40);
            resumen.ForeColor = oro;
            Controls.Add(resumen);
            guardar = new Button { Text = cita.HasValue ? "Guardar cambios" : "Confirmar cita", BackColor = oro, ForeColor = fondo, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            guardar.FlatAppearance.BorderSize = 0;
            guardar.SetBounds(24, y + 60, 460, 45);
            guardar.Cursor = Cursors.Hand;
            guardar.Click += async (s, e) => await Guardar();
            Controls.Add(guardar);
            AcceptButton = guardar;
            foreach (var cb in new[] { clientes, profesionales, servicios })
            {
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
                cb.BackColor = panel; cb.ForeColor = Color.White;
                cb.FlatStyle = FlatStyle.Flat;
            }
            fecha.Format = DateTimePickerFormat.Short;
            fecha.MinDate = new DateTime(2000, 1, 1);
            hora.Format = DateTimePickerFormat.Custom;
            hora.CustomFormat = "HH:mm";
            hora.ShowUpDown = true;
            servicios.SelectedIndexChanged += (s, e) => ActualizarResumen();
            fecha.ValueChanged += (s, e) => ActualizarResumen();
            hora.ValueChanged += (s, e) => ActualizarResumen();
            observacion.MaxLength = 250;
            guardar.Enabled = false;
            resumen.Text = "Cargando datos de la cita…";
            Shown += async (s, e) => await CargarDatos();
            FormClosing += (s, e) => { if (guardando) e.Cancel = true; };
        }

        private async Task CargarDatos()
        {
            try
            {
                var listaClientes = ConexionBD.ConsultarAsync("SELECT IdCliente, Nombre + N' · ' + Telefono AS Nombre FROM dbo.CLIENTE ORDER BY Nombre");
                var listaProfesionales = ConexionBD.ConsultarAsync("SELECT IdProfesional, Nombre FROM dbo.PROFESIONAL WHERE Activo = 1 ORDER BY Nombre");
                var listaServicios = ConexionBD.ConsultarAsync("SELECT IdServicio, Nombre + N' (' + CONVERT(NVARCHAR(12), DuracionMinutos) + N' min)' AS Nombre, DuracionMinutos FROM dbo.SERVICIO WHERE Activo = 1 ORDER BY Nombre");
                await Task.WhenAll(listaClientes, listaProfesionales, listaServicios);
                if (IsDisposed) return;

                CargarLista(clientes, await listaClientes);
                CargarLista(profesionales, await listaProfesionales);
                CargarLista(servicios, await listaServicios);
                if (idCita.HasValue && !await CargarCita())
                {
                    if (!IsDisposed) resumen.Text = "La cita ya no está programada. Actualiza la agenda.";
                    return;
                }
                if (IsDisposed) return;
                ActualizarResumen();
                guardar.Enabled = true;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al cargar datos de la cita: {0}", ex);
                if (!IsDisposed) resumen.Text = "No se pudieron cargar los datos. Comprueba la conexión y vuelve a abrir la cita.";
            }
        }

        private void AgregarTitulo(string nombre, ref int y)
        {
            Controls.Add(new Label { Text = nombre, Left = 24, Top = y, Width = 460, Height = 21, ForeColor = oro, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            y += 22;
        }

        private void AgregarControl(Control control, ref int y)
        {
            control.SetBounds(24, y, 460, 32);
            if (control is TextBox) { ((TextBox)control).BackColor = panel; ((TextBox)control).ForeColor = Color.White; ((TextBox)control).BorderStyle = BorderStyle.FixedSingle; }
            Controls.Add(control);
            y += 51;
        }

        private static void CargarLista(ComboBox combo, DataTable tabla)
        {
            // Una lista sin CurrencyManager permite mantener la selección vacía.
            combo.DisplayMember = "Nombre";
            var opciones = new DataRowView[tabla.DefaultView.Count];
            tabla.DefaultView.CopyTo(opciones, 0);
            combo.Items.AddRange(opciones);
        }

        private static void Seleccionar(ComboBox combo, object id)
        {
            foreach (DataRowView opcion in combo.Items)
            {
                if (!Equals(opcion[0], id)) continue;
                combo.SelectedItem = opcion;
                return;
            }
        }

        private async Task<bool> CargarCita()
        {
            var datos = await ConexionBD.ConsultarAsync(
                "SELECT IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin, Observacion FROM dbo.CITA WHERE IdCita = @id AND Estado = N'Programada'",
                new SqlParameter("@id", SqlDbType.Int) { Value = idCita.Value });
            if (IsDisposed || datos.Rows.Count == 0) return false;
            var fila = datos.Rows[0];
            Seleccionar(clientes, fila["IdCliente"]);
            Seleccionar(profesionales, fila["IdProfesional"]);
            Seleccionar(servicios, fila["IdServicio"]);
            fecha.Value = ((DateTime)fila["FechaHoraInicio"]).Date;
            hora.Value = (DateTime)fila["FechaHoraInicio"];
            inicioOriginal = (DateTime)fila["FechaHoraInicio"];
            intervaloOriginal = (DateTime)fila["FechaHoraFin"] - inicioOriginal.Value;
            servicioOriginal = fila.IsNull("IdServicio") ? (int?)null : (int)fila["IdServicio"];
            observacion.Text = Convert.ToString(fila["Observacion"]);
            return true;
        }

        private DateTime Inicio() { return fecha.Value.Date.AddHours(hora.Value.Hour).AddMinutes(hora.Value.Minute); }
        private bool ConservaIntervalo(int servicio)
        {
            return servicioOriginal == servicio && intervaloOriginal.HasValue;
        }

        private TimeSpan Duracion()
        {
            var fila = servicios.SelectedItem as DataRowView;
            if (fila == null) return TimeSpan.Zero;
            return ConservaIntervalo((int)fila[0]) ? intervaloOriginal.Value : TimeSpan.FromMinutes((int)fila["DuracionMinutos"]);
        }

        private void ActualizarResumen()
        {
            TimeSpan duracion = Duracion();
            if (duracion <= TimeSpan.Zero)
            {
                resumen.Text = "Selecciona un servicio para calcular la duración.";
                return;
            }
            var inicio = Inicio();
            try
            {
                var fin = inicio.Add(duracion);
                resumen.Text = "Horario: " + inicio.ToString("dd/MM/yyyy HH:mm") + " – " +
                    fin.ToString(fin.Date == inicio.Date ? "HH:mm" : "dd/MM/yyyy HH:mm");
            }
            catch (ArgumentOutOfRangeException) { resumen.Text = "La fecha o duración no es válida."; }
        }

        private async Task Guardar()
        {
            if (guardando || !guardar.Enabled) return;
            if (clientes.SelectedIndex < 0 || profesionales.SelectedIndex < 0 || servicios.SelectedIndex < 0)
            { MessageBox.Show("Registra y selecciona un cliente, un profesional y un servicio."); return; }
            TimeSpan duracion = Duracion();
            if (duracion <= TimeSpan.Zero) { MessageBox.Show("La duración del servicio no es válida."); return; }
            DateTime inicio = Inicio();
            bool mismoInicio = inicioOriginal.HasValue &&
                inicio == inicioOriginal.Value.AddTicks(-(inicioOriginal.Value.Ticks % TimeSpan.TicksPerMinute));
            if (mismoInicio) inicio = inicioOriginal.Value;
            if (!mismoInicio && inicio < DateTime.Now)
            {
                MessageBox.Show(idCita.HasValue
                    ? "No puedes reprogramar la cita a una fecha u hora pasada."
                    : "La nueva cita debe tener una fecha y hora futuras.");
                return;
            }
            DateTime fin;
            try { fin = inicio.Add(duracion); }
            catch (ArgumentOutOfRangeException) { MessageBox.Show("La fecha o duración no es válida."); return; }

            string nota = observacion.Text.Trim();
            if (nota.Length > 250) { MessageBox.Show("La observación no debe superar 250 caracteres."); return; }
            int cliente = (int)((DataRowView)clientes.SelectedItem)[0];
            int profesional = (int)((DataRowView)profesionales.SelectedItem)[0];
            int servicio = (int)((DataRowView)servicios.SelectedItem)[0];
            bool conservaIntervalo = ConservaIntervalo(servicio);
            string etiqueta = guardar.Text;
            guardando = true;
            guardar.Text = "Guardando…";
            foreach (Control control in new Control[] { guardar, clientes, profesionales, servicios, fecha, hora, observacion })
                control.Enabled = false;
            ResultadoGuardado resultado;
            try
            {
                resultado = await Task.Run(() => PersistirCita(cliente, profesional, servicio, inicio, fin, nota, conservaIntervalo));
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al guardar cita: {0}", ex);
                MessageBox.Show(this, "No se pudo guardar la cita. Comprueba la conexión e inténtalo nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                guardando = false;
                guardar.Text = etiqueta;
                foreach (Control control in new Control[] { guardar, clientes, profesionales, servicios, fecha, hora, observacion })
                    control.Enabled = true;
            }

            switch (resultado)
            {
                case ResultadoGuardado.HorarioOcupado:
                    MessageBox.Show(this, "El profesional ya tiene una cita en ese horario. Selecciona otro turno.", "Horario ocupado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                case ResultadoGuardado.Bloqueo:
                    MessageBox.Show(this, "La agenda está ocupada. Vuelve a intentar el guardado.");
                    return;
                case ResultadoGuardado.CatalogoNoDisponible:
                    MessageBox.Show(this, "El profesional o servicio dejó de estar activo. Vuelve a abrir la cita y elige uno disponible.");
                    return;
                case ResultadoGuardado.DuracionActualizada:
                    MessageBox.Show(this, "La duración del servicio cambió. Vuelve a abrir la cita para revisar el horario.");
                    return;
                case ResultadoGuardado.CitaNoEditable:
                    MessageBox.Show(this, "La cita ya no puede modificarse. Actualiza la agenda.");
                    return;
            }

            MessageBox.Show(this, "Cita guardada correctamente.", "Reserva confirmada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private ResultadoGuardado PersistirCita(int cliente, int profesional, int servicio, DateTime inicio, DateTime fin, string nota, bool conservaIntervalo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();
                // Serializa reservas del mismo profesional mediante bloqueo de aplicación por transacción.
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var lockCmd = new SqlCommand("DECLARE @r INT; EXEC @r = sp_getapplock @Resource = @recurso, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000; SELECT @r;", conexion, transaccion))
                    {
                        lockCmd.Parameters.Add("@recurso", SqlDbType.NVarChar, 255).Value = "AgendaProfesional:" + profesional;
                        if (Convert.ToInt32(lockCmd.ExecuteScalar()) < 0) return ResultadoGuardado.Bloqueo;
                    }
                    using (var catalogo = new SqlCommand(@"SELECT DuracionMinutos FROM dbo.SERVICIO WITH (HOLDLOCK)
                        WHERE IdServicio = @servicio AND Activo = 1 AND EXISTS (
                            SELECT 1 FROM dbo.PROFESIONAL WITH (HOLDLOCK) WHERE IdProfesional = @profesional AND Activo = 1)", conexion, transaccion))
                    {
                        catalogo.Parameters.Add("@servicio", SqlDbType.Int).Value = servicio;
                        catalogo.Parameters.Add("@profesional", SqlDbType.Int).Value = profesional;
                        var minutos = catalogo.ExecuteScalar();
                        if (minutos == null) return ResultadoGuardado.CatalogoNoDisponible;
                        if (!conservaIntervalo && TimeSpan.FromMinutes((int)minutos) != fin - inicio)
                            return ResultadoGuardado.DuracionActualizada;
                    }
                    using (var verificar = new SqlCommand(@"SELECT COUNT(*) FROM dbo.CITA WITH (UPDLOCK, HOLDLOCK)
                        WHERE IdProfesional = @profesional AND Estado <> N'Cancelada'
                        AND FechaHoraInicio < @fin AND FechaHoraFin > @inicio
                        AND (@id IS NULL OR IdCita <> @id)", conexion, transaccion))
                    {
                        verificar.Parameters.Add("@profesional", SqlDbType.Int).Value = profesional;
                        verificar.Parameters.Add("@inicio", SqlDbType.DateTime2).Value = inicio;
                        verificar.Parameters.Add("@fin", SqlDbType.DateTime2).Value = fin;
                        verificar.Parameters.Add("@id", SqlDbType.Int).Value = idCita.HasValue ? (object)idCita.Value : DBNull.Value;
                        if (Convert.ToInt32(verificar.ExecuteScalar()) > 0) return ResultadoGuardado.HorarioOcupado;
                    }
                    string sql = idCita.HasValue
                        ? @"UPDATE dbo.CITA SET IdCliente=@cliente, IdProfesional=@profesional, IdServicio=@servicio,
                            FechaHoraInicio=@inicio, FechaHoraFin=@fin, Observacion=@nota WHERE IdCita=@id AND Estado=N'Programada'"
                        : @"INSERT INTO dbo.CITA (IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin, Estado, Observacion)
                            VALUES (@cliente, @profesional, @servicio, @inicio, @fin, N'Programada', @nota)";
                    using (var cmd = new SqlCommand(sql, conexion, transaccion))
                    {
                        cmd.Parameters.Add("@cliente", SqlDbType.Int).Value = cliente;
                        cmd.Parameters.Add("@profesional", SqlDbType.Int).Value = profesional;
                        cmd.Parameters.Add("@servicio", SqlDbType.Int).Value = servicio;
                        cmd.Parameters.Add("@inicio", SqlDbType.DateTime2).Value = inicio;
                        cmd.Parameters.Add("@fin", SqlDbType.DateTime2).Value = fin;
                        cmd.Parameters.Add("@nota", SqlDbType.NVarChar, 250).Value = nota.Length == 0 ? (object)DBNull.Value : nota;
                        if (idCita.HasValue) cmd.Parameters.Add("@id", SqlDbType.Int).Value = idCita.Value;
                        if (cmd.ExecuteNonQuery() != 1) return ResultadoGuardado.CitaNoEditable;
                    }
                    transaccion.Commit();
                    return ResultadoGuardado.Guardada;
                }
            }
        }

        private enum ResultadoGuardado { Guardada, HorarioOcupado, Bloqueo, CitaNoEditable, CatalogoNoDisponible, DuracionActualizada }

    }
}
