using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaAgendamiento.Datos;

namespace SistemaAgendamiento.Forms
{
    public partial class FrmMenu
    {
        private DataGridView GridDeDialogo(Rectangle bounds)
        {
            return new DataGridView
            {
                Bounds = bounds, BackgroundColor = Estilo.Superficie, GridColor = Estilo.Linea,
                EnableHeadersVisualStyles = false, BorderStyle = BorderStyle.None, ReadOnly = true,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowTemplate = { Height = 36 },
                ColumnHeadersDefaultCellStyle = { BackColor = Estilo.Elevado, ForeColor = Estilo.Oro },
                DefaultCellStyle = { BackColor = Estilo.Superficie, ForeColor = Estilo.Texto,
                    SelectionBackColor = Estilo.Seleccion, SelectionForeColor = Estilo.Texto }
            };
        }

        private async Task AbrirFicha()
        {
            var seleccionado = RegistroSeleccionado();
            if (seleccionado == null) return;
            int id = (int)seleccionado["IdCliente"];
            try
            {
                var ficha = await ConexionBD.ConsultarAsync(
                    "SELECT Nombre, Telefono, Email, Preferencias FROM dbo.CLIENTE WHERE IdCliente=@id",
                    Parametro("@id", SqlDbType.Int, id));
                var historial = await ConexionBD.ConsultarAsync(@"
                    SELECT TOP (50) c.FechaHoraInicio AS Fecha, p.Nombre AS Profesional,
                        s.Nombre AS Servicio, c.Estado, c.IdServicio, c.IdProfesional
                    FROM dbo.CITA c JOIN dbo.PROFESIONAL p ON p.IdProfesional = c.IdProfesional
                    LEFT JOIN dbo.SERVICIO s ON s.IdServicio = c.IdServicio
                    WHERE c.IdCliente = @id ORDER BY c.FechaHoraInicio DESC, c.IdCita DESC",
                    Parametro("@id", SqlDbType.Int, id));
                if (IsDisposed || moduloActual != "Clientes" || ficha.Rows.Count == 0) return;
                var perfil = ficha.Rows[0];
                using (var dialogo = CrearDialogo("Ficha de cliente", new Size(704, 550)))
                {
                    var nombre = new Label
                    {
                        Bounds = new Rectangle(24, 16, 656, 44), Text = (string)perfil["Nombre"],
                        ForeColor = Estilo.Oro, Font = Estilo.Titulo(23)
                    };
                    var datos = new Label
                    {
                        Bounds = new Rectangle(26, 60, 650, 56),
                        Text = perfil["Telefono"] + (perfil.IsNull("Email") ? "" : "   ·   " + perfil["Email"])
                    };
                    var favorito = historial.Rows.Cast<DataRow>()
                        .Where(f => (string)f["Estado"] == "Atendida" && !f.IsNull("Servicio"))
                        .GroupBy(f => (string)f["Servicio"]).OrderByDescending(g => g.Count()).FirstOrDefault();
                    datos.Text += "\r\n" + (favorito == null ? "Sin visitas atendidas con servicio" : "Servicio más frecuente · " + favorito.Key);
                    var preferencias = new EntradaConLimite
                    {
                        Text = Convert.ToString(perfil["Preferencias"]), MaxLength = 500, Multiline = true,
                        ScrollBars = ScrollBars.Vertical, AccessibleName = "Preferencias del cliente",
                        Bounds = new Rectangle(24, 150, 656, 67)
                    };
                    Estilo.Campo(preferencias);
                    var historialGrid = GridDeDialogo(new Rectangle(24, 275, 656, 198));
                    var guardar = Boton("Guardar preferencias", async (s, e) =>
                    {
                        var boton = (Button)s;
                        boton.Enabled = false;
                        preferencias.Enabled = false;
                        try
                        {
                            string textoNuevo = preferencias.Text.Trim();
                            object valor = textoNuevo.Length == 0 ? (object)DBNull.Value : textoNuevo;
                            int filas = await EjecutarAsync(@"UPDATE dbo.CLIENTE SET Preferencias=@valor WHERE IdCliente=@id
                                AND NOT EXISTS (SELECT CONVERT(varbinary(1000), Preferencias), DATALENGTH(Preferencias)
                                    EXCEPT SELECT CONVERT(varbinary(1000), @anterior), DATALENGTH(@anterior))",
                                new System.Data.SqlClient.SqlParameter("@valor", SqlDbType.NVarChar, 500) { Value = valor },
                                new System.Data.SqlClient.SqlParameter("@anterior", SqlDbType.NVarChar, 500) { Value = perfil["Preferencias"] },
                                Parametro("@id", SqlDbType.Int, id));
                            if (filas == 1) perfil["Preferencias"] = valor;
                            if (!dialogo.IsDisposed)
                                MessageBox.Show(dialogo, filas == 1 ? "Preferencias guardadas." : "La ficha cambió. Vuelve a abrirla.");
                        }
                        catch (Exception ex) { MostrarError("No se pudieron guardar las preferencias.", ex); }
                        finally
                        {
                            if (!dialogo.IsDisposed) { boton.Enabled = true; preferencias.Enabled = true; }
                        }
                    }, true);
                    guardar.SetBounds(24, 225, 205, 40);
                    var repetir = Boton("Repetir reserva", (s, e) =>
                    {
                        var fila = historialGrid.CurrentRow?.DataBoundItem as DataRowView;
                        if (fila == null) { MessageBox.Show(dialogo, "Selecciona una visita del historial."); return; }
                        int? servicio = fila.Row.IsNull("IdServicio") ? (int?)null : (int)fila["IdServicio"];
                        using (var nueva = new FrmCita(cliente: id, profesional: (int)fila["IdProfesional"], servicio: servicio))
                            if (nueva.ShowDialog(dialogo) == DialogResult.OK) dialogo.Close();
                    });
                    repetir.Location = new Point(24, 488);
                    dialogo.Controls.AddRange(new Control[]
                    {
                        nombre, datos, new Label { Bounds = new Rectangle(24, 125, 650, 22), Text = "Preferencias del cliente" },
                        preferencias, guardar, historialGrid, repetir
                    });
                    historialGrid.DataSource = historial;
                    historialGrid.Columns["IdServicio"].Visible = false;
                    historialGrid.Columns["IdProfesional"].Visible = false;
                    historialGrid.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dialogo.ShowDialog(this);
                }
            }
            catch (Exception ex) { MostrarError("No se pudo abrir la ficha del cliente.", ex); }
        }

