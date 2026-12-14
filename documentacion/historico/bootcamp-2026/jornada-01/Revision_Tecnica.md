# Engineering Review — Jornada 01

- **Fecha y modalidad:** 30/11/2026, presencial y grupal.
- **Proyecto:** Sistema de Agendamiento para Barberías y Salones de Belleza.
- **Equipo Virus:** Ekaitz Yale Yauli, Leonor Alejandra Almanza Arroyo y Jairo Damian Rodríguez Huanca.
- **Asignatura:** Programación II, Universidad Privada Franz Tamayo.

**Alcance de la revisión:** rama main, [commit 2bb03a1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/2bb03a10894b418218bcfd9db88933242e072cb5). Se revisaron código fuente, scripts SQL y documentación. El informe original registra una compilación histórica. El equipo comunicó la apertura de la interfaz profesional oscura y dorada desde el ZIP de main. La captura descrita en el informe grupal mostraba clientes y citas en cero e indicadores de profesionales y servicios sin cifra. Quedan por registrar los resultados individuales con SQL Server.

## MISIÓN 01 — Technical Assessment

El producto es una aplicación de escritorio C# con Windows Forms y .NET Framework 4.8 para administrar clientes, profesionales, servicios y citas. Los siguientes cinco fragmentos corresponden al código real versionado.

### 1. Lógica de programación

**Ubicación:** [sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs, líneas 152–163](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs#L152-L163)

```csharp
        private void Guardar()
        {
            if (clientes.SelectedIndex < 0 || profesionales.SelectedIndex < 0 || servicios.SelectedIndex < 0)
            { MessageBox.Show("Registra y selecciona un cliente, un profesional y un servicio."); return; }
            int duracion = Duracion();
            if (duracion <= 0) { MessageBox.Show("La duración del servicio no es válida."); return; }
            DateTime inicio = Inicio();
            if (!idCita.HasValue && inicio < DateTime.Now)
            { MessageBox.Show("La nueva cita debe tener una fecha y hora futuras."); return; }
            DateTime fin;
            try { fin = inicio.AddMinutes(duracion); }
            catch (ArgumentOutOfRangeException) { MessageBox.Show("La fecha o duración no es válida."); return; }
```

**Explicación e importancia:** Valida la selección, duración y fecha de una reserva nueva antes de calcular su hora final. Evita registrar datos incompletos o fechas pasadas.

### 2. Arreglos y colecciones

**Ubicación:** [sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs, líneas 340–368](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs#L340-L368)

```csharp
        private void NuevoRegistro()
        {
            string[] campos;
            if (moduloActual == "Clientes") campos = new[] { "Nombre", "Teléfono", "Email (opcional)" };
            else if (moduloActual == "Profesionales") campos = new[] { "Nombre", "Especialidad" };
            else if (moduloActual == "Servicios") campos = new[] { "Nombre", "Duración (minutos)", "Precio" };
            else return;

            using (var dialogo = new Form())
            {
                dialogo.Text = "Nuevo registro · " + moduloActual;
                dialogo.Size = new Size(470, 180 + campos.Length * 62);
                dialogo.MinimumSize = dialogo.Size;
                dialogo.MaximumSize = dialogo.Size;
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.BackColor = fondo;
                dialogo.ForeColor = texto;
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.MaximizeBox = false;
                dialogo.MinimizeBox = false;
                var entradas = new List<TextBox>();
                for (int i = 0; i < campos.Length; i++)
                {
                    var etiqueta = new Label { Text = campos[i], Location = new Point(26, 22 + i * 62), AutoSize = true, ForeColor = texto };
                    var entrada = new TextBox { Location = new Point(26, 45 + i * 62), Width = 405, MaxLength = 120 };
                    entradas.Add(entrada);
                    dialogo.Controls.Add(etiqueta);
                    dialogo.Controls.Add(entrada);
                }
```

**Explicación e importancia:** Utiliza un arreglo de nombres de campos y una lista de TextBox; el ciclo construye dinámicamente los controles según el módulo. Reduce la duplicación.

### 3. Programación orientada a objetos

**Ubicación:** [sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs, líneas 477–482](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs#L477-L482)

```csharp
        private sealed class OpcionProfesional
        {
            public int Id { get; private set; }
            private readonly string nombre;
            public OpcionProfesional(int id, string nombreProfesional) { Id = id; nombre = nombreProfesional; }
            public override string ToString() { return nombre; }
```

**Explicación e importancia:** La clase anidada encapsula el identificador y nombre del profesional. Su propiedad tiene modificación privada y sobrescribe ToString para representar el objeto en la interfaz.

### 4. Windows Forms y eventos

**Ubicación:** [sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs, líneas 44–50](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs#L44-L50)

```csharp
            var guardar = new Button { Text = cita.HasValue ? "Guardar cambios" : "Confirmar cita", BackColor = oro, ForeColor = fondo, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            guardar.FlatAppearance.BorderSize = 0;
            guardar.SetBounds(24, y + 60, 460, 45);
            guardar.Cursor = Cursors.Hand;
            guardar.Click += (s, e) => Guardar();
            Controls.Add(guardar);
            AcceptButton = guardar;
```

**Explicación e importancia:** Crea el botón de confirmación y vincula su evento Click al método Guardar. AcceptButton permite activar la acción con Enter.

### 5. Integración C# con SQL Server

**Ubicación:** [sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs, líneas 457–466](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs#L457-L466)

```csharp
            {
                using (var conexion = ConexionBD.ObtenerConexion())
                using (var cmd = new SqlCommand("UPDATE dbo.CITA SET Estado = N'Cancelada' WHERE IdCita = @id AND Estado = N'Programada'", conexion))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    conexion.Open();
                    int afectados = cmd.ExecuteNonQuery();
                    MessageBox.Show(afectados == 1 ? "Cita cancelada correctamente." : "Solo se pueden cancelar citas programadas.");
                }
                CargarTabla();
```

**Explicación e importancia:** Abre una conexión ADO.NET y ejecuta un UPDATE parametrizado para cancelar una cita programada, conservando el registro y actualizando la tabla visual.

**Balance técnico:** los cinco conocimientos están presentes. Como mejora, separar progresivamente la lógica de negocio y el acceso a datos de los formularios, completar el mantenimiento de catálogos y ejecutar pruebas de integración.

### Ejemplos complementarios del informe grupal

- Los arreglos [`entidades` y `nombres`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs#L120-L121) asocian las tablas con las etiquetas de indicadores del panel.
- [`ConexionBD.ObtenerConexion()`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo/SistemaAgendamiento/Datos/ConexionBD.cs#L8-L12) encapsula la creación de conexiones SQL y permite reutilizarla desde los formularios.

## MISIÓN 02 — Database Assessment

### Motor y tablas

Se utiliza Microsoft SQL Server mediante ADO.NET (System.Data.SqlClient). La versión exacta de la instancia instalada no está registrada. La base se denomina SistemaAgendamiento.

- [01_Crear_Base_Datos.sql](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/base-datos/01_Crear_Base_Datos.sql): crea CLIENTE, PROFESIONAL, SERVICIO y CITA, claves, restricciones e índices.
- [02_Agregar_Servicio_A_Citas.sql](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/base-datos/02_Agregar_Servicio_A_Citas.sql): añade IdServicio y su clave foránea a CITA. Esta referencia documenta la migración histórica. Para instalar o actualizar desde el repositorio actual se utiliza el [script unificado](../../../../sistema/base-datos/01_Crear_Base_Datos.sql).

### Matriz CRUD

Sí* = operación implementada en el código, pendiente de comprobación funcional en SQL Server; Pendiente = operación no encontrada; N/A = no necesaria en el alcance propuesto.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| CLIENTE | Sí* | Sí* | Pendiente | Pendiente (definir baja segura) |
| PROFESIONAL | Sí* | Sí* | Pendiente | Pendiente (preferir desactivación) |
| SERVICIO | Sí* | Sí* | Pendiente | Pendiente (preferir desactivación) |
| CITA | Sí* | Sí* | Sí* | N/A (se cancela sin borrar) |

El cambio de estado a Cancelada es una operación UPDATE, no DELETE. La base admite el estado Atendida, pero no se identificó una acción de interfaz para marcarlo. Las operaciones de alta y consulta de catálogos están en FrmMenu.cs; el alta y edición de citas están en FrmCita.cs. Las citas se guardan con parámetros SQL, transacción Serializable y bloqueo por profesional para evitar solapamientos; las canceladas no bloquean horarios.

### Mejoras pendientes y comprobación

- Completar edición y baja lógica de catálogos según los requisitos acordados, conservando la integridad referencial.
- Verificar la preparación de la base siguiendo la [guía de instalación](../../../../sistema/README.md) y documentar los casos de migración y concurrencia.
- Investigar los indicadores sin cifra observados en la captura del panel.
- Confirmar versión de SQL Server mediante `SELECT @@VERSION;` y comprobar conexión desde la aplicación.
- Ejecutar el [plan de pruebas vigente](../../../../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md), especialmente alta, edición, cancelación, solapamiento, citas consecutivas y persistencia al cerrar y abrir el sistema.
- Registrar resultados observados, responsable, fecha y capturas; definir copias de seguridad y restauración.
- Revisar si IdServicio debe ser obligatorio para todas las citas después de migrar registros antiguos.

## MISIÓN 03 — Infrastructure Request

**Solicitud preliminar:** una máquina virtual en Proxmox para centralizar la base de datos del proyecto. Los clientes Windows Forms se ejecutarán en los equipos Windows de los usuarios; no se requiere servidor web ni publicar la interfaz como aplicación web.

| Recurso | Propuesta inicial |
|---|---|
| Máquinas virtuales | 1 |
| vCPU | 2 |
| RAM | 8 GB |
| Almacenamiento | 80 GB SSD virtual |
| Sistema operativo | Windows Server 2022 (64 bits), sujeto a licencia y disponibilidad institucional |
| Motor de base de datos | Microsoft SQL Server 2022 Express, versión propuesta; confirmar compatibilidad y versión actual instalada |
| Software adicional | Herramientas de administración SQL Server (SSMS en equipo administrativo), firewall y mecanismo de respaldo |
| Red | IP privada estable o DNS interno, TCP/IP habilitado en SQL Server y puerto fijo autorizado (por ejemplo 1433) |

### Componentes y conexión

En el servidor se instalará SQL Server y se ejecutará el script unificado. La aplicación C#/.NET Framework 4.8 se instalará en los equipos Windows de recepción o pruebas. Se adaptará Data Source de App.config al servidor y puerto autorizados. La conexión actual utiliza autenticación integrada; si no existe un dominio compatible, el equipo deberá acordar con el administrador una autenticación SQL de privilegios mínimos y almacenamiento seguro de credenciales. No se expondrá SQL Server a Internet. El acceso será por red institucional o VPN autorizada, con cifrado TLS y certificado confiable; no se mantendrá TrustServerCertificate=True como configuración de producción.

### Justificación

Dos vCPU y 8 GB de RAM permiten una instalación inicial de Windows Server y SQL Server Express para pruebas académicas con pocos usuarios concurrentes. Los 80 GB incluyen sistema operativo, motor, archivos de datos, registros y margen de crecimiento. Los respaldos deben conservarse también fuera de la VM. SQL Server Express 2022 tiene un límite de 10 GB por base de datos; se revisará el dimensionamiento si aumenta la carga. No se solicita GPU ni servidor de aplicaciones adicional.

La versión del motor, licencias, recursos, red y permisos definitivos quedan sujetos a revisión y autorización del docente. La propuesta no implica que la infraestructura ya esté desplegada.

### Proyección del producto: acceso mediante enlace web

Como equipo, proponemos ampliar BARBER & BEAUTY hacia una plataforma web accesible mediante una URL HTTPS desde Google Chrome u otros navegadores, tanto en computadoras como en dispositivos móviles. Buscamos facilitar el acceso de clientes y administradores sin instalar Visual Studio ni la aplicación de escritorio en cada dispositivo. Conservaremos la versión profesional de Windows Forms y reutilizaremos, cuando sea técnicamente viable, la lógica de negocio y la base de datos existentes.

Para esta segunda etapa proponemos desarrollar una interfaz web adaptable y un backend en ASP.NET Core que gestione las solicitudes, la autenticación, los permisos y las reservas, manteniendo SQL Server en una red privada. El servidor web se publicaría mediante un dominio o subdominio autorizado, con certificado HTTPS. Los clientes podrían consultar servicios y disponibilidad y solicitar citas; el personal autorizado gestionaría la agenda. La publicación en Google Search sería opcional y distinta del acceso directo mediante un enlace.

Como ampliación preliminar de infraestructura, solicitamos evaluar una VM adicional para el servidor web con 2 vCPU, 4 GB de RAM y 40 GB SSD, con Linux y ASP.NET Core detrás de un proxy inverso HTTPS. Estos recursos son estimaciones para un piloto y deberán ajustarse mediante pruebas de carga. La VM de base de datos solicitada anteriormente se mantendría separada. El acceso externo, dominio, certificados y reglas de firewall dependerán de la autorización docente y de la infraestructura disponible.

Esta propuesta constituye una mejora futura: la versión de escritorio es la base del proyecto y la versión web permanece como propuesta. Antes de habilitar el enlace realizaremos pruebas funcionales, de seguridad y de concurrencia para evitar reservas duplicadas y proteger los datos personales.

## Evidencias

- [Compilación automatizada exitosa de main, 30/11/2026](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/46447557200): referencia histórica consignada en el informe original.
- [Índice vigente de evidencias](../../../../pruebas/evidencias/README.md).
- [Capturas históricas de Windows Forms](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/pruebas/Windows%20Forms%20Evidencias.md): evidencias históricas aportadas por el equipo, no certifican el estado actual.
- [Código fuente y solución Visual Studio](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/codigo).
- [Scripts de base de datos](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/2bb03a10894b418218bcfd9db88933242e072cb5/sistema/base-datos).
- [Plan de pruebas](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/2bb03a10894b418218bcfd9db88933242e072cb5/pruebas/casos-prueba/PLAN_DE_PRUEBAS.md): resultados pendientes de ejecución.

**Conclusión:** el proyecto cuenta con una base técnica compilable y funcionalidades de agendamiento implementadas. Antes de realizar pruebas externas se deben completar las operaciones pendientes, verificar la integración real con SQL Server y registrar evidencias actuales. La infraestructura solicitada es una propuesta inicial para un entorno académico controlado.

## Versiones de origen

- [Revisión técnica con referencias al código](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/0ccf939/ENGINEERING_REVIEW.md).
- [Informe grupal de la Jornada 01](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/cf9cb393c83e5a708faf734a3f72263bebee1bbd/BOOTCAMP_2026_JORNADA_01/ENGINEERING_REVIEW.md).
