# BARBER & BEAUTY

**Manual técnico y de despliegue | Entregable 04**

**Universidad Privada Franz Tamayo**  
Carrera: Ingeniería de Sistemas  
Materia: Programación II  
Docente: Ing. Diego Patrick Cárdenas Sejas  
Software Engineering Bootcamp 2026 | Hito 5  
Equipo: Virus

**Integrantes**

- Ekaitz Yale Yauli
- Leonor Alejandra Almanza Arroyo
- Jairo Damian Rodríguez Huanca

**Versión de referencia:** [`b235bfe780aa3ed3140b747f2329bdc4602ca672`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe780aa3ed3140b747f2329bdc4602ca672). Compilación de evaluación posterior a RC2. La publicación de la versión definitiva está pendiente.

## 2. Índice

- [3. Identificación, objetivos y alcance](#s03)
- [4. Arquitectura y tecnologías](#s04)
- [5. Repositorio y código fuente](#s05)
- [6. Clases, métodos y responsabilidades](#s06)
- [7. Programación orientada a objetos](#s07)
- [8. Modelo de base de datos](#s08)
- [9. Lógica de negocio e integración](#s09)
- [10. Consultas parametrizadas, validaciones y errores](#s10)
- [11. Transacciones y concurrencia](#s11)
- [12. Requisitos](#s12)
- [13. Instalación y configuración](#s13)
- [14. Compilación, ejecución y despliegue](#s14)
- [15. Mantenimiento, respaldo y recuperación](#s15)
- [16. Seguridad y protección de datos](#s16)
- [17. WhatsApp y OpenAI](#s17)
- [18. Limitaciones y mejoras futuras](#s18)
- [19. Referencias y evidencias](#s19)

<a name="s03"></a>
## 3. Identificación, objetivos y alcance

BARBER & BEAUTY es una aplicación de escritorio para gestionar citas de barberías y salones de belleza. El personal registra clientes, mantiene los catálogos de profesionales y servicios, consulta disponibilidad y administra las reservas. La agenda diaria admite vista visual por profesional y vista de lista. La jornada semanal, los descansos y los bloqueos por fecha condicionan los turnos disponibles.

La ficha del cliente reúne preferencias y visitas recientes. La repetición de una visita abre una nueva cita con datos precargados y vuelve a validar el turno. El alcance actual incluye estados de atención y cancelación, un borrador de WhatsApp y un asesor de estilo opcional. La persistencia principal se realiza en SQL Server.

<a name="s04"></a>
## 4. Arquitectura y tecnologías

La solución contiene un proyecto WinForms C# con destino **.NET Framework 4.8**. Implementa un cliente de escritorio conectado directamente a SQL Server. Los formularios concentran parte de la presentación, las reglas y las consultas. `ConexionBD` centraliza la creación de conexiones y ofrece una rutina de consulta compartida. El motor garantiza la integridad referencial y ejecuta las transacciones y la función de disponibilidad.

![Arquitectura de escritorio, acceso ADO.NET, SQL Server e integraciones opcionales](recursos/arquitectura.png)

*Figura 1. Componentes implementados y conexiones opcionales.*

| Componente | Tecnología y uso |
|---|---|
| Interfaz y ejecución | C#, Windows Forms, .NET Framework 4.8, ejecutable `WinExe` y configuraciones Debug y Release para AnyCPU. |
| Persistencia | SQL Server, T-SQL y ADO.NET mediante `System.Data.SqlClient`. |
| Bibliotecas del framework | `System.Configuration`, `System.Data`, `System.Drawing`, `System.Windows.Forms`, `System.Net.Http` y `System.Web.Extensions`, entre otras referencias del proyecto. |
| Distribución | Visual Studio o MSBuild, GitHub Actions en Windows y distribución por ZIP. |

El proyecto no declara paquetes NuGet. El JSON se utiliza como formato de mensajes HTTP del asesor. No se utiliza como almacenamiento de la aplicación. La separación en capas independientes y la aplicación web están documentadas como propuestas futuras.

<a name="s05"></a>
## 5. Repositorio y código fuente

| Ruta en el repositorio | Contenido |
|---|---|
| `sistema/codigo/`<br>`SistemaAgendamiento.sln` | Solución que abre el proyecto principal en Visual Studio. |
| `sistema/codigo/`<br>`SistemaAgendamiento/` | Proyecto, `Program.cs`, configuración de ejemplo, `Forms/` y `Datos/`. |
| `sistema/base-datos/`<br>`01_Crear_Base_Datos.sql` | Instalador y actualización del esquema SQL. |
| `.github/workflows/` | `build.yml` y `paquete-windows.yml`. |
| `documentacion/historico/misiones/mision-02-qa/`<br>`documentacion/`<br>`pruebas/` | Guías, modelo de datos, requisitos, casos y evidencias históricas. |
| `documentacion/manual-tecnico/` | Este manual y los recursos gráficos. |

Al iniciar, `Program.Main` configura WinForms, muestra `FrmBienvenida` y ejecuta el bucle de mensajes de `FrmMenu`. La configuración del proyecto está en `App.config`. El ejecutable compilado lee `SistemaAgendamiento.exe.config`.

<a name="s06"></a>
## 6. Clases, métodos y responsabilidades

| Archivo o clase | Responsabilidades |
|---|---|
| `Program.Main` y `FrmBienvenida` | Arranque en STA, bienvenida y transición al menú principal. |
| `FrmMenu.cs` | `MostrarInicio` carga indicadores. `MostrarModulo` construye vistas. `CargarTabla` recupera listados. `GuardarCatalogo` aplica validaciones y persiste catálogos. `CambiarEstadoCatalogo` activa o desactiva profesionales y servicios. |
| `FrmMenu.Agenda.cs` | `ConsultarHuecos` obtiene franjas. `CargarVistaAgenda` dibuja la grilla. `AbrirDetalle` ofrece las acciones válidas. `CambiarEstadoCitaAsync` protege contra detalles desactualizados. |
| `FrmMenu.Fichas.cs` | `AbrirFicha` muestra datos y hasta 50 citas recientes, permite editar preferencias y repetir visitas. `AbrirHorarios` configura la semana y los bloqueos. `IntentarBloquearAgendaAsync` comprueba y registra bloqueos. |
| `FrmCita.cs` | `CargarDatos` prepara las opciones y la copia original. `Guardar` valida el formulario. `PersistirCita` comprueba el turno y escribe dentro de una transacción. |
| `Datos/ConexionBD.cs` | `ObtenerConexion` crea la conexión. `ConsultarAsync` devuelve un `DataTable`. `CrearBloqueoAgenda` prepara el bloqueo compartido. `ProbarConexion` es un auxiliar. |
| `FrmAsesor.cs` y `Estilo.cs` | `FrmAsesor` administra fotografía, consentimiento y consulta. `Estilo` centraliza recursos de presentación y provee el panel de portada. |

[Código de la solución en b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/codigo/SistemaAgendamiento)

<a name="s07"></a>
## 7. Programación orientada a objetos

- **Herencia.** `FrmMenu`, `FrmCita`, `FrmBienvenida` y `FrmAsesor` derivan de `Form`. `EntradaConLimite` amplía `TextBox` y `Estilo.Portada` deriva de `Panel`.
- **Polimorfismo.** `EntradaConLimite` sobrescribe `WndProc`, `Portada` sobrescribe `OnPaintBackground` y algunos formularios sobrescriben `Dispose`. WinForms invoca estas implementaciones a través de los tipos base.
- **Encapsulamiento y composición.** Los formularios mantienen controles y estado de trabajo en campos privados. `FrmMenu` compone paneles, selectores y grillas. `CeldaAgenda` y `OpcionProfesional` agrupan datos usados por la interfaz.
- **Organización real.** Los archivos parciales componen una sola clase `FrmMenu`. Los datos de negocio se manejan principalmente como `DataTable`, `DataRow` y `DataRowView`. El proyecto no implementa un ORM ni un conjunto separado de entidades de dominio.

```csharp
public static SqlConnection ObtenerConexion()
{
    string cadena = ConfigurationManager.ConnectionStrings["SistemaAgendamiento"].ConnectionString;
    return new SqlConnection(cadena);
}
```

Este fragmento de `ConexionBD.ObtenerConexion` concentra la lectura de la configuración y la creación de conexiones. Cada operación abre y libera la conexión que necesita. [Fuente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/codigo/SistemaAgendamiento/Datos/ConexionBD.cs#L10-L14)

<a name="s08"></a>
## 8. Modelo de base de datos

![Modelo entidad-relación con CLIENTE, PROFESIONAL, SERVICIO, CITA, HORARIO_PROFESIONAL y BLOQUEO_AGENDA](recursos/modelo-er.png)

*Figura 2. Seis tablas y cinco claves foráneas. La relación desde cada cita a un servicio admite cero o un servicio por compatibilidad histórica.*

| Tabla | Claves, campos y restricciones principales |
|---|---|
| `CLIENTE` | PK `IdCliente INT IDENTITY`. Nombre `NVARCHAR(100)` y teléfono `NVARCHAR(20)` obligatorios. Correo `NVARCHAR(120)` y preferencias `NVARCHAR(500)` anulables. |
| `PROFESIONAL` | PK `IdProfesional INT IDENTITY`. Nombre y especialidad obligatorios, con longitudes 100 y 80. `Activo BIT` predeterminado a 1. |
| `SERVICIO` | PK `IdServicio INT IDENTITY`. Nombre obligatorio, duración `INT > 0`, precio `DECIMAL(10,2) >= 0` y `Activo BIT` predeterminado a 1. |
| `CITA` | PK `IdCita INT IDENTITY`. FK obligatorias a cliente y profesional. FK anulable a servicio. Inicio y fin `DATETIME2(0)`, con fin posterior al inicio. Observación anulable de 250 caracteres. Estado validado por `CHECK`, con `Programada` por defecto. |
| `HORARIO_PROFESIONAL` | PK compuesta `(IdProfesional, Dia)` y FK a profesional. `Dia TINYINT` de 0 a 6, lunes a domingo. Apertura, cierre y extremos del descanso como `TIME(0)`. El descanso, si existe, debe quedar dentro de la jornada y tener duración positiva. |
| `BLOQUEO_AGENDA` | PK `IdBloqueo INT IDENTITY`, FK a profesional, inicio y fin `DATETIME2(0)`, y motivo obligatorio de hasta 100 caracteres. `CHECK (Inicio < Fin)`. |

**Índices adicionales.** `IX_CITA_Profesional_Fecha` indexa profesional, inicio y fin e incluye el estado. `IX_CITA_Cliente_Fecha` indexa cliente e inicio. `IX_BLOQUEO_Profesional_Inicio` indexa profesional e inicio e incluye el fin.

**Compatibilidad histórica.** El instalador agrega `IdServicio` y su FK si faltan y conserva el valor nulo de las citas heredadas. Agrega preferencias y las dos tablas de horarios y bloqueos según corresponda. El control definitivo de estados admite `Programada`, `Llegó`, `Atendida`, `Ausente` y `Cancelada`.

**Disponibilidad.** `dbo.TurnoHabilitado` es una función tabular que verifica jornada, descanso y bloqueos. Una ausencia de fila semanal significa «sin horario fijo» y una fila con apertura y cierre nulos significa «día libre». La comparación con otras citas se realiza en la aplicación mediante consultas SQL.

[Modelo documentado](../modelo-de-datos.md) · [Instalador SQL en b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/base-datos/01_Crear_Base_Datos.sql)

<a name="s09"></a>
## 9. Lógica de negocio e integración

1. **Catálogos.** Clientes admite alta, consulta, búsqueda y edición. Profesionales y servicios se pueden activar o desactivar, conservando las referencias. Una coincidencia de nombre y teléfono de cliente requiere confirmación. El teléfono por sí solo no es único.
2. **Agenda.** La grilla visual propone 48 franjas de 30 minutos. El guardado verifica el intervalo completo según la duración del servicio. La consulta diaria incluye citas que empiezan el día anterior y todavía intersectan el día elegido.
3. **Reservas.** Una cita nueva requiere cliente, profesional y servicio disponibles y un inicio futuro. Una edición que mantiene el turno original puede conservar referencias inactivas o heredadas y la duración histórica. Reprogramar requiere verificar de nuevo los catálogos, la jornada y el intervalo.
4. **Estados.** Desde `Programada` se puede pasar a `Llegó`, `Atendida`, `Ausente` o `Cancelada`. Desde `Llegó` se puede pasar a `Atendida` o `Cancelada`. Las citas canceladas y las ausencias liberan el turno y conservan su registro.
5. **Horarios y ficha.** La aplicación presenta las citas afectadas cuando un bloqueo propuesto coincide con una reserva vigente. La ficha permite guardar preferencias y repetir visitas. En el commit de referencia, el diálogo de horarios agrega la grilla de bloqueos antes del primer enlace para que WinForms genere sus columnas.

**Flujo de datos.** El formulario valida los controles, utiliza `SqlCommand` con parámetros y consulta o guarda mediante `SqlConnection`. Las lecturas se devuelven en tablas en memoria. `ConsultarAsync` ejecuta el `Fill` síncrono del adaptador en `Task.Run`, mientras otras escrituras usan `OpenAsync` y `ExecuteNonQueryAsync`. Las consultas de la agenda descartan resultados de vistas que ya cambiaron comparando la versión de consulta.

<a name="s10"></a>
## 10. Consultas parametrizadas, validaciones y errores

```csharp
private Task<DataTable> ConsultarHuecos(DateTime dia, int profesional = 0)
{
    return ConexionBD.ConsultarAsync(ConsultaHuecos,
        Parametro("@dia", SqlDbType.Date, dia), Parametro("@profesional", SqlDbType.Int, profesional));
}
```

`ConsultarHuecos` pasa la fecha y el profesional como valores tipados. La búsqueda de clientes y el guardado de citas aplican el mismo principio. Las expresiones SQL concatenadas para normalizar el teléfono o detectar coincidencias son fragmentos fijos del programa. [Fuente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.Agenda.cs#L39-L48)

| Validación | Aplicación |
|---|---|
| Campos de catálogo | `GuardarCatalogo` controla obligatoriedad y longitudes, formato de correo y de teléfono, duración entera positiva y precio no negativo con hasta dos decimales. El teléfono admite 6 a 15 dígitos y hasta 20 caracteres contando separadores. |
| Fechas e intervalos | `FrmCita.Guardar` comprueba fecha, servicio y duración. El editor de horarios comprueba apertura, cierre y descanso. SQL Server refuerza intervalos, estados y referencias. |
| Errores operativos | Los formularios muestran mensajes sobre conexión, datos inválidos, turnos ocupados o vistas desactualizadas. Varias excepciones se registran mediante `Trace`. El proyecto no define una consola de monitoreo ni un fichero persistente de eventos. |

<a name="s11"></a>
## 11. Transacciones y concurrencia

```sql
WHERE IdProfesional = @profesional AND Estado NOT IN (N'Cancelada', N'Ausente')
AND FechaHoraInicio < @fin AND FechaHoraFin > @inicio
AND (@id IS NULL OR IdCita <> @id)
```

Este filtro de `FrmCita.PersistirCita` detecta intersecciones para el mismo profesional y excluye la cita editada. Permite turnos consecutivos porque los límites usan desigualdades estrictas. La comprobación, la validación de los catálogos y la escritura se ejecutan dentro de una transacción `Serializable`. [Fuente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs#L334-L426)

Las altas de citas y bloqueos adquieren el mismo bloqueo exclusivo `AgendaProfesional:<id>` mediante `sp_getapplock`, con propietario `Transaction` y espera de 10 segundos. Después de obtenerlo, la reserva comprueba `TurnoHabilitado` y los cruces relevantes. La creación de un bloqueo busca reservas vigentes dentro de la misma transacción y solo inserta si no encuentra ninguna. La edición y el cambio de estado usan una comparación de los datos originales para rechazar cambios desde vistas obsoletas. El botón de guardar se deshabilita mientras la operación está en curso.

Las claves foráneas y los `CHECK` también se aplican a escrituras SQL directas. La regla de solapamiento y el protocolo de bloqueo requieren que la escritura utilice las rutas de la aplicación.

<a name="s12"></a>
## 12. Requisitos

| Uso | Requisitos |
|---|---|
| Ejecutar el EXE | Windows compatible con .NET Framework 4.8, runtime instalado, SQL Server accesible y cuenta de Windows autorizada para `SistemaAgendamiento`. |
| Preparar la base | SSMS, `sqlcmd` u otra herramienta compatible con `GO`, más permisos administrativos apropiados para crear la base o actualizar su esquema. El proyecto documenta SQL Server 2016 SP1 o posterior. |
| Compilar el código | Visual Studio o MSBuild en Windows, herramientas de desarrollo de escritorio .NET y paquete de destino de .NET Framework 4.8. |
| Integraciones opcionales | Navegador y acceso a WhatsApp para el borrador. Conexión a Internet, cuenta API, modelo con visión y consentimiento para el asesor. |

[Guía de instalación existente](../instalacion/Instalacion_Configuracion_y_Ejecucion.md) · [Guía de compilación](../instalacion/Ejecutable_y_Compilacion.md)

<a name="s13"></a>
## 13. Instalación y configuración

### Instalación limpia

1. Obtenga el ZIP de evaluación correspondiente al SHA de este manual y compruebe su SHA-256. Extraiga el contenido conservando la carpeta `sql/`.
2. Abra SSMS en la instancia de destino. Ejecute completo `sql/01_Crear_Base_Datos.sql`. Desde el repositorio, use `sistema/base-datos/01_Crear_Base_Datos.sql`.
3. Compruebe que existen las seis tablas, `FK_CITA_SERVICIO` y `dbo.TurnoHabilitado`. Las consultas del instalador enumeran tablas y columnas de `CITA`. Compruebe aparte la función y la FK.
4. Configure `SistemaAgendamiento.exe.config` para esa instancia. Abra la aplicación y compruebe que cargan el panel, los catálogos y la agenda. Use datos ficticios para cualquier escritura de verificación.

### Actualizar una instalación compatible

1. Registre la versión del ejecutable y del esquema, detenga las escrituras y haga un respaldo completo verificado.
2. Ejecute el mismo script en la instancia que contiene la base existente. Las comprobaciones de existencia permiten repetirlo sobre los esquemas contemplados por el proyecto. El bloque de actualización revierte sus cambios si falla.
3. Verifique las seis tablas, la función, la integridad y los conteos antes y después. Compruebe que las citas heredadas conservan sus referencias y que el ejecutable nuevo abre Agenda.
4. Si el esquema existente difiere del del proyecto o aparecen errores, detenga el cambio y analice primero una restauración de ensayo. Evite aplicar el instalador a una base de otro sistema con nombre coincidente.

### Conexión local y remota

La entrada `SistemaAgendamiento` versionada usa `Data Source=localhost`, `Initial Catalog=SistemaAgendamiento` e `Integrated Security=True`. Para una instancia local con nombre, un ejemplo genérico es `.\SQLEXPRESS`. En la solución se ajusta `App.config`; en el ZIP extraído se edita `SistemaAgendamiento.exe.config`.

Para una instancia remota, acuerde con el administrador el nombre DNS, puerto y acceso por red privada o VPN. Use autenticación integrada donde el entorno la admita y una cuenta con permisos limitados. Habilite cifrado con un certificado confiable cuyo nombre coincida con el del servidor. La plantilla local usa `TrustServerCertificate=True`; un despliegue remoto debe configurar la validación del certificado antes de habilitar el acceso.

Ejemplo genérico para un entorno remoto autorizado. Sustituya el nombre DNS y el puerto por los asignados y compruebe la conexión desde el equipo cliente.

```text
Data Source=sql.interno.example,1433;Initial Catalog=SistemaAgendamiento;
Integrated Security=True;Encrypt=True;TrustServerCertificate=False
```

La cadena se escribe como un solo valor en la entrada `SistemaAgendamiento`. La cuenta operativa necesita leer catálogos, citas, horarios, bloqueos y la función de disponibilidad, además de los permisos de escritura que requieran sus operaciones. Compruebe también que pueda adquirir el bloqueo de agenda. Los permisos de instalación y cambio de esquema deben quedar reservados al administrador autorizado.

Verificación de solo lectura. El primer resultado debe listar las seis tablas del modelo y los dos valores del segundo resultado deben ser distintos de nulo.

```sql
USE [SistemaAgendamiento];
SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') ORDER BY name;
SELECT OBJECT_ID(N'dbo.TurnoHabilitado', N'IF') AS IdFuncion,
       OBJECT_ID(N'dbo.FK_CITA_SERVICIO', N'F') AS IdClaveForanea;
```

<a name="s14"></a>
## 14. Compilación, ejecución y despliegue

```bat
msbuild "sistema\codigo\SistemaAgendamiento.sln" /m /p:Configuration=Release
```

Desde Visual Studio, abra la solución, seleccione **Release** y compile. El resultado se genera en `sistema/codigo/SistemaAgendamiento/bin/Release/`. Para depurar, seleccione **Debug** y use la acción de inicio del IDE con una instancia de prueba. El usuario final ejecuta el EXE con su archivo de configuración y una base preparada.

1. Confirme que el SHA del paquete coincide con el que debe instalar. Conserve el ZIP anterior y la configuración de cada estación.
2. Actualice primero el esquema si la versión lo requiere. Distribuya el ZIP en una carpeta local por estación y aplique su configuración autorizada.
3. Compruebe apertura de la aplicación, lectura de catálogos y agenda. Registre fecha, estación, SHA, versión SQL y casos ejecutados.
4. Si falla la aplicación nueva, detenga su distribución. Use el paquete anterior solo después de verificar que es compatible con el esquema instalado. Si la incompatibilidad está en datos o esquema, aplique el procedimiento de recuperación acordado.

`build.yml` compila en Release. `paquete-windows.yml` compila y sube un artefacto. Su paso de publicación se ejecuta para las etiquetas candidatas contempladas por el workflow. Las etiquetas históricas RC1 y RC2 identifican sus respectivas versiones. El ZIP de evaluación de `b235bfe` se generó como artefacto de `main`.

| Síntoma | Comprobación inicial |
|---|---|
| La aplicación abre, pero los catálogos no cargan. | Confirme el archivo de configuración junto al EXE, la instancia en ejecución, el catálogo y el acceso de la cuenta Windows. |
| Los catálogos cargan, pero Agenda falla. | Verifique que existan las dos tablas de horarios y bloqueos y que la cuenta pueda consultar `dbo.TurnoHabilitado`. |
| La red funciona, pero aparece un error de certificado. | Compruebe el nombre del servidor y la cadena de confianza antes de modificar la plantilla de conexión. |
| El guardado indica agenda ocupada o datos desactualizados. | Actualice la vista, vuelva a consultar el turno y repita con los valores vigentes. Registre los fallos persistentes con el SHA del paquete. |

[Workflow de compilación](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/.github/workflows/build.yml) · [Workflow de empaquetado](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/.github/workflows/paquete-windows.yml)

<a name="s15"></a>
## 15. Mantenimiento, respaldos, restauración y recuperación

### Respaldo previo a un cambio

Utilice un nombre de archivo nuevo y una ruta accesible para el servicio de SQL Server. Sustituya los marcadores por valores autorizados. Los siguientes comandos son ejemplos operativos, separados del instalador.

```sql
BACKUP DATABASE [SistemaAgendamiento]
TO DISK = N'<ruta_respaldo_del_servidor>'
WITH COPY_ONLY, CHECKSUM;

RESTORE VERIFYONLY
FROM DISK = N'<ruta_respaldo_del_servidor>'
WITH CHECKSUM;
```

`VERIFYONLY` comprueba que el conjunto sea legible sin restaurar la base. Conserve el respaldo fuera del directorio de código, con acceso restringido y una copia protegida en otra ubicación. Defina una frecuencia según la pérdida de datos tolerable y registre responsable, fecha, base y resultado de cada comprobación.

### Restauración de ensayo

1. Use `RESTORE FILELISTONLY` para obtener los nombres lógicos. Seleccione una instancia de ensayo o un nombre de base temporal. Prepare rutas nuevas para datos y log con espacio suficiente.
2. Restaure con `MOVE` para cada archivo lógico, `CHECKSUM` y `RECOVERY`. Confirme que el destino de prueba es independiente de la base activa y que sus archivos son distintos.
3. Ejecute `DBCC CHECKDB` sobre la base restaurada. Compare esquema y conteos esperados. Pruebe la apertura de la aplicación con una configuración temporal y documente el resultado.

```sql
RESTORE FILELISTONLY FROM DISK = N'<ruta_respaldo_del_servidor>';

RESTORE DATABASE [SistemaAgendamiento_Ensayo]
FROM DISK = N'<ruta_respaldo_del_servidor>'
WITH MOVE N'<logico_datos>' TO N'<ruta_nueva_datos>',
     MOVE N'<logico_log>' TO N'<ruta_nueva_log>',
     CHECKSUM, RECOVERY;

DBCC CHECKDB (N'SistemaAgendamiento_Ensayo') WITH NO_INFOMSGS;
```

### Recuperación operativa

Ante una pérdida o migración fallida, detenga las escrituras, conserve la base o los archivos afectados cuando sea posible e identifique el respaldo válido. Haga primero el ensayo. Después de la autorización del responsable, restaure o cambie la aplicación a la base recuperada, según el plan acordado. Compruebe conexión, tablas, función y flujos esenciales antes de reanudar operaciones. Consigne el punto de recuperación y cualquier operación que deba reconciliarse.

**Comprobado el 12 de diciembre de 2026:** el respaldo principal tomado antes de RC2 pasó `RESTORE VERIFYONLY WITH CHECKSUM` y se restauró en una base temporal con archivos independientes. Se ejecutaron `DBCC CHECKDB` y `DBCC CHECKCONSTRAINTS`. El respaldo contenía cuatro tablas. Tras aplicar dos veces el instalador del ZIP de `b235bfe`, la copia tenía seis tablas y conservaba los conteos de las cuatro originales. La agenda WinForms del binario cargó en la copia migrada. Se retiró la copia temporal al concluir. La frecuencia, retención, responsables y objetivos de recuperación deben definirse para el entorno de despliegue.

[Microsoft Learn: verificación de respaldo](https://learn.microsoft.com/en-us/sql/t-sql/statements/restore-statements-verifyonly-transact-sql) · [Microsoft Learn: restauración y administración de respaldos](https://learn.microsoft.com/en-us/sql/t-sql/statements/restore-statements-for-restoring-recovering-and-managing-backups-transact-sql)

<a name="s16"></a>
## 16. Seguridad y protección de datos

- Use cuentas Windows autorizadas. Distinga los permisos necesarios para preparar el esquema de los permisos diarios para leer, guardar y operar la agenda. La aplicación utiliza los permisos de SQL Server de la cuenta conectada y carece de perfiles internos de usuario.
- Mantenga SQL Server en una red autorizada. Para clientes remotos, use una conexión cifrada con validación del certificado. Evite credenciales en archivos versionados, paquetes, capturas o informes.
- Restrinja el acceso a datos y respaldos. Use datos ficticios en QA y en la exposición. No adjunte respaldos reales al ZIP ni a las evidencias públicas.
- Trate los mensajes de diagnóstico y la información de clientes como datos de acceso restringido. La parametrización reduce el riesgo de inyección y complementa los permisos de mínimo privilegio. El despliegue con información real requiere que el responsable valide las medidas de seguridad y privacidad.

[Política de seguridad del repositorio](../../SECURITY.md)

<a name="s17"></a>
## 17. WhatsApp y OpenAI

**WhatsApp.** `AbrirWhatsApp` comprueba que el teléfono tenga prefijo internacional y abre un enlace `wa.me` con el borrador codificado. El borrador contiene nombre, fecha, hora, profesional y servicio. El operador revisa el destinatario y realiza el envío desde su sesión. Abrir un enlace transmite sus parámetros al servicio externo. Use un número autorizado y datos ficticios para verificar un borrador durante la evaluación.

**OpenAI.** El asesor se habilita con `OPENAI_API_KEY`. `BARBER_OPENAI_MODEL` permite cambiar el modelo con visión. El valor predeterminado en el código es `gpt-4.1-mini`. El usuario debe seleccionar un JPEG o PNG y confirmar autorización para enviar la fotografía y las preferencias indicadas. La aplicación admite hasta 15 MiB, reescala a un máximo de 1200 píxeles en el lado mayor y solicita sugerencias de texto a la API Responses.

`FrmAsesor` deshabilita la consulta sin clave o sin consentimiento. Gestiona cancelación, espera de hasta 90 segundos y avisos de autenticación o límite de uso. No guarda las fotos o sugerencias en SQL Server ni crea archivos nuevos con ellas. La solicitud usa `store=false`. Eso no garantiza ausencia de retención por el proveedor. Antes de habilitarlo, el responsable debe confirmar disponibilidad del modelo, presupuesto, tratamiento externo de imágenes y condiciones de retención. No se realizaron solicitudes pagadas ni se enviaron fotos como parte de este manual.

[Código del asesor en b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/codigo/SistemaAgendamiento/Forms/FrmAsesor.cs)

<a name="s18"></a>
## 18. Limitaciones y mejoras futuras

| Actual | Posible mejora |
|---|---|
| Aplicación de escritorio Windows con base SQL Server accesible. | Evaluar servidor SQL en red privada o la propuesta web del Engineering Review como proyectos separados. |
| Formularios con lógica de negocio y SQL, y configuración por estación. | Separar reglas y acceso a datos donde ayude a probar y mantener, y documentar aprovisionamiento de estaciones. |
| Sin perfiles internos, baja de clientes, facturación ni inventario. Un servicio por cita. | Priorizar alcance, roles y política de datos antes de ampliar el modelo. |
| Fechas de operación basadas en hora local y agenda de intervalos de 30 minutos como sugerencia. | Validar escenarios de zonas horarias, resoluciones y escalas adicionales si el despliegue lo requiere. |
| Workflows de compilación y empaquetado sin suite funcional integrada en el repositorio. | Automatizar regresión con bases temporales, recoger evidencia externa y definir recuperación de la base principal. |

<a name="s19"></a>
## 19. Referencias y evidencias

- [Commit base b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe780aa3ed3140b747f2329bdc4602ca672), [fuentes](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/codigo) e [instalador SQL](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/sistema/base-datos/01_Crear_Base_Datos.sql).
- [Compilación de Actions 48941525758](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/48941525758) y [empaquetado 48941525761](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/48941525761), ambos exitosos para el SHA de referencia. SHA-256 del ZIP de evaluación: `4d3b54d8f065415c7edb9af823467cf758706fb31285f1e3a9dfb8dd65f584ec`.
- [Engineering Review](../historico/bootcamp-2026/jornada-01/Revision_Tecnica.md), [modelo de datos](../modelo-de-datos.md), [arquitectura documentada](../diagramas/ARQUITECTURA_Y_DATOS.md), [instalación](../instalacion/Instalacion_Configuracion_y_Ejecucion.md) y [compilación](../instalacion/Ejecutable_y_Compilacion.md).
- [Plan histórico de pruebas](../../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md) e [índice de evidencias del repositorio](../../pruebas/evidencias/README.md). Los 47 escenarios históricos corresponden a la ronda RC1.

La carpeta local de evaluación contiene la matriz `MATRIZ_QA_HITO5_b235bfe.csv` y sus evidencias. El consolidado de distintas rondas comprende **61 escenarios, 30 aprobados, 20 parciales, 10 pendientes y 1 excluido**. En horarios se conservan la reproducción en `acfe787` y las 20 comprobaciones del cambio equivalente a `b235bfe`, junto con las compilaciones Debug y Release. La ronda nueva verificó cinco escenarios de la matriz y dejó constancia de sus variantes pendientes.

El ZIP de evaluación se comprobó por SHA-256. Su instalador se ejecutó y reejecutó cambiando solo el nombre de la base en una copia de prueba. Se verificaron las seis tablas, las cinco claves foráneas y la función `TurnoHabilitado`. Con la base temporal fuera de línea y luego en línea, Agenda y Clientes mostraron un mensaje comprensible y recuperaron su listado. Dos procesos independientes ejecutaron la persistencia de `FrmCita` para el mismo turno. Uno guardó y el otro recibió `HorarioOcupado`. SQL Server confirmó una fila. Sigue pendiente observar la misma carrera con los botones y mensajes de ambas ventanas.

**Pendiente de aceptación externa:** instalar el ZIP y ejecutar los recorridos en un segundo equipo Windows, comprobar resolución y escala de ese puesto y confirmar sus permisos, red y certificado cuando corresponda. La desconexión se simuló en la base temporal, con el servicio SQL Server activo. No se probó un corte del servidor o de la red. El asesor sigue excluido de las pruebas con clave y fotografías.
