using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaAgendamiento.Datos;

namespace SistemaAgendamiento.Forms
{
    // Interfaz creada por código para mantener compatibilidad con .NET Framework 4.8.
    public partial class FrmMenu : Form
    {
        private readonly Color fondo = Estilo.Fondo;
        private readonly Color panel = Estilo.Superficie;
        private readonly Color dorado = Estilo.Oro;
        private readonly Color texto = Estilo.Texto;
        private readonly Color secundario = Estilo.Secundario;
        private const int LimiteNombre = 100, LimiteTelefono = 20, LimiteCorreo = 120, LimiteEspecialidad = 80;
        private static readonly Regex FormatoTelefono = new Regex(@"^\+?(?:[0-9]|\([0-9]+\))(?:[ .-]*(?:[0-9]|\([0-9]+\)))*$");
        private const string TelefonoSinSeparadoresSql = "REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(Telefono, N' ', N''), N'-', N''), N'.', N''), N'(', N''), N')', N'')";
        private const string CoincidenciaClienteSql = "UPPER(LTRIM(RTRIM(Nombre))) = UPPER(@nombre) AND " + TelefonoSinSeparadoresSql + " = @comparable";
        private Panel contenido;
        private FlowLayoutPanel navegacion;
        private Label titulo, subtitulo, estado;
        private string moduloActual = "Inicio";
        private DataGridView tabla;
        private TextBox buscarCliente;
        private DateTimePicker filtroFecha;
        private ComboBox filtroProfesional;
        private Label fechaAgenda;
        private MonthCalendar calendario;
        private FlowLayoutPanel tarjetasInicio;
        private FlowLayoutPanel accesosInicio;
        private Panel portadaInicio;
        private readonly Font fuenteEstado = new Font("Segoe UI", 9, FontStyle.Bold);
        private int versionConsulta;
        private bool cambiandoEstado;

        public FrmMenu()
        {
            Text = "BARBER & BEAUTY | Sistema de Agendamiento";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(990, 650);
            Size = new Size(1180, 740);
            BackColor = fondo;
            Font = new Font("Segoe UI", 10);
            ConstruirInterfaz();
            Shown += async (s, e) => await MostrarInicio();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) fuenteEstado.Dispose();
        }

        private Label Etiqueta(string valor, int tamano, Color color, bool negrita = false)
        {
            return new Label { Text = valor, ForeColor = color, Font = new Font("Segoe UI", tamano, negrita ? FontStyle.Bold : FontStyle.Regular), AutoSize = true, Margin = new Padding(0, 0, 0, 8) };
        }

        private Button Boton(string nombre, EventHandler accion, bool destacado = false)
        {
            var boton = new Button
            {
                Text = nombre, Height = 43, Width = 184, FlatStyle = FlatStyle.Flat,
                BackColor = destacado ? dorado : panel, ForeColor = destacado ? fondo : texto,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 10, 5)
            };
            Estilo.Boton(boton, destacado);
            boton.Click += accion;
            return boton;
        }

        private void ConstruirInterfaz()
        {
            var lateral = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = panel, Padding = new Padding(18, 24, 18, 15) };
            var marca = new Label { Text = "Barber & Beauty", UseMnemonic = false, Dock = DockStyle.Top, Height = 70, ForeColor = dorado, Font = Estilo.Titulo(16) };
            navegacion = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            AgregarNavegacion("Inicio", "Panel principal", async (s, e) => await MostrarInicio());
            AgregarNavegacion("Citas", "Agenda", async (s, e) => await MostrarModulo("Citas"));
            AgregarNavegacion("Clientes", "Clientes", async (s, e) => await MostrarModulo("Clientes"));
            AgregarNavegacion("Profesionales", "Profesionales", async (s, e) => await MostrarModulo("Profesionales"));
            AgregarNavegacion("Asesor", "Asesor de estilo", (s, e) => AbrirAsesor());
            AgregarNavegacion("Servicios", "Servicios", async (s, e) => await MostrarModulo("Servicios"));
            var salir = Boton("Salir", (s, e) => Close());
            salir.Dock = DockStyle.Bottom;
            navegacion.Resize += (s, e) =>
            {
                int ancho = Math.Max(1, navegacion.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
                foreach (Control boton in navegacion.Controls)
                {
                    boton.Width = ancho;
                    boton.Margin = new Padding(0, 5, 0, 5);
                }
            };
            lateral.Controls.Add(navegacion);
            lateral.Controls.Add(salir);
            lateral.Controls.Add(marca);

            var principal = new Panel { Dock = DockStyle.Fill, Padding = new Padding(26, 24, 26, 20) };
            var encabezado = new Panel { Dock = DockStyle.Top, Height = 100 };
            titulo = new Label { Dock = DockStyle.Top, Height = 54, ForeColor = texto, Font = Estilo.Titulo(30) };
            subtitulo = new Label { Dock = DockStyle.Top, Height = 28, ForeColor = secundario, Font = new Font("Segoe UI", 10) };
            encabezado.Controls.Add(subtitulo);
            encabezado.Controls.Add(titulo);
            estado = new Label { Dock = DockStyle.Bottom, Height = 32, ForeColor = secundario, Font = new Font("Segoe UI", 9) };
            contenido = new Panel { Dock = DockStyle.Fill };
            contenido.Resize += AjustarTarjetas;
            principal.Controls.Add(contenido);
            principal.Controls.Add(estado);
            principal.Controls.Add(encabezado);
            Controls.Add(principal);
            Controls.Add(lateral);
        }

        private void AgregarNavegacion(string modulo, string nombre, EventHandler accion)
        {
            var boton = Boton(nombre, accion);
            boton.Tag = modulo;
            boton.TextAlign = ContentAlignment.MiddleLeft;
            boton.Padding = new Padding(14, 0, 0, 0);
            boton.Margin = new Padding(0, 5, 0, 5);
            navegacion.Controls.Add(boton);
        }

        private void Encabezado(string nombre, string descripcion)
        {
            moduloActual = nombre;
            titulo.Text = nombre == "Inicio" ? "Panel principal" : nombre == "Citas" ? "Agenda" : nombre;
            foreach (Button boton in navegacion.Controls)
                Estilo.Boton(boton, Equals(boton.Tag, nombre));
            subtitulo.Text = descripcion;
            while (contenido.Controls.Count > 0) contenido.Controls[0].Dispose();
            tarjetasInicio = null;
            accesosInicio = null;
            resumenHoy = null;
            vistaAgenda = null;
            portadaInicio = null;
            tabla = null;
            calendario = null;
            buscarCliente = null;
            estado.Text = "Sistema de agendamiento  •  " + DateTime.Now.ToString("dd/MM/yyyy");
        }

        private Panel Tarjeta(string encabezado, out Label numero)
        {
            var tarjeta = new Estilo.Portada { Width = 235, Height = 130, Margin = new Padding(0, 0, 16, 16), Padding = new Padding(18) };
            var etiqueta = Etiqueta(encabezado, 11, secundario);
            etiqueta.Dock = DockStyle.Top;
            numero = Etiqueta("—", 25, dorado);
            numero.Font = Estilo.Titulo(25);
            numero.Dock = DockStyle.Bottom;
            tarjeta.Controls.Add(numero);
            tarjeta.Controls.Add(etiqueta);
            return tarjeta;
        }

        private async Task MostrarInicio()
        {
            Encabezado("Inicio", DateTime.Today.ToString("D"));
            var disposicion = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            portadaInicio = new Estilo.Portada { Height = 135, Margin = new Padding(0, 0, 0, 18) };
            var tituloPortada = new Label
            {
                Text = "Tu agenda, al día", Font = Estilo.Titulo(25), ForeColor = texto,
                BackColor = Color.Transparent, Bounds = new Rectangle(20, 14, 390, 50)
            };
            var nuevaCita = Boton("+ Nueva cita", async (s, e) =>
            {
                await MostrarModulo("Citas");
                if (!IsDisposed && moduloActual == "Citas") await AbrirCita();
            }, true);
            nuevaCita.Location = new Point(22, 74);
            portadaInicio.Controls.Add(tituloPortada);
            portadaInicio.Controls.Add(nuevaCita);
            disposicion.Controls.Add(portadaInicio);
            var tarjetas = new FlowLayoutPanel { AutoSize = false, WrapContents = true };
            tarjetasInicio = tarjetas;
            string[] nombres = { "Clientes registrados", "Profesionales activos", "Servicios activos", "Citas programadas" };
            var indicadores = new Label[nombres.Length];
            for (int i = 0; i < nombres.Length; i++)
                tarjetas.Controls.Add(Tarjeta(nombres[i], out indicadores[i]));
            disposicion.Controls.Add(tarjetas);
            var accesos = new FlowLayoutPanel { Height = 65 };
            accesosInicio = accesos;
            accesos.Controls.Add(Boton("Ver citas de hoy", async (s, e) => await MostrarModulo("Citas"), true));
            accesos.Controls.Add(Boton("Ver clientes", async (s, e) => await MostrarModulo("Clientes")));
            accesos.Controls.Add(Boton("Ver agenda", async (s, e) => await MostrarModulo("Citas")));
            disposicion.Controls.Add(accesos);
            resumenHoy = Etiqueta("Cargando la agenda de hoy…", 11, secundario);
            resumenHoy.Margin = new Padding(0, 8, 0, 0);
            disposicion.Controls.Add(resumenHoy);
            contenido.Controls.Add(disposicion);
            AjustarTarjetas(this, EventArgs.Empty);
            estado.Text = "Consultando indicadores…";
            try
            {
                var datos = await ConexionBD.ConsultarAsync(@"SELECT
                    (SELECT COUNT(*) FROM dbo.CLIENTE),
                    (SELECT COUNT(*) FROM dbo.PROFESIONAL WHERE Activo = 1),
                    (SELECT COUNT(*) FROM dbo.SERVICIO WHERE Activo = 1),
                    (SELECT COUNT(*) FROM dbo.CITA WHERE Estado = N'Programada')");
                if (IsDisposed || tarjetas != tarjetasInicio) return;
                for (int i = 0; i < indicadores.Length; i++)
                    indicadores[i].Text = Convert.ToString(datos.Rows[0][i]);
                await CargarResumenHoy(tarjetas);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al cargar indicadores: {0}", ex);
                if (!IsDisposed && tarjetas == tarjetasInicio)
                {
                    resumenHoy.Text = "No se pudo cargar la agenda de hoy.";
                    estado.Text = "Comprueba la conexión y actualiza el panel.";
                }
            }
        }

        private void AjustarTarjetas(object sender, EventArgs e)
        {
            if (moduloActual != "Inicio" || tarjetasInicio == null || tarjetasInicio.IsDisposed) return;
            int ancho = Math.Max(1, contenido.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 12);
            portadaInicio.Width = ancho;
            tarjetasInicio.Width = ancho;
            accesosInicio.Width = ancho;
            if (resumenHoy != null && !resumenHoy.IsDisposed) resumenHoy.MaximumSize = new Size(ancho, 0);
            int columnas = ancho >= 840 ? 4 : ancho >= 420 ? 2 : 1;
            int anchoTarjeta = Math.Max(1, ancho / columnas - 17);
            int altoTarjeta = columnas <= 2 ? 108 : 130;
            foreach (Control control in tarjetasInicio.Controls)
            {
                control.Width = anchoTarjeta;
                control.Height = altoTarjeta;
            }
            tarjetasInicio.Height = (int)Math.Ceiling(tarjetasInicio.Controls.Count / (double)columnas) * (altoTarjeta + 20);
        }

        private static FlowLayoutPanel BarraFlexible()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true, Margin = Padding.Empty
            };
        }

        private Button BotonBarra(string nombre, EventHandler accion, bool destacado = false)
        {
            var boton = Boton(nombre, accion, destacado);
            boton.Width = TextRenderer.MeasureText(nombre, boton.Font).Width + 26;
            return boton;
        }

        private void PrepararFiltrosAgenda(FlowLayoutPanel filtros)
        {
            filtros.Controls.Add(BotonBarra("◀ Anterior", (s, e) => CambiarDia(-1)));
            filtros.Controls.Add(BotonBarra("Hoy", (s, e) => filtroFecha.Value = DateTime.Today));
            filtros.Controls.Add(BotonBarra("Siguiente ▶", (s, e) => CambiarDia(1)));
            filtroFecha = new DateTimePicker
            {
                Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today,
                CalendarMonthBackground = panel, CalendarForeColor = texto, AccessibleName = "Fecha de la agenda"
            };
            filtroProfesional = new ComboBox
            {
                Width = 190, DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = panel, ForeColor = texto, FlatStyle = FlatStyle.Flat, AccessibleName = "Profesional de la agenda"
            };
            filtroProfesional.Items.Add(new OpcionProfesional(0, "Todos los profesionales"));
            filtroProfesional.SelectedIndex = 0;
            foreach (Control filtro in new Control[] { filtroFecha, filtroProfesional })
            {
                int espacio = Math.Max(0, 43 - filtro.Height);
                filtro.Margin = new Padding(0, 5 + espacio / 2, 10, 5 + espacio - espacio / 2);
                filtros.Controls.Add(filtro);
            }
            filtroFecha.ValueChanged += async (s, e) => await CargarTabla();
            filtroProfesional.SelectedIndexChanged += async (s, e) => await CargarTabla();
        }

        private void AgregarCalendario(TableLayoutPanel distribucion, FlowLayoutPanel barra, FlowLayoutPanel filtros)
        {
            var panelCalendario = new TableLayoutPanel
            {
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Anchor = AnchorStyles.Top | AnchorStyles.Left,
                BackColor = panel, Padding = new Padding(12), Margin = new Padding(12, 0, 0, 0),
                ColumnCount = 1, RowCount = 2
            };
            panelCalendario.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelCalendario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelCalendario.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var encabezado = Etiqueta("SELECCIONAR FECHA", 10, dorado, true);
            calendario = new MonthCalendar
            {
                MaxSelectionCount = 1, ShowTodayCircle = true, CalendarDimensions = new Size(1, 1), BackColor = panel,
                ForeColor = texto, TitleBackColor = fondo, TitleForeColor = dorado, SelectionStart = filtroFecha.Value.Date,
                AccessibleName = "Calendario de la agenda", Anchor = AnchorStyles.Top | AnchorStyles.Left, Margin = Padding.Empty
            };
            calendario.DateSelected += (s, e) => filtroFecha.Value = e.Start.Date;
            calendario.DateChanged += (s, e) => { if (filtroFecha.Value.Date != e.Start.Date) filtroFecha.Value = e.Start.Date; };
            panelCalendario.Controls.Add(encabezado, 0, 0);
            panelCalendario.Controls.Add(calendario, 0, 1);
            distribucion.Controls.Add(panelCalendario, 1, 3);
            distribucion.SetColumnSpan(barra, 2);
            distribucion.SetColumnSpan(filtros, 2);
            distribucion.SetColumnSpan(fechaAgenda, 2);

            void AjustarCalendario()
            {
                // En ventanas estrechas, el calendario comparte la cabecera y la tabla ocupa todo el ancho.
                bool agendaAncha = distribucion.ClientSize.Width >= 690 + panelCalendario.PreferredSize.Width + 12;
                int fila = agendaAncha ? 3 : 0;
                if (distribucion.GetRow(panelCalendario) == fila) return;
                distribucion.SuspendLayout();
                distribucion.SetCellPosition(panelCalendario, new TableLayoutPanelCellPosition(1, fila));
                distribucion.SetRowSpan(panelCalendario, agendaAncha ? 1 : 3);
                distribucion.SetColumnSpan(tabla.Parent, agendaAncha ? 1 : 2);
                foreach (Control control in new Control[] { barra, filtros, fechaAgenda })
                    distribucion.SetColumnSpan(control, agendaAncha ? 2 : 1);
                distribucion.ResumeLayout(true);
            }
            distribucion.Resize += (s, e) => AjustarCalendario();
            AjustarCalendario();
        }

        private async Task MostrarModulo(string modulo)
        {
            Encabezado(modulo, modulo == "Citas" ? "Agenda diaria: consulta, edita y administra tus reservas" : "Consulta y registra información del negocio");
            bool esAgenda = modulo == "Citas";
            var distribucion = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = esAgenda ? 2 : 1, RowCount = esAgenda ? 4 : 2 };
            distribucion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            if (esAgenda) distribucion.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            distribucion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var barra = BarraFlexible();
            FlowLayoutPanel filtros = null;
            distribucion.Controls.Add(barra, 0, 0);
            EventHandler actualizar = async (s, e) => await CargarTabla();
            barra.Controls.Add(BotonBarra("↻ Actualizar", actualizar));
            if (!esAgenda)
            {
                barra.Controls.Add(BotonBarra("+ Nuevo registro", async (s, e) => await NuevoRegistro(), true));
                barra.Controls.Add(BotonBarra("Editar registro", async (s, e) =>
                {
                    var registro = RegistroSeleccionado();
                    if (registro != null) await NuevoRegistro(registro);
                }));
                barra.Controls.Add(BotonBarra("Eliminar registro", async (s, e) =>
                {
                    var registro = RegistroSeleccionado();
                    if (registro != null) await EliminarRegistroAsync(modulo, registro);
                }));
                if (modulo == "Clientes")
                {
                    barra.Controls.Add(BotonBarra("Ficha e historial", async (s, e) => await AbrirFicha()));
                    AgregarBusqueda(barra);
                }
                else if (modulo == "Profesionales")
                    barra.Controls.Add(BotonBarra("Horarios y descansos", async (s, e) => await AbrirHorarios()));
                if (modulo != "Clientes") barra.Controls.Add(BotonBarra("Activar/desactivar", async (s, e) => await CambiarEstadoCatalogo()));
            }
            else
            {
                barra.Controls.Add(BotonBarra("+ Nueva cita", async (s, e) => await AbrirCita(), true));
                barra.Controls.Add(BotonBarra("Detalle de cita", async (s, e) =>
                {
                    if (vistaAgenda.Visible && vistaAgenda.Enabled) await AbrirDetalleVisual();
                    else if (RegistroSeleccionado() is DataRow cita) await AbrirDetalle(cita);
                }));
                barra.Controls.Add(BotonBarra("Calendario / Lista", (s, e) =>
                {
                    vistaAgenda.Visible = !vistaAgenda.Visible;
                    tabla.Visible = !vistaAgenda.Visible;
                }));
                filtros = BarraFlexible();
                PrepararFiltrosAgenda(filtros);
                fechaAgenda = Etiqueta("", 12, dorado, true);
                fechaAgenda.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                fechaAgenda.Margin = new Padding(0, 4, 0, 8);
                distribucion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                distribucion.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                distribucion.Controls.Add(filtros, 0, 1);
                distribucion.Controls.Add(fechaAgenda, 0, 2);
            }
            distribucion.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tabla = new DataGridView
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, BackgroundColor = panel, BorderStyle = BorderStyle.None,
                ScrollBars = ScrollBars.Both,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                RowHeadersVisible = false, EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 48, RowTemplate = { Height = 48 },
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                AllowUserToResizeRows = false, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                AlternatingRowsDefaultCellStyle = { BackColor = Estilo.Elevado, ForeColor = texto, SelectionBackColor = Estilo.Seleccion, SelectionForeColor = Color.White },
                GridColor = Estilo.Linea, ForeColor = texto, DefaultCellStyle = { Padding = new Padding(7, 0, 5, 0), BackColor = panel, ForeColor = texto, SelectionBackColor = Estilo.Seleccion, SelectionForeColor = Color.White },
                ColumnHeadersDefaultCellStyle = { Padding = new Padding(7, 0, 5, 0), BackColor = fondo, ForeColor = dorado, Font = new Font("Segoe UI", 10, FontStyle.Bold) }
            };
            tabla.CellFormatting += (s, e) =>
            {
                if (s != tabla || moduloActual != "Citas" || e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (tabla.Columns[e.ColumnIndex].Name != "Estado" || e.Value == null) return;
                string valor = Convert.ToString(e.Value);
                e.CellStyle.Font = fuenteEstado;
                e.CellStyle.ForeColor = valor == "Programada" ? Color.FromArgb(166, 214, 182) : valor == "Cancelada" ? Color.FromArgb(241, 169, 158) : dorado;
            };
            if (esAgenda)
            {
                var cuerpo = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
                vistaAgenda = CrearVistaAgenda();
                cuerpo.Controls.Add(tabla);
                cuerpo.Controls.Add(vistaAgenda);
                tabla.Visible = false;
                distribucion.Controls.Add(cuerpo, 0, 3);
                AgregarCalendario(distribucion, barra, filtros);
            }
            else distribucion.Controls.Add(tabla, 0, 1);
            contenido.Controls.Add(distribucion);
            if (esAgenda)
                await Task.WhenAll(CargarTabla(), CargarFiltroProfesionales(filtroProfesional));
            else
                await CargarTabla();
        }

        private void AgregarBusqueda(FlowLayoutPanel barra)
        {
            var grupo = new FlowLayoutPanel { Width = 302, Height = 49, WrapContents = false };
            var campo = new Panel { Width = 190, Height = 48, Margin = new Padding(0, 0, 6, 0) };
            var etiqueta = Etiqueta("Nombre o teléfono", 9, secundario);
            etiqueta.Location = new Point(0, 1);
            buscarCliente = new EntradaConLimite
            {
                Width = 184, MaxLength = LimiteNombre, BackColor = panel, ForeColor = texto,
                AccessibleName = "Buscar cliente por nombre o teléfono", Location = new Point(0, 20)
            };
            campo.Controls.Add(etiqueta);
            campo.Controls.Add(buscarCliente);
            buscarCliente.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await CargarTabla();
            };
            var buscar = Boton("Buscar", async (s, e) => await CargarTabla());
            buscar.Width = 96;
            grupo.Controls.Add(campo);
            grupo.Controls.Add(buscar);
            barra.Controls.Add(grupo);
        }

        private async Task CargarFiltroProfesionales(ComboBox filtro)
        {
            try
            {
                var datos = await ConexionBD.ConsultarAsync("SELECT IdProfesional, Nombre FROM dbo.PROFESIONAL ORDER BY Nombre");
                if (filtro.IsDisposed) return;
                foreach (DataRow fila in datos.Rows)
                    filtro.Items.Add(new OpcionProfesional((int)fila["IdProfesional"], (string)fila["Nombre"]));
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al cargar el filtro de profesionales: {0}", ex);
                if (!filtro.IsDisposed) estado.Text = "No se pudo cargar el filtro de profesionales.";
            }
        }

        private async Task CargarTabla()
        {
            var destino = tabla;
            if (destino == null) return;
            int version = ++versionConsulta;
            bool esAgenda = moduloActual == "Citas", sonClientes = moduloActual == "Clientes";
            string termino = sonClientes ? buscarCliente.Text.Trim() : "";
            DateTime dia = esAgenda ? filtroFecha.Value.Date : DateTime.MinValue;
            string consulta;
            switch (moduloActual)
            {
                case "Clientes":
                    consulta = @"SELECT IdCliente, Nombre, Telefono, Email FROM dbo.CLIENTE
                        WHERE @termino = N'' OR CHARINDEX(@termino, Nombre) > 0
                           OR (@telefono <> N'' AND CHARINDEX(@telefono, " + TelefonoSinSeparadoresSql + @") > 0)
                        ORDER BY Nombre, IdCliente";
                    break;
                case "Profesionales": consulta = "SELECT IdProfesional, Nombre, Especialidad, Activo FROM dbo.PROFESIONAL ORDER BY Nombre"; break;
                case "Servicios": consulta = "SELECT IdServicio, Nombre, DuracionMinutos, Precio, Activo FROM dbo.SERVICIO ORDER BY Nombre"; break;
                case "Citas":
                    consulta = @"SELECT c.IdCita, CONVERT(varchar(5), c.FechaHoraInicio, 108) AS Inicio,
                        CONVERT(varchar(5), c.FechaHoraFin, 108) AS Fin, c.Estado,
                        cl.Nombre AS Cliente, p.Nombre AS Profesional, sv.Nombre AS Servicio, c.Observacion,
                        cl.Telefono, c.IdProfesional, c.FechaHoraInicio, c.FechaHoraFin, c.IdCliente, c.IdServicio
                        FROM dbo.CITA c INNER JOIN dbo.CLIENTE cl ON cl.IdCliente = c.IdCliente
                        INNER JOIN dbo.PROFESIONAL p ON p.IdProfesional = c.IdProfesional
                        LEFT JOIN dbo.SERVICIO sv ON sv.IdServicio = c.IdServicio
                        WHERE c.FechaHoraInicio < DATEADD(day, 1, @dia) AND c.FechaHoraFin > @dia
                        AND (@profesional = 0 OR c.IdProfesional = @profesional)
                        ORDER BY c.FechaHoraInicio"; break;
                default: return;
            }
            estado.Text = "Consultando datos…";
            if (esAgenda)
            {
                vistaAgenda.Enabled = false;
                vistaAgenda.Columns.Clear();
            }
            try
            {
                SqlParameter[] parametros;
                if (esAgenda)
                    parametros = new[]
                    {
                        new SqlParameter("@dia", SqlDbType.Date) { Value = dia },
                        new SqlParameter("@profesional", SqlDbType.Int) { Value = ((OpcionProfesional)filtroProfesional.SelectedItem).Id }
                    };
                else if (sonClientes)
                {
                    string telefono = Regex.IsMatch(termino, @"^[+0-9 .()-]+$") ? DigitosTelefono(termino) : "";
                    parametros = new[]
                    {
                        new SqlParameter("@termino", SqlDbType.NVarChar, LimiteNombre) { Value = termino },
                        new SqlParameter("@telefono", SqlDbType.NVarChar, LimiteNombre) { Value = telefono }
                    };
                }
                else parametros = new SqlParameter[0];
                var datos = await ConexionBD.ConsultarAsync(consulta, parametros);
                if (IsDisposed || destino != tabla || version != versionConsulta) return;
                destino.DataSource = datos;
                ConfigurarColumnas();
                if (esAgenda)
                {
                    if (calendario.SelectionStart.Date != dia) calendario.SetDate(dia);
                    fechaAgenda.Text = dia.ToString("D");
                    int profesional = ((OpcionProfesional)filtroProfesional.SelectedItem).Id;
                    await CargarVistaAgenda(dia, profesional, datos, version);
                    if (IsDisposed || destino != tabla || version != versionConsulta) return;
                }
                if (esAgenda) vistaAgenda.Enabled = true;
                estado.Text = datos.Rows.Count + (esAgenda ? " cita(s) para la fecha seleccionada." : " registro(s) encontrados.");
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al consultar listado: {0}", ex);
                if (IsDisposed || destino != tabla || version != versionConsulta) return;
                destino.DataSource = null;
                if (esAgenda) vistaAgenda.Columns.Clear();
                estado.Text = "No se pudieron consultar los datos. Comprueba la conexión con SQL Server.";
            }
        }

        private void CambiarDia(int dias)
        {
            if (filtroFecha == null) return;
            filtroFecha.Value = filtroFecha.Value.AddDays(dias);
        }

        private void ConfigurarColumnas()
        {
            if (tabla == null) return;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                columna.MinimumWidth = 75;
                columna.Width = 150;
                columna.SortMode = DataGridViewColumnSortMode.Automatic;
            }
            if (moduloActual == "Citas")
            {
                foreach (string campo in new[] { "Telefono", "IdProfesional", "FechaHoraInicio", "FechaHoraFin", "IdCliente", "IdServicio" })
                    tabla.Columns[campo].Visible = false;
                AjustarColumna("IdCita", "Nº", 44);
                AjustarColumna("Inicio", "Inicio", 59);
                AjustarColumna("Fin", "Fin", 59);
                AjustarColumna("Estado", "Estado", 93);
                AjustarColumna("Cliente", "Cliente", 96, 1);
                AjustarColumna("Profesional", "Profesional", 100, 1);
                AjustarColumna("Servicio", "Servicio", 92, 1);
                AjustarColumna("Observacion", "Observaciones", 115, 1.35f);
            }
            else
            {
                AjustarColumna("IdCliente", "Nº", 50);
                AjustarColumna("IdProfesional", "Nº", 50);
                AjustarColumna("IdServicio", "Nº", 50);
                AjustarColumna("Nombre", "Nombre", 140, 1.25f);
                AjustarColumna("Telefono", "Teléfono", 115);
                AjustarColumna("Email", "Correo", 150, 1);
                AjustarColumna("Especialidad", "Especialidad", 140, 1);
                AjustarColumna("DuracionMinutos", "Duración (min)", 110);
                AjustarColumna("Precio", "Precio", 90);
                AjustarColumna("Activo", "Activo", 70);
            }
        }

        private void AjustarColumna(string nombre, string tituloColumna, int anchoMinimo, float peso = 0)
        {
            if (!tabla.Columns.Contains(nombre)) return;
            var columna = tabla.Columns[nombre];
            columna.HeaderText = tituloColumna;
            columna.MinimumWidth = Math.Max(anchoMinimo, TextRenderer.MeasureText(tituloColumna, tabla.ColumnHeadersDefaultCellStyle.Font).Width + 24);
            if (peso > 0)
            {
                columna.FillWeight = peso;
                columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            else columna.Width = columna.MinimumWidth;
        }

        private DataRow RegistroSeleccionado()
        {
            if (tabla != null && tabla.SelectedRows.Count == 1 &&
                tabla.SelectedRows[0].DataBoundItem is DataRowView fila) return fila.Row;
            MessageBox.Show(this, "Selecciona un registro en el listado.");
            return null;
        }

        private bool eliminandoRegistro;

        private async Task EliminarRegistroAsync(string modulo, DataRow registro)
        {
            if (eliminandoRegistro) return;
            eliminandoRegistro = true;
            try
            {
                string nombre = modulo == "Citas" ? "la cita seleccionada" : Convert.ToString(registro["Nombre"]);
                if (MessageBox.Show(this, "¿Eliminar definitivamente " + nombre + "? Esta acción no se puede deshacer.",
                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                int filas = await BorrarRegistroAsync(modulo, registro);
                if (IsDisposed) return;
                if (filas == 0)
                    MessageBox.Show(this, "El registro cambió o ya fue eliminado. Actualiza el listado y vuelve a seleccionarlo.");
                if (moduloActual == modulo) await CargarTabla();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "El registro tiene citas, horarios, bloqueos u otros datos relacionados. No se eliminó ningún dato.");
            }
            catch (Exception ex) { MostrarError("No se pudo eliminar el registro. Comprueba la conexión.", ex); }
            finally { eliminandoRegistro = false; }
        }

        private static Task<int> BorrarRegistroAsync(string modulo, DataRow fila)
        {
            switch (modulo)
            {
                case "Clientes":
                    return EjecutarAsync(@"DELETE dbo.CLIENTE WHERE IdCliente=@id AND NOT EXISTS (
                            SELECT Nombre, Telefono, Email EXCEPT SELECT @nombre, @telefono, @email)",
                        Parametro("@id", SqlDbType.Int, fila["IdCliente"]), Parametro("@nombre", SqlDbType.NVarChar, fila["Nombre"]),
                        Parametro("@telefono", SqlDbType.NVarChar, fila["Telefono"]), Parametro("@email", SqlDbType.NVarChar, fila["Email"]));
                case "Profesionales":
                    return EjecutarAsync(@"DELETE dbo.PROFESIONAL WHERE IdProfesional=@id AND NOT EXISTS (
                            SELECT Nombre, Especialidad, Activo EXCEPT SELECT @nombre, @especialidad, @activo)",
                        Parametro("@id", SqlDbType.Int, fila["IdProfesional"]), Parametro("@nombre", SqlDbType.NVarChar, fila["Nombre"]),
                        Parametro("@especialidad", SqlDbType.NVarChar, fila["Especialidad"]), Parametro("@activo", SqlDbType.Bit, fila["Activo"]));
                case "Servicios":
                    return EjecutarAsync(@"DELETE dbo.SERVICIO WHERE IdServicio=@id AND NOT EXISTS (
                            SELECT Nombre, DuracionMinutos, Precio, Activo EXCEPT SELECT @nombre, @duracion, @precio, @activo)",
                        Parametro("@id", SqlDbType.Int, fila["IdServicio"]), Parametro("@nombre", SqlDbType.NVarChar, fila["Nombre"]),
                        Parametro("@duracion", SqlDbType.Int, fila["DuracionMinutos"]), Parametro("@precio", SqlDbType.Decimal, fila["Precio"]),
                        Parametro("@activo", SqlDbType.Bit, fila["Activo"]));
                case "Citas":
                    return EjecutarAsync(@"DELETE dbo.CITA WHERE IdCita=@id AND Estado=@estado AND NOT EXISTS (
                            SELECT IdCliente, IdProfesional, IdServicio, FechaHoraInicio, FechaHoraFin,
                                CONVERT(VARBINARY(500), Observacion), DATALENGTH(Observacion)
                            EXCEPT SELECT @cliente, @profesional, @servicio, @inicio, @fin,
                                CONVERT(VARBINARY(500), @nota), DATALENGTH(@nota))",
                        Parametro("@id", SqlDbType.Int, fila["IdCita"]), Parametro("@estado", SqlDbType.NVarChar, fila["Estado"]),
                        Parametro("@cliente", SqlDbType.Int, fila["IdCliente"]), Parametro("@profesional", SqlDbType.Int, fila["IdProfesional"]),
                        Parametro("@servicio", SqlDbType.Int, fila["IdServicio"]), Parametro("@inicio", SqlDbType.DateTime2, fila["FechaHoraInicio"]),
                        Parametro("@fin", SqlDbType.DateTime2, fila["FechaHoraFin"]), Parametro("@nota", SqlDbType.NVarChar, fila["Observacion"]));
                default:
                    throw new ArgumentOutOfRangeException(nameof(modulo));
            }
        }

        private async Task NuevoRegistro(DataRow original = null)
        {
            string modulo = moduloActual;
            string[] campos, columnas;
            int[] limites;
            switch (modulo)
            {
                case "Clientes":
                    campos = new[] { "Nombre", "Teléfono", "Email (opcional)" };
                    columnas = new[] { "Nombre", "Telefono", "Email" };
                    limites = new[] { LimiteNombre, LimiteTelefono, LimiteCorreo };
                    break;
                case "Profesionales":
                    campos = new[] { "Nombre", "Especialidad" };
                    columnas = new[] { "Nombre", "Especialidad" };
                    limites = new[] { LimiteNombre, LimiteEspecialidad };
                    break;
                case "Servicios":
                    campos = new[] { "Nombre", "Duración (minutos)", "Precio" };
                    columnas = new[] { "Nombre", "DuracionMinutos", "Precio" };
                    limites = new[] { LimiteNombre, 10, 14 };
                    break;
                default: return;
            }

            using (var dialogo = new Form())
            {
                dialogo.Text = (original == null ? "Nuevo registro" : "Editar registro") + " · " + modulo;
                dialogo.ClientSize = new Size(470, 157 + campos.Length * 62);
                dialogo.MinimumSize = dialogo.Size;
                dialogo.MaximumSize = dialogo.Size;
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.BackColor = fondo;
                dialogo.ForeColor = texto;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.Font = Font;
                dialogo.MaximizeBox = false;
                dialogo.MinimizeBox = false;
                dialogo.Controls.Add(new Label
                {
                    Text = dialogo.Text, ForeColor = dorado, Font = Estilo.Titulo(19),
                    Bounds = new Rectangle(26, 18, 420, 42)
                });
                var entradas = new List<TextBox>();
                for (int i = 0; i < campos.Length; i++)
                {
                    var etiqueta = new Label { Text = campos[i], Location = new Point(26, 73 + i * 62), AutoSize = true, ForeColor = texto };
                    var entrada = new EntradaConLimite { Location = new Point(26, 97 + i * 62), Width = 405, MaxLength = limites[i] };
                    Estilo.Campo(entrada);
                    entrada.AccessibleName = campos[i];
                    if (original != null) entrada.Text = Convert.ToString(original[columnas[i]]);
                    entradas.Add(entrada);
                    dialogo.Controls.Add(etiqueta);
                    dialogo.Controls.Add(entrada);
                }
                var guardar = Boton("Guardar registro", (s, e) => { }, true);
                guardar.Location = new Point(26, 86 + campos.Length * 62);
                bool guardando = false;
                dialogo.FormClosing += (s, e) => { if (guardando) e.Cancel = true; };
                guardar.Click += async (s, e) =>
                {
                    if (guardando) return;
                    guardando = true;
                    guardar.Enabled = false;
                    guardar.Text = "Guardando…";
                    foreach (var entrada in entradas) entrada.Enabled = false;
                    bool guardado;
                    try { guardado = original == null ? await GuardarRegistro(entradas) : await GuardarCatalogo(entradas, modulo, original); }
                    finally
                    {
                        guardando = false;
                        guardar.Enabled = true;
                        guardar.Text = "Guardar registro";
                        foreach (var entrada in entradas) entrada.Enabled = true;
                    }
                    if (guardado) dialogo.DialogResult = DialogResult.OK;
                };
                var volver = Boton("Volver", (s, e) => dialogo.DialogResult = DialogResult.Cancel);
                volver.Bounds = new Rectangle(220, guardar.Top, 100, guardar.Height);
                dialogo.Controls.Add(volver);
                dialogo.Controls.Add(guardar);
                dialogo.CancelButton = volver;
                dialogo.AcceptButton = guardar;
                if (dialogo.ShowDialog(this) == DialogResult.OK) await CargarTabla();
            }
        }

        private Task<bool> GuardarRegistro(List<TextBox> campos)
        {
            return GuardarCatalogo(campos, moduloActual, null);
        }

        private static string DigitosTelefono(string numero) { return Regex.Replace(numero, "[^0-9]", ""); }

        private static string TelefonoComparable(string numero)
        {
            return (numero.StartsWith("+", StringComparison.Ordinal) ? "+" : "") + DigitosTelefono(numero);
        }

        private async Task<bool> GuardarCatalogo(List<TextBox> campos, string modulo, DataRow original)
        {
            bool editar = original != null;
            string nombre = campos[0].Text.Trim();
            if (nombre.Length == 0 || nombre.Length > LimiteNombre)
            {
                MessageBox.Show("El nombre es obligatorio y admite hasta 100 caracteres.");
                return false;
            }

            try
            {
                using (var conexion = ConexionBD.ObtenerConexion())
                using (var cmd = conexion.CreateCommand())
                {
                    cmd.Parameters.Add("@nombre", SqlDbType.NVarChar, LimiteNombre).Value = nombre;
                    if (editar) cmd.Parameters.Add("@nombreOriginal", SqlDbType.NVarChar, LimiteNombre).Value = original["Nombre"];
                    switch (modulo)
                    {
                        case "Clientes":
                            string telefono = campos[1].Text.Trim(), email = campos[2].Text.Trim();
                            string digitos = DigitosTelefono(telefono);
                            if (telefono.Length > LimiteTelefono || digitos.Length < 6 || digitos.Length > 15 || !FormatoTelefono.IsMatch(telefono))
                            {
                                MessageBox.Show("Introduce un teléfono de 6 a 15 dígitos (máximo 20 caracteres con prefijo y separadores).");
                                return false;
                            }
                            if (email.Length > LimiteCorreo || (email.Length > 0 && !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$")))
                            {
                                MessageBox.Show("Introduce un email válido de hasta 120 caracteres.");
                                return false;
                            }
                            if (editar)
                            {
                                const string FichaOriginal = @"IdCliente = @id AND Nombre = @nombreOriginal AND Telefono = @telefonoOriginal
                                    AND (Email = @emailOriginal OR (Email IS NULL AND @emailOriginal IS NULL))";
                                cmd.Parameters.Add("@id", SqlDbType.Int).Value = original["IdCliente"];
                                cmd.Parameters.Add("@telefonoOriginal", SqlDbType.NVarChar, LimiteTelefono).Value = original["Telefono"];
                                cmd.Parameters.Add("@emailOriginal", SqlDbType.NVarChar, LimiteCorreo).Value = original["Email"];
                                cmd.CommandText = @"UPDATE dbo.CLIENTE SET Nombre = @nombre, Telefono = @telefono, Email = @email
                                    WHERE " + FichaOriginal + @"
                                      AND (@identidadSinCambios = 1 OR @confirmado = 1 OR NOT EXISTS (
                                        SELECT 1 FROM dbo.CLIENTE WITH (UPDLOCK, HOLDLOCK) WHERE IdCliente <> @id AND " + CoincidenciaClienteSql + @"));
                                    DECLARE @filas int = @@ROWCOUNT;
                                    SELECT CASE WHEN @filas = 1 THEN 1
                                        WHEN EXISTS (SELECT 1 FROM dbo.CLIENTE WHERE " + FichaOriginal + @") THEN 0 ELSE -1 END;";
                                cmd.Parameters.Add("@identidadSinCambios", SqlDbType.Bit).Value =
                                    string.Equals(nombre, (string)original["Nombre"], StringComparison.OrdinalIgnoreCase) &&
                                    TelefonoComparable(telefono) == TelefonoComparable((string)original["Telefono"]);
                            }
                            else
                            {
                                // La comprobación y el alta comparten sentencia para serializar coincidencias simultáneas.
                                cmd.CommandText = @"INSERT INTO dbo.CLIENTE (Nombre, Telefono, Email)
                                    SELECT @nombre, @telefono, @email
                                    WHERE @confirmado = 1 OR NOT EXISTS (
                                        SELECT 1 FROM dbo.CLIENTE WITH (UPDLOCK, HOLDLOCK) WHERE " + CoincidenciaClienteSql + ")";
                            }
                            cmd.Parameters.Add("@telefono", SqlDbType.NVarChar, LimiteTelefono).Value = telefono;
                            cmd.Parameters.Add("@comparable", SqlDbType.NVarChar, LimiteTelefono).Value = TelefonoComparable(telefono);
                            cmd.Parameters.Add("@email", SqlDbType.NVarChar, LimiteCorreo).Value = email.Length == 0 ? (object)DBNull.Value : email;
                            cmd.Parameters.Add("@confirmado", SqlDbType.Bit).Value = false;
                            break;
                        case "Profesionales":
                            string especialidad = campos[1].Text.Trim();
                            if (especialidad.Length == 0 || especialidad.Length > LimiteEspecialidad)
                            {
                                MessageBox.Show("La especialidad es obligatoria (máximo 80 caracteres).");
                                return false;
                            }
                            if (editar)
                            {
                                cmd.CommandText = @"UPDATE dbo.PROFESIONAL SET Nombre = @nombre, Especialidad = @especialidad
                                    WHERE IdProfesional = @id AND Nombre = @nombreOriginal AND Especialidad = @especialidadOriginal";
                                cmd.Parameters.Add("@id", SqlDbType.Int).Value = original["IdProfesional"];
                                cmd.Parameters.Add("@especialidadOriginal", SqlDbType.NVarChar, LimiteEspecialidad).Value = original["Especialidad"];
                            }
                            else cmd.CommandText = "INSERT INTO dbo.PROFESIONAL (Nombre, Especialidad) VALUES (@nombre, @especialidad)";
                            cmd.Parameters.Add("@especialidad", SqlDbType.NVarChar, LimiteEspecialidad).Value = especialidad;
                            break;
                        case "Servicios":
                            int duracion;
                            decimal precio;
                            if (!int.TryParse(campos[1].Text, out duracion) || duracion <= 0 ||
                                !decimal.TryParse(campos[2].Text, out precio) || precio < 0 ||
                                precio > 99999999.99m || decimal.Round(precio, 2) != precio)
                            {
                                MessageBox.Show("Introduce una duración entera positiva y un precio no negativo con hasta dos decimales.");
                                return false;
                            }
                            if (editar)
                            {
                                cmd.CommandText = @"UPDATE dbo.SERVICIO SET Nombre = @nombre, DuracionMinutos = @duracion, Precio = @precio
                                    WHERE IdServicio = @id AND Nombre = @nombreOriginal AND DuracionMinutos = @duracionOriginal AND Precio = @precioOriginal";
                                cmd.Parameters.Add("@id", SqlDbType.Int).Value = original["IdServicio"];
                                cmd.Parameters.Add("@duracionOriginal", SqlDbType.Int).Value = original["DuracionMinutos"];
                                AgregarPrecio(cmd, "@precioOriginal", (decimal)original["Precio"]);
                            }
                            else cmd.CommandText = "INSERT INTO dbo.SERVICIO (Nombre, DuracionMinutos, Precio) VALUES (@nombre, @duracion, @precio)";
                            cmd.Parameters.Add("@duracion", SqlDbType.Int).Value = duracion;
                            AgregarPrecio(cmd, "@precio", precio);
                            break;
                        default: return false;
                    }

                    await conexion.OpenAsync();
                    bool devuelveEstado = editar && modulo == "Clientes";
                    int filas = devuelveEstado ? (int)await cmd.ExecuteScalarAsync() : await cmd.ExecuteNonQueryAsync();
                    if (filas == 0 && cmd.Parameters.Contains("@confirmado"))
                    {
                        if (MessageBox.Show(Form.ActiveForm ?? this,
                            "Ya existe otra ficha con este nombre y teléfono. ¿Quieres continuar?",
                            "Posible cliente duplicado", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2) != DialogResult.Yes) return false;

                        cmd.Parameters["@confirmado"].Value = true;
                        filas = devuelveEstado ? (int)await cmd.ExecuteScalarAsync() : await cmd.ExecuteNonQueryAsync();
                    }
                    if (filas != 1)
                    {
                        MessageBox.Show(editar
                            ? "El registro cambió o ya no está disponible. Actualiza el listado antes de editarlo."
                            : "No se pudo confirmar el guardado del registro.");
                        return false;
                    }
                }
                MessageBox.Show(editar ? "Cambios guardados correctamente." : "Registro guardado correctamente.", "Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al guardar registro: {0}", ex);
                MessageBox.Show("No se pudo guardar el registro. Comprueba la conexión e inténtalo nuevamente.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static void AgregarPrecio(SqlCommand cmd, string nombre, decimal valor)
        {
            var precio = cmd.Parameters.Add(nombre, SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = valor;
        }

        private async Task CambiarEstadoCatalogo()
        {
            if (cambiandoEstado || (moduloActual != "Profesionales" && moduloActual != "Servicios")) return;
            var fila = RegistroSeleccionado();
            if (fila == null) return;
            var vista = tabla;
            bool profesional = moduloActual == "Profesionales";
            bool activo = (bool)fila["Activo"];
            string accion = activo ? "Desactivar" : "Activar";
            string tipo = profesional ? "profesional" : "servicio";
            cambiandoEstado = true;
            try
            {
                if (MessageBox.Show(this, "¿" + accion + " este " + tipo + "? Las citas existentes se conservarán.",
                    "Confirmar cambio de estado", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

                estado.Text = "Actualizando estado…";
                string sql = profesional
                    ? "UPDATE dbo.PROFESIONAL SET Activo = @nuevo WHERE IdProfesional = @id AND Activo = @anterior"
                    : "UPDATE dbo.SERVICIO SET Activo = @nuevo WHERE IdServicio = @id AND Activo = @anterior";
                using (var conexion = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand(sql, conexion))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = fila[profesional ? "IdProfesional" : "IdServicio"];
                    cmd.Parameters.Add("@anterior", SqlDbType.Bit).Value = activo;
                    cmd.Parameters.Add("@nuevo", SqlDbType.Bit).Value = !activo;
                    await conexion.OpenAsync();
                    int filas = await cmd.ExecuteNonQueryAsync();
                    if (IsDisposed) return;
                    if (filas != 1) MessageBox.Show(this, "El estado ya cambió. Actualiza el listado para consultarlo.");
                    if (vista == tabla) await CargarTabla();
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error al cambiar estado de catálogo: {0}", ex);
                if (!IsDisposed && vista == tabla) estado.Text = "No se pudo actualizar el estado. Comprueba la conexión.";
            }
            finally { cambiandoEstado = false; }
        }

        private async Task AbrirCita()
        {
            DateTime? turno = moduloActual == "Citas" && filtroFecha.Value.Date != DateTime.Today
                ? filtroFecha.Value.Date.AddHours(9) : (DateTime?)null;
            int? profesional = moduloActual == "Citas" && filtroProfesional.SelectedItem is OpcionProfesional opcion && opcion.Id > 0
                ? opcion.Id : (int?)null;
            using (var formulario = new FrmCita(turno: turno, profesional: profesional))
                if (formulario.ShowDialog(this) == DialogResult.OK) await CargarTabla();
        }

        private async Task Actualizar()
        {
            if (moduloActual == "Inicio") await MostrarInicio();
            else await CargarTabla();
        }

        private sealed class OpcionProfesional
        {
            public int Id { get; private set; }
            private readonly string nombre;
            public OpcionProfesional(int id, string nombreProfesional) { Id = id; nombre = nombreProfesional; }
            public override string ToString() { return nombre; }
        }
    }

    internal sealed class EntradaConLimite : TextBox
    {
        protected override void WndProc(ref Message mensaje)
        {
            const int Pegar = 0x0302;
            if (mensaje.Msg == Pegar && MaxLength > 0)
            {
                try
                {
                    string texto = Clipboard.GetText();
                    if (texto.Length > MaxLength - (TextLength - SelectionLength))
                    {
                        MessageBox.Show(FindForm(), "El texto supera el límite de " + MaxLength + " caracteres. Acórtalo antes de pegarlo.");
                        return;
                    }
                }
                catch (ExternalException)
                {
                    MessageBox.Show(FindForm(), "No se pudo leer el portapapeles. Vuelve a intentar pegar el texto.");
                    return;
                }
            }
            base.WndProc(ref mensaje);
        }
    }
}
