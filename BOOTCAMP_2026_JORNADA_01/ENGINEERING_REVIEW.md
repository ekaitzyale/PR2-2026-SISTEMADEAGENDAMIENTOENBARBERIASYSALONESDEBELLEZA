# ENGINEERING REVIEW — BARBER & BEAUTY

**ABC: Software Engineering Bootcamp 2026 — Jornada 01**  
**Fecha:** 30/11/2026 | **Modalidad:** presencial  
**Producto:** Sistema de agendamiento en barberías y salones de belleza.  
**Elaboración:** Equipo de desarrollo del proyecto semestral.

---

## Resumen ejecutivo

Como equipo, realizamos una revisión técnica de nuestro sistema de agendamiento con el propósito de identificar los conocimientos aplicados, evaluar la persistencia de datos y definir los recursos necesarios para una futura implementación. Confirmamos la ejecución de la aplicación profesional en Visual Studio. Presentamos los resultados y las mejoras prioritarias para avanzar hacia un entorno de pruebas externas.

## Alcance y evidencia

Revisamos la versión profesional del ZIP de main, con interfaz oscura y dorada, correspondiente a [SistemaAgendamiento.sln](../sistema/codigo/SistemaAgendamiento.sln). No se evaluó la interfaz básica de prueba. La captura aportada muestra el panel principal en ejecución, con clientes y citas en cero e indicadores de profesionales y servicios sin cifra. Confirmamos la ejecución de la aplicación según la validación comunicada por el integrante del equipo. La revisión de las operaciones SQL se fundamenta en el código; no contamos con resultados individuales de todas las pruebas CRUD.

## MISIÓN 01 — Technical Assessment

