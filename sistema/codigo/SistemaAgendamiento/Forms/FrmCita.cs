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
        private DataRow citaOriginal;
        private int? profesionalOriginal;
        private int? servicioOriginal;
        private bool guardando;
        private readonly ComboBox clientes = new ComboBox(), profesionales = new ComboBox(), servicios = new ComboBox();
        private readonly DateTimePicker fecha = new DateTimePicker(), hora = new DateTimePicker();
        private readonly TextBox observacion = new EntradaConLimite();
        private readonly Label resumen = new Label();
        private readonly Color fondo = Estilo.Fondo, panel = Estilo.Elevado, oro = Estilo.Oro;

        public FrmCita(int? cita = null, DateTime? turno = null, int? profesional = null, int? cliente = null, int? servicio = null)
        {
            idCita = cita;
            Text = cita.HasValue ? "Editar cita" : "Nueva cita";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            ClientSize = new Size(560, 560);
            BackColor = fondo;
            ForeColor = Estilo.Texto;
            Font = new Font("Segoe UI", 10);
            var cabecera = new Estilo.Portada { Dock = DockStyle.Top, Height = 90 };
            cabecera.Controls.Add(new Label
            {
                Text = cita.HasValue ? "Editar reserva" : "Nueva reserva",
                ForeColor = Estilo.Texto, BackColor = Color.Transparent, Font = Estilo.Titulo(26),
                Bounds = new Rectangle(28, 18, 480, 52)
            });
            Controls.Add(cabecera);

            AgregarCampo("Cliente", clientes, 28, 108, 504);
            AgregarCampo("Profesional", profesionales, 28, 174, 504);
            AgregarCampo("Servicio", servicios, 28, 240, 504);
            AgregarCampo("Fecha", fecha, 28, 306, 286);
            AgregarCampo("Hora", hora, 334, 306, 198);
            AgregarCampo("Observaciones (opcional)", observacion, 28, 372, 504);
            Estilo.Campo(observacion);

            resumen.SetBounds(28, 434, 504, 47);
            resumen.ForeColor = oro;
            Controls.Add(resumen);

            guardar = new Button
            {
                Text = cita.HasValue ? "Guardar cambios" : "Confirmar cita",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Bounds = new Rectangle(326, 493, 206, 44)
            };
            Estilo.Boton(guardar, true);
            guardar.Click += async (s, e) => await Guardar();
            Controls.Add(guardar);
            var volver = new Button
            {
                Text = "Volver", Bounds = new Rectangle(28, 493, 116, 44),
                DialogResult = DialogResult.Cancel
            };
            Estilo.Boton(volver, false);
            Controls.Add(volver);
            CancelButton = volver;
            AcceptButton = guardar;
            foreach (var cb in new[] { clientes, profesionales, servicios })
            {
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
                cb.BackColor = panel; cb.ForeColor = Estilo.Texto;
                cb.FlatStyle = FlatStyle.Flat;
            }
            foreach (DateTimePicker selector in new[] { fecha, hora })
            {
                selector.CalendarMonthBackground = panel;
                selector.CalendarForeColor = Estilo.Texto;
                selector.CalendarTitleBackColor = fondo;
                selector.CalendarTitleForeColor = oro;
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
            Shown += async (s, e) => await CargarDatos(turno, profesional, cliente, servicio);
            FormClosing += (s, e) => { if (guardando) e.Cancel = true; };
        }

        private async Task CargarDatos(DateTime? turno, int? profesional, int? cliente, int? servicio)
        {
            try
            {
                if (idCita.HasValue)
                {
                    var datos = await ConexionBD.ConsultarAsync(
                        @"SELECT IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin, Observacion, Estado
                          FROM dbo.CITA WHERE IdCita = @id AND Estado IN (N'Programada', N'Llegó')",
                        new SqlParameter("@id", SqlDbType.Int) { Value = idCita.Value });
                    if (IsDisposed) return;
                    if (datos.Rows.Count == 0)
                    {
                        resumen.Text = "La cita ya no está programada. Actualiza la agenda.";
                        return;
                    }

                    citaOriginal = datos.Rows[0];
                    profesionalOriginal = (int)citaOriginal["IdProfesional"];
                    servicioOriginal = citaOriginal.IsNull("IdServicio") ? (int?)null : (int)citaOriginal["IdServicio"];
                }
                var listaClientes = ConexionBD.ConsultarAsync("SELECT IdCliente, Nombre + N' · ' + Telefono AS Nombre FROM dbo.CLIENTE ORDER BY Nombre");
                var listaProfesionales = ConexionBD.ConsultarAsync(
                    @"SELECT IdProfesional, Nombre + CASE WHEN Activo = 0 THEN N' (inactivo)' ELSE N'' END AS Nombre
                      FROM dbo.PROFESIONAL WHERE Activo = 1 OR IdProfesional = @original ORDER BY Nombre",
                    IdOpcional("@original", profesionalOriginal));
                var listaServicios = ConexionBD.ConsultarAsync(
                    @"SELECT IdServicio, Nombre + N' (' + CONVERT(NVARCHAR(12), DuracionMinutos) + N' min)' +
                             CASE WHEN Activo = 0 THEN N' · inactivo' ELSE N'' END AS Nombre, DuracionMinutos
                      FROM dbo.SERVICIO WHERE Activo = 1 OR IdServicio = @original ORDER BY Nombre",
                    IdOpcional("@original", servicioOriginal));
                await Task.WhenAll(listaClientes, listaProfesionales, listaServicios);
                if (IsDisposed) return;

                CargarLista(clientes, await listaClientes);
                CargarLista(profesionales, await listaProfesionales);
                CargarLista(servicios, await listaServicios);
                if (citaOriginal != null) MostrarCitaOriginal();
                else
                {
                    Seleccionar(clientes, cliente);
                    Seleccionar(profesionales, profesional);
                    Seleccionar(servicios, servicio);
                    if (turno.HasValue)
                    {
                        fecha.Value = turno.Value.Date;
                        hora.Value = turno.Value;
                    }
                }
                ActualizarResumen();
                guardar.Enabled = true;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al cargar datos de la cita: {0}", ex);
                if (!IsDisposed) resumen.Text = "No se pudieron cargar los datos. Comprueba la conexión y vuelve a abrir la cita.";
            }
        }

        private void AgregarCampo(string nombre, Control entrada, int x, int y, int ancho)
        {
            Controls.Add(new Label
            {
                Text = nombre, Bounds = new Rectangle(x, y, ancho, 23),
                ForeColor = Estilo.Secundario
            });
            entrada.AccessibleName = nombre;
            entrada.SetBounds(x, y + 24, ancho, 30);
            Controls.Add(entrada);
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

        private static SqlParameter IdOpcional(string nombre, int? id)
        {
            return new SqlParameter(nombre, SqlDbType.Int) { Value = (object)id ?? DBNull.Value };
        }

        private void MostrarCitaOriginal()
        {
            inicioOriginal = (DateTime)citaOriginal["FechaHoraInicio"];
            intervaloOriginal = (DateTime)citaOriginal["FechaHoraFin"] - inicioOriginal.Value;
            Seleccionar(clientes, citaOriginal["IdCliente"]);
            Seleccionar(profesionales, citaOriginal["IdProfesional"]);
            Seleccionar(servicios, citaOriginal["IdServicio"]);
            fecha.Value = inicioOriginal.Value.Date;
            hora.Value = inicioOriginal.Value;
            observacion.Text = Convert.ToString(citaOriginal["Observacion"]);
        }

        private DateTime Inicio() { return fecha.Value.Date.AddHours(hora.Value.Hour).AddMinutes(hora.Value.Minute); }
        private bool ConservaIntervalo(int? servicio)
        {
            return servicioOriginal == servicio && intervaloOriginal.HasValue;
        }

        private TimeSpan Duracion()
        {
            var fila = servicios.SelectedItem as DataRowView;
            if (fila == null) return citaOriginal != null && !servicioOriginal.HasValue
                ? intervaloOriginal.GetValueOrDefault() : TimeSpan.Zero;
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
            if (inicioOriginal.HasValue && inicio == inicioOriginal.Value.AddTicks(-(inicioOriginal.Value.Ticks % TimeSpan.TicksPerMinute)))
                inicio = inicioOriginal.Value;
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
            if (clientes.SelectedIndex < 0 || profesionales.SelectedIndex < 0 ||
                (servicios.SelectedIndex < 0 && (citaOriginal == null || servicioOriginal.HasValue)))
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
            var servicioSeleccionado = servicios.SelectedItem as DataRowView;
            int? servicio = servicioSeleccionado == null ? (int?)null : (int)servicioSeleccionado[0];
            if (!servicio.HasValue && (!mismoInicio || profesional != profesionalOriginal))
            {
                MessageBox.Show(this, "Selecciona un servicio activo para reprogramar esta cita.");
                return;
            }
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
                case ResultadoGuardado.FueraDeHorario:
                    MessageBox.Show(this, "El turno queda fuera del horario laboral o coincide con un bloqueo.");
                    return;
                case ResultadoGuardado.HorarioOcupado:
                    MessageBox.Show(this, "El profesional ya tiene una cita en ese horario. Selecciona otro turno.", "Horario ocupado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                case ResultadoGuardado.Bloqueo:
                    MessageBox.Show(this, "La agenda está ocupada. Vuelve a intentar el guardado.");
                    return;
                case ResultadoGuardado.CatalogoNoDisponible:
                    MessageBox.Show(this, "Para cambiar el turno, elige un profesional y un servicio activos. Puedes conservar las opciones inactivas en el horario original.");
                    return;
                case ResultadoGuardado.DuracionActualizada:
                    MessageBox.Show(this, "La duración del servicio cambió. Vuelve a abrir la cita para revisar el horario.");
                    return;
                case ResultadoGuardado.CitaNoEditable:
                    MessageBox.Show(this, "La cita cambió desde que la abriste. Cierra este formulario y vuelve a abrirla para revisar los cambios.");
                    return;
            }

            MessageBox.Show(this, "Cita guardada correctamente.", "Reserva confirmada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private ResultadoGuardado PersistirCita(int cliente, int profesional, int? servicio, DateTime inicio, DateTime fin, string nota, bool conservaIntervalo)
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
                    // Solo se conservan catálogos inactivos en el turno original.
                    bool mismoTurno = inicio == inicioOriginal && fin - inicio == intervaloOriginal
                        && profesional == profesionalOriginal && servicio == servicioOriginal;
                    using (var catalogo = new SqlCommand(@"SELECT COALESCE(s.DuracionMinutos, 0)
                        FROM dbo.PROFESIONAL AS p WITH (HOLDLOCK)
                        LEFT JOIN dbo.SERVICIO AS s WITH (HOLDLOCK) ON s.IdServicio = @servicio
                            AND (s.Activo = 1 OR s.IdServicio = @servicioOriginal)
                        WHERE p.IdProfesional = @profesional AND (p.Activo = 1 OR p.IdProfesional = @profesionalOriginal)
                            AND (@servicio IS NULL OR s.IdServicio IS NOT NULL)", conexion, transaccion))
                    {
                        catalogo.Parameters.Add(IdOpcional("@servicio", servicio));
                        catalogo.Parameters.Add("@profesional", SqlDbType.Int).Value = profesional;
                        catalogo.Parameters.Add(IdOpcional("@profesionalOriginal", mismoTurno ? profesionalOriginal : null));
                        catalogo.Parameters.Add(IdOpcional("@servicioOriginal", mismoTurno ? servicioOriginal : null));
                        var minutos = catalogo.ExecuteScalar();
                        if (minutos == null) return ResultadoGuardado.CatalogoNoDisponible;
                        if (!conservaIntervalo && TimeSpan.FromMinutes((int)minutos) != fin - inicio)
                            return ResultadoGuardado.DuracionActualizada;
                    }
                    if (!mismoTurno)
                    {
                        using (var horario = new SqlCommand(
                            "SELECT Habilitado FROM dbo.TurnoHabilitado(@profesional, @inicio, @fin)", conexion, transaccion))
                        {
                            horario.Parameters.Add("@profesional", SqlDbType.Int).Value = profesional;
                            horario.Parameters.Add("@inicio", SqlDbType.DateTime2).Value = inicio;
                            horario.Parameters.Add("@fin", SqlDbType.DateTime2).Value = fin;
                            if (horario.ExecuteScalar() == null) return ResultadoGuardado.FueraDeHorario;
                        }
                    }
                    using (var verificar = new SqlCommand(@"SELECT COUNT(*) FROM dbo.CITA WITH (UPDLOCK, HOLDLOCK)
                        WHERE IdProfesional = @profesional AND Estado NOT IN (N'Cancelada', N'Ausente')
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
                            FechaHoraInicio=@inicio, FechaHoraFin=@fin, Observacion=@nota
                            WHERE IdCita=@id AND Estado=@estadoOriginal
                            AND NOT EXISTS (
                                SELECT IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin,
                                       CONVERT(VARBINARY(500), Observacion), DATALENGTH(Observacion)
                                EXCEPT
                                SELECT @clienteOriginal, @profesionalOriginal, @servicioOriginal,
                                       @inicioOriginal, @finOriginal, CONVERT(VARBINARY(500), @notaOriginal),
                                       DATALENGTH(@notaOriginal))"
                        : @"INSERT INTO dbo.CITA (IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin, Estado, Observacion)
                            VALUES (@cliente, @profesional, @servicio, @inicio, @fin, N'Programada', @nota)";
                    using (var cmd = new SqlCommand(sql, conexion, transaccion))
                    {
                        cmd.Parameters.Add("@cliente", SqlDbType.Int).Value = cliente;
                        cmd.Parameters.Add("@profesional", SqlDbType.Int).Value = profesional;
                        cmd.Parameters.Add(IdOpcional("@servicio", servicio));
                        cmd.Parameters.Add("@inicio", SqlDbType.DateTime2).Value = inicio;
                        cmd.Parameters.Add("@fin", SqlDbType.DateTime2).Value = fin;
                        cmd.Parameters.Add("@nota", SqlDbType.NVarChar, 250).Value = nota.Length == 0 ? (object)DBNull.Value : nota;
                        if (idCita.HasValue)
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = idCita.Value;
                            cmd.Parameters.Add("@estadoOriginal", SqlDbType.NVarChar, 20).Value = citaOriginal["Estado"];
                            cmd.Parameters.Add("@clienteOriginal", SqlDbType.Int).Value = citaOriginal["IdCliente"];
                            cmd.Parameters.Add(IdOpcional("@profesionalOriginal", profesionalOriginal));
                            cmd.Parameters.Add(IdOpcional("@servicioOriginal", servicioOriginal));
                            cmd.Parameters.Add("@inicioOriginal", SqlDbType.DateTime2).Value = citaOriginal["FechaHoraInicio"];
                            cmd.Parameters.Add("@finOriginal", SqlDbType.DateTime2).Value = citaOriginal["FechaHoraFin"];
                            cmd.Parameters.Add("@notaOriginal", SqlDbType.NVarChar, 250).Value = citaOriginal["Observacion"];
                        }
                        if (cmd.ExecuteNonQuery() != 1) return ResultadoGuardado.CitaNoEditable;
                    }
                    transaccion.Commit();
                    return ResultadoGuardado.Guardada;
                }
            }
        }

        private enum ResultadoGuardado { Guardada, FueraDeHorario, HorarioOcupado, Bloqueo, CitaNoEditable, CatalogoNoDisponible, DuracionActualizada }

    }
}