        private static DateTimePicker Selector(Rectangle bounds, string formato, DateTime valor, bool soloHora = false)
        {
            return new DateTimePicker
            {
                Bounds = bounds, Format = DateTimePickerFormat.Custom, CustomFormat = formato, ShowUpDown = soloHora,
                Value = valor
            };
        }

        private async Task AbrirHorarios()
        {
            var seleccionado = RegistroSeleccionado();
            if (seleccionado == null) return;
            int id = (int)seleccionado["IdProfesional"];
            try
            {
                var semana = await ConexionBD.ConsultarAsync(
                    "SELECT Dia, Apertura, Cierre, DescansoInicio, DescansoFin FROM dbo.HORARIO_PROFESIONAL WHERE IdProfesional=@id",
                    Parametro("@id", SqlDbType.Int, id));
                if (IsDisposed || moduloActual != "Profesionales") return;
                using (var dialogo = CrearDialogo("Horarios y descansos · " + seleccionado["Nombre"], new Size(740, 535)))
                {
                    var hoy = DateTime.Today;
                    var dias = new ComboBox { Bounds = new Rectangle(24, 55, 145, 30), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Día de la semana" };
                    dias.Items.AddRange(new object[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
                    var jornada = new ComboBox { Bounds = new Rectangle(180, 55, 152, 30), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Tipo de jornada" };
                    jornada.Items.AddRange(new object[] { "Sin horario fijo", "Horario laboral", "Día libre" });
                    var apertura = Selector(new Rectangle(348, 55, 84, 30), "HH:mm", hoy.AddHours(9), true);
                    var cierre = Selector(new Rectangle(443, 55, 84, 30), "HH:mm", hoy.AddHours(19), true);
                    apertura.AccessibleName = "Hora de apertura";
                    cierre.AccessibleName = "Hora de cierre";

                    var pausa = new CheckBox
                    {
                        Text = "Descanso recurrente", Bounds = new Rectangle(25, 100, 178, 28)
                    };
                    var pausaInicio = Selector(new Rectangle(220, 101, 84, 28), "HH:mm", hoy.AddHours(13), true);
                    var pausaFin = Selector(new Rectangle(330, 101, 84, 28), "HH:mm", hoy.AddHours(14), true);
                    pausaInicio.AccessibleName = "Inicio del descanso, hora";
                    pausaFin.AccessibleName = "Fin del descanso, hora";
                    pausa.CheckedChanged += (s, e) => pausaInicio.Enabled = pausaFin.Enabled = pausa.Checked && jornada.SelectedIndex == 1;

                    dias.SelectedIndexChanged += (s, e) =>
                    {
                        var fila = semana.Rows.Cast<DataRow>().FirstOrDefault(f => (byte)f["Dia"] == dias.SelectedIndex);
                        jornada.SelectedIndex = fila == null ? 0 : fila.IsNull("Apertura") ? 2 : 1;
                        apertura.Value = hoy + (fila == null || fila.IsNull("Apertura") ? TimeSpan.FromHours(9) : (TimeSpan)fila["Apertura"]);
                        cierre.Value = hoy + (fila == null || fila.IsNull("Cierre") ? TimeSpan.FromHours(19) : (TimeSpan)fila["Cierre"]);
                        pausa.Checked = fila != null && !fila.IsNull("DescansoInicio");
                        pausaInicio.Value = hoy + (pausa.Checked ? (TimeSpan)fila["DescansoInicio"] : TimeSpan.FromHours(13));
                        pausaFin.Value = hoy + (pausa.Checked ? (TimeSpan)fila["DescansoFin"] : TimeSpan.FromHours(14));
                    };
                    jornada.SelectedIndexChanged += (s, e) =>
                    {
                        apertura.Enabled = cierre.Enabled = pausa.Enabled = jornada.SelectedIndex == 1;
                        pausaInicio.Enabled = pausaFin.Enabled = pausa.Enabled && pausa.Checked;
                    };
                    dias.SelectedIndex = 0;

                    var guardar = Boton("Guardar día", async (s, e) =>
                    {
                        int dia = dias.SelectedIndex, modo = jornada.SelectedIndex;
                        TimeSpan inicio = TimeSpan.FromMinutes((int)apertura.Value.TimeOfDay.TotalMinutes);
                        TimeSpan fin = TimeSpan.FromMinutes((int)cierre.Value.TimeOfDay.TotalMinutes);
                        if (modo == 1 && fin <= inicio) { MessageBox.Show(dialogo, "El cierre debe ser posterior a la apertura."); return; }
                        bool conDescanso = modo == 1 && pausa.Checked;
                        TimeSpan desdePausa = TimeSpan.FromMinutes((int)pausaInicio.Value.TimeOfDay.TotalMinutes);
                        TimeSpan hastaPausa = TimeSpan.FromMinutes((int)pausaFin.Value.TimeOfDay.TotalMinutes);
                        if (conDescanso && (desdePausa < inicio || hastaPausa > fin || hastaPausa <= desdePausa))
                        {
                            MessageBox.Show(dialogo, "El descanso debe estar dentro de la jornada y terminar después de empezar.");
                            return;
                        }
                        await OperacionHorario(dialogo, async () =>
                        {
                            await EjecutarAsync(@"SET XACT_ABORT ON;
                                BEGIN TRANSACTION;
                                IF @modo=0 DELETE dbo.HORARIO_PROFESIONAL WHERE IdProfesional=@id AND Dia=@dia;
                                ELSE
                                BEGIN
                                    UPDATE dbo.HORARIO_PROFESIONAL WITH (UPDLOCK, HOLDLOCK)
                                    SET Apertura=@inicio, Cierre=@fin, DescansoInicio=@desdePausa, DescansoFin=@hastaPausa WHERE IdProfesional=@id AND Dia=@dia;
                                    IF @@ROWCOUNT=0 INSERT dbo.HORARIO_PROFESIONAL (IdProfesional, Dia, Apertura, Cierre, DescansoInicio, DescansoFin)
                                    VALUES (@id,@dia,@inicio,@fin,@desdePausa,@hastaPausa);
                                END;
                                COMMIT;",
                                Parametro("@id", SqlDbType.Int, id), Parametro("@dia", SqlDbType.TinyInt, (byte)dia),
                                Parametro("@modo", SqlDbType.Int, modo),
                                Parametro("@inicio", SqlDbType.Time, modo == 1 ? (object)inicio : DBNull.Value),
                                Parametro("@fin", SqlDbType.Time, modo == 1 ? (object)fin : DBNull.Value),
                                Parametro("@desdePausa", SqlDbType.Time, conDescanso ? (object)desdePausa : DBNull.Value),
                                Parametro("@hastaPausa", SqlDbType.Time, conDescanso ? (object)hastaPausa : DBNull.Value));
                            semana = await ConexionBD.ConsultarAsync(
                                "SELECT Dia, Apertura, Cierre, DescansoInicio, DescansoFin FROM dbo.HORARIO_PROFESIONAL WHERE IdProfesional=@id",
                                Parametro("@id", SqlDbType.Int, id));
                            MessageBox.Show(dialogo, "Horario guardado. Las citas anteriores conservan su turno.");
                        });
                    }, true);
                    guardar.SetBounds(548, 49, 166, 40);

                    var bloqueos = GridDeDialogo(new Rectangle(24, 171, 690, 200));
                    async Task RecargarBloqueos()
                    {
                        bloqueos.DataSource = await ConexionBD.ConsultarAsync(@"SELECT IdBloqueo, Inicio, Fin, Motivo
                            FROM dbo.BLOQUEO_AGENDA WHERE IdProfesional=@id AND Fin >= @hoy ORDER BY Inicio",
                            Parametro("@id", SqlDbType.Int, id), Parametro("@hoy", SqlDbType.Date, hoy));
                        bloqueos.Columns["IdBloqueo"].Visible = false;
                        bloqueos.Columns["Inicio"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                        bloqueos.Columns["Fin"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    }
                    await RecargarBloqueos();
                    if (IsDisposed || moduloActual != "Profesionales") return;

                    var desde = Selector(new Rectangle(24, 406, 180, 30), "dd/MM/yyyy HH:mm", hoy.AddHours(13));
                    var hasta = Selector(new Rectangle(215, 406, 180, 30), "dd/MM/yyyy HH:mm", hoy.AddHours(14));
                    desde.AccessibleName = "Inicio del bloqueo";
                    hasta.AccessibleName = "Fin del bloqueo";
                    var motivo = new EntradaConLimite
                    {
                        Bounds = new Rectangle(407, 406, 306, 30), MaxLength = 100, AccessibleName = "Motivo del bloqueo"
                    };
                    Estilo.Campo(motivo);
                    var agregar = Boton("Bloquear horario", async (s, e) =>
                    {
                        DateTime inicio = desde.Value.AddTicks(-(desde.Value.Ticks % TimeSpan.TicksPerMinute));
                        DateTime fin = hasta.Value.AddTicks(-(hasta.Value.Ticks % TimeSpan.TicksPerMinute));
                        if (fin <= inicio || fin <= DateTime.Now || string.IsNullOrWhiteSpace(motivo.Text))
                        {
                            MessageBox.Show(dialogo, "Indica un motivo y un intervalo válido que aún no haya terminado.");
                            return;
                        }
                        await OperacionHorario(dialogo, async () =>
                        {
                            var afectadas = await IntentarBloquearAgendaAsync(id, inicio, fin, motivo.Text.Trim());
                            if (afectadas == null)
                            {
                                MessageBox.Show(dialogo, "La agenda está ocupada. Intenta guardar el bloqueo nuevamente.");
                                return;
                            }
                            if (afectadas.Rows.Count > 0)
                            {
                                using (var aviso = CrearDialogo("Bloqueo rechazado · citas vigentes", new Size(730, 360)))
                                {
                                    var lista = new DataGridView
                                    {
                                        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, DataSource = afectadas
                                    };
                                    aviso.Controls.Add(lista);
                                    aviso.Controls.Add(new Label
                                    {
                                        Dock = DockStyle.Top, Height = 42,
                                        Text = "El intervalo coincide con estas reservas. Elige otro horario para el bloqueo."
                                    });
                                    aviso.ShowDialog(dialogo);
                                }
                                return;
                            }
                            motivo.Clear();
                            await RecargarBloqueos();
                        });
                    }, true);
                    agregar.Location = new Point(24, 458);
                    var quitar = Boton("Quitar bloqueo", async (s, e) =>
                    {
                        var fila = bloqueos.CurrentRow?.DataBoundItem as DataRowView;
                        if (fila == null || MessageBox.Show(dialogo, "¿Quitar el bloqueo seleccionado?", "Horarios",
                            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        await OperacionHorario(dialogo, async () =>
                        {
                            await EjecutarAsync("DELETE dbo.BLOQUEO_AGENDA WHERE IdBloqueo=@bloqueo AND IdProfesional=@id",
                                Parametro("@id", SqlDbType.Int, id), Parametro("@bloqueo", SqlDbType.Int, fila["IdBloqueo"]));
                            await RecargarBloqueos();
                        });
                    });
                    quitar.Location = new Point(220, 458);
                    dialogo.Controls.AddRange(new Control[]
                    {
                        new Label { Bounds = new Rectangle(24, 22, 690, 24), Text = "Horario semanal · selecciona un día" },
                        dias, jornada, apertura, cierre, pausa, pausaInicio, pausaFin, guardar,
                        new Label { Bounds = new Rectangle(24, 138, 690, 25), Text = "Bloqueos por fecha · descansos, vacaciones o ausencias" },
                        bloqueos,
                        new Label { Bounds = new Rectangle(24, 380, 170, 24), Text = "Desde" },
                        new Label { Bounds = new Rectangle(215, 380, 170, 24), Text = "Hasta" },
                        new Label { Bounds = new Rectangle(407, 380, 170, 24), Text = "Motivo" },
                        desde, hasta, motivo, agregar, quitar
                    });
                    dialogo.ShowDialog(this);
                }
            }
            catch (Exception ex) { MostrarError("No se pudieron abrir los horarios.", ex); }
        }

        private static async Task<DataTable> IntentarBloquearAgendaAsync(int id, DateTime inicio, DateTime fin, string motivo)
        {
            using (var conexion = ConexionBD.ObtenerConexion())
            {
                await conexion.OpenAsync();
                using (var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var bloqueo = ConexionBD.CrearBloqueoAgenda(conexion, transaccion, id))
                        if (Convert.ToInt32(await bloqueo.ExecuteScalarAsync()) < 0) return null;

                    var afectadas = new DataTable();
                    using (var consultar = new SqlCommand(@"SELECT c.IdCita AS Cita, cl.Nombre AS Cliente,
                        c.FechaHoraInicio AS Inicio, c.FechaHoraFin AS Fin, c.Estado
                        FROM dbo.CITA c INNER JOIN dbo.CLIENTE cl ON cl.IdCliente = c.IdCliente
                        WHERE c.IdProfesional=@id AND c.Estado NOT IN (N'Cancelada', N'Ausente')
                            AND c.FechaHoraInicio < @fin AND c.FechaHoraFin > @inicio
                        ORDER BY c.FechaHoraInicio, c.IdCita", conexion, transaccion))
                    {
                        consultar.Parameters.AddRange(new[] { Parametro("@id", SqlDbType.Int, id),
                            Parametro("@inicio", SqlDbType.DateTime2, inicio), Parametro("@fin", SqlDbType.DateTime2, fin) });
                        using (var lector = await consultar.ExecuteReaderAsync())
                        {
                            for (int i = 0; i < lector.FieldCount; i++)
                                afectadas.Columns.Add(lector.GetName(i), lector.GetFieldType(i));
                            while (await lector.ReadAsync())
                            {
                                var valores = new object[lector.FieldCount];
                                lector.GetValues(valores);
                                afectadas.Rows.Add(valores);
                            }
                        }
                    }
                    if (afectadas.Rows.Count == 0)
                    {
                        using (var insertar = new SqlCommand(@"INSERT dbo.BLOQUEO_AGENDA
                            (IdProfesional, Inicio, Fin, Motivo) VALUES (@id,@inicio,@fin,@motivo)", conexion, transaccion))
                        {
                            insertar.Parameters.AddRange(new[] { Parametro("@id", SqlDbType.Int, id),
                                Parametro("@inicio", SqlDbType.DateTime2, inicio), Parametro("@fin", SqlDbType.DateTime2, fin),
                                Parametro("@motivo", SqlDbType.NVarChar, motivo) });
                            await insertar.ExecuteNonQueryAsync();
                        }
                    }
                    transaccion.Commit();
                    return afectadas;
                }
            }
        }

        private async Task OperacionHorario(Form dialogo, Func<Task> operacion)
        {
            dialogo.UseWaitCursor = true;
            var habilitados = dialogo.Controls.Cast<Control>().Where(control => control.Enabled).ToArray();
            foreach (Control control in habilitados) control.Enabled = false;
            FormClosingEventHandler cerrar = (s, e) => e.Cancel = true;
            dialogo.FormClosing += cerrar;
            try { await operacion(); }
            catch (Exception ex) { MostrarError("No se pudo guardar el horario.", ex); }
            finally
            {
                dialogo.FormClosing -= cerrar;
                foreach (Control control in habilitados) control.Enabled = true;
                dialogo.UseWaitCursor = false;
            }
        }
    }
}