### 1. Lógica de programación
**Ubicación:** [FrmCita.cs, línea 157](../sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs#L157).
```csharp
if (duracion <= 0) { MessageBox.Show("La duración del servicio no es válida."); return; }
```
La condición impide guardar una cita con duración inválida. Es importante para mantener horarios coherentes.

### 2. Arreglos o colecciones
**Ubicación:** [FrmMenu.cs, líneas 120–121](../sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs#L120-L121).
```csharp
string[] entidades = { "CLIENTE", "PROFESIONAL", "SERVICIO", "CITA" };
string[] nombres = { "Clientes registrados", "Profesionales activos", "Servicios activos", "Citas programadas" };
```
Los arreglos agrupan las entidades y etiquetas de los indicadores del panel, evitando repetir su definición.

### 3. Programación orientada a objetos
**Ubicación:** [ConexionBD.cs, líneas 8–12](../sistema/codigo/SistemaAgendamiento/Datos/ConexionBD.cs#L8-L12).
```csharp
public static SqlConnection ObtenerConexion()
{
    string cadena = ConfigurationManager.ConnectionStrings["SistemaAgendamiento"].ConnectionString;
    return new SqlConnection(cadena);
}
```
Este método de la clase estática ConexionBD encapsula la creación de conexiones y permite reutilizarla desde distintos formularios.

### 4. Formularios y eventos en Windows Forms
**Ubicación:** [FrmCita.cs, línea 48](../sistema/codigo/SistemaAgendamiento/Forms/FrmCita.cs#L48).
```csharp
guardar.Click += (s, e) => Guardar();
```
Asocia el evento Click del botón con el método Guardar. Permite que el usuario inicie el registro o edición de una cita desde la interfaz.

### 5. Integración de C# con SQL Server
**Ubicación:** [FrmMenu.cs, líneas 459–465](../sistema/codigo/SistemaAgendamiento/Forms/FrmMenu.cs#L459-L465).
```csharp
using (var cmd = new SqlCommand("UPDATE dbo.CITA SET Estado = N'Cancelada' WHERE IdCita = @id AND Estado = N'Programada'", conexion))
{
    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
    conexion.Open();
    int afectados = cmd.ExecuteNonQuery();
    MessageBox.Show(afectados == 1 ? "Cita cancelada correctamente." : "Solo se pueden cancelar citas programadas.");
}
```
Ejecuta una actualización parametrizada para cancelar una cita programada, conservando su historial. El resultado informa al usuario si se modificó un registro.

## MISIÓN 02 — Database Assessment

La base de datos SistemaAgendamiento contiene cuatro tablas, definidas en [01_Crear_Base_Datos.sql](../sistema/base-datos/01_Crear_Base_Datos.sql). La migración [02_Agregar_Servicio_A_Citas.sql](../sistema/base-datos/02_Agregar_Servicio_A_Citas.sql) incorpora la relación con el servicio.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| CLIENTE | Sí* | Sí* | Pendiente | Pendiente |
| PROFESIONAL | Sí* | Sí* | Pendiente | N/A: se propone desactivación |
| SERVICIO | Sí* | Sí* | Pendiente | N/A: se propone desactivación |
| CITA | Sí* | Sí* | Sí* | N/A: cancelación lógica |

*Sí significa implementado en código; la aplicación ejecuta correctamente según la confirmación del equipo; queda por documentar la prueba individual de cada operación. N/A representa una decisión propuesta para conservar el historial, no una prueba de funcionamiento.

**Evidencia técnica:** FrmMenu.cs contiene consultas SELECT (253–257), INSERT (389–391) y cancelación (459). FrmCita.cs contiene la actualización e inserción de citas (196–198), además de validación de conflictos con transacciones y sp_getapplock (174–180).

**Mejoras pendientes:** implementar edición de clientes, profesionales y servicios; evaluar desactivación de catálogos; verificar indicadores sin cifra, conexión y migraciones; probar registro, consulta, edición, cancelación y reservas simultáneas; establecer copias de seguridad y permisos mínimos.

## MISIÓN 03 — Infrastructure Request

Solicitud preliminar para un piloto académico en Proxmox, sujeta a aprobación docente.

| Pregunta | Propuesta |
|---|---|
| Componentes en servidor | SQL Server y base SistemaAgendamiento. La aplicación Windows Forms permanece en equipos cliente. |
| Sistema operativo y software | Windows Server 2022, SQL Server 2022 Express y SSMS para administración. Clientes Windows con .NET Framework 4.8. |
| Recursos | 2 vCPU, 8 GB RAM, 80 GB SSD. |
| Motor y versión | Microsoft SQL Server; se propone 2022 Express. La versión instalada actualmente no se puede determinar del código. |
| Conexión | Red privada, puerto TCP configurado y restringido por firewall; modificar App.config para apuntar al servidor. |
| Justificación | Recursos iniciales para el sistema operativo, motor, consultas concurrentes de agenda, datos y logs de un piloto pequeño. Ajustar según mediciones de carga. |

La configuración actual usa localhost, autenticación integrada y TrustServerCertificate=True. Para el despliegue se debe configurar una identidad autorizada, cifrado con certificado válido y acceso restringido; no exponer SQL Server directamente a Internet.

### Proyección del producto: acceso mediante enlace web

Como equipo, proponemos ampliar BARBER & BEAUTY hacia una plataforma web accesible mediante una URL HTTPS desde Google Chrome u otros navegadores, tanto en computadoras como en dispositivos móviles. Buscamos facilitar el acceso de clientes y administradores sin instalar Visual Studio ni la aplicación de escritorio en cada dispositivo. Conservaremos la versión profesional de Windows Forms y reutilizaremos, cuando sea técnicamente viable, la lógica de negocio y la base de datos existentes.

Para esta segunda etapa proponemos desarrollar una interfaz web adaptable y un backend en ASP.NET Core que gestione las solicitudes, la autenticación, los permisos y las reservas, manteniendo SQL Server en una red privada. El servidor web se publicaría mediante un dominio o subdominio autorizado, con certificado HTTPS. Los clientes podrían consultar servicios y disponibilidad y solicitar citas; el personal autorizado gestionaría la agenda. La publicación en Google Search sería opcional y distinta del acceso directo mediante un enlace.

Como ampliación preliminar de infraestructura, solicitamos evaluar una VM adicional para el servidor web con 2 vCPU, 4 GB de RAM y 40 GB SSD, con Linux y ASP.NET Core detrás de un proxy inverso HTTPS. Estos recursos son estimaciones para un piloto y deberán ajustarse mediante pruebas de carga. La VM de base de datos solicitada anteriormente se mantendría separada. El acceso externo, dominio, certificados y reglas de firewall dependerán de la autorización docente y de la infraestructura disponible.

Esta propuesta constituye una mejora futura: actualmente contamos con la aplicación Windows Forms en ejecución, no con una versión web publicada. Antes de habilitar el enlace realizaremos pruebas funcionales, de seguridad y de concurrencia para evitar reservas duplicadas y proteger los datos personales.

## Evidencias y conclusión

La solución, los cinco fragmentos enlazados y los scripts SQL constituyen evidencias reproducibles de la implementación. La captura del panel profesional aportada por el estudiante demuestra la apertura de la interfaz; puede adjuntarse al repositorio como evidencia visual. Queda pendiente documentar los resultados individuales de las pruebas CRUD y confirmar la versión instalada de SQL Server. Como equipo, concluimos que nuestro producto dispone de una base técnica para avanzar hacia un piloto, sujeto a las validaciones restantes y a la autorización de infraestructura por parte del docente. Nos comprometemos a priorizar la integridad de los datos, la seguridad de las conexiones y la estabilidad del sistema.