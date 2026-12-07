# 01 — Instalación, configuración y ejecución paso a paso

**Esta guía es SOLO para el ejecutable original `SistemaAgendamiento.exe` que usa SQL Server.** Para la aplicación alternativa que no necesita SQL Server, descarga [BARBER_BEAUTY_PORTATIL_SIN_SQL.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip) y lee [el manual local](../sistema/portatil/README.md). Ambas están en la [Release RC2](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2).

## Requisitos

- Computadora con **Windows 10/11** y **.NET Framework 4.8**.
- **SQL Server Express o Developer** en funcionamiento (local o servidor accesible dentro de la red).
- **SQL Server Management Studio (SSMS)** para preparar la base.
- Si se usará el código fuente: **Visual Studio 2022** con **Desarrollo de escritorio de .NET** y compatibilidad con **.NET Framework 4.8**.
- El ejecutable compilado permite abrir el sistema **sin Visual Studio**, pero **no elimina SQL Server**.

## A. Preparar SQL Server (obligatorio, también para el EXE)

1. Abre **SQL Server Management Studio (SSMS)**.
2. En **Server name** usa tu instancia. Ejemplos frecuentes: `localhost\\SQLEXPRESS`, `.\\SQLEXPRESS`, `localhost`, o la instancia que realmente aparece en tu equipo.
3. Usa **Windows Authentication** con una cuenta autorizada. Entra y comprueba que la conexión se establece.
4. En el repositorio, entra a `sistema/base-datos/`. Abre y ejecuta **primero** `01_Crear_Base_Datos.sql` y **después** `02_Agregar_Servicio_A_Citas.sql`, siempre en la misma instancia.
5. Comprueba que existe la base **SistemaAgendamiento** y las tablas `CLIENTE`, `PROFESIONAL`, `SERVICIO` y `CITA`. En `CITA` debe existir la columna `IdServicio`.
6. Si ya había datos reales, **realiza copia de seguridad antes de cambiar el esquema**; los scripts están pensados para una instalación limpia o migración controlada.

**Importante:** los scripts de esquema NO llenan el sistema automáticamente de perfiles ni citas ficticias. Introduce los datos de prueba desde las pantallas, tal como se explica en el documento 03.

## B. Configurar la conexión

### Si descargaste el ejecutable

1. Extrae el paquete descargado desde GitHub Actions o desde una Release.
2. Busca `SistemaAgendamiento.exe` y, junto a él, `SistemaAgendamiento.exe.config`.
3. Abre **`SistemaAgendamiento.exe.config`** con Bloc de notas.
4. Localiza `Data Source=...` y reemplaza únicamente el nombre del servidor por el de tu instancia, por ejemplo `Data Source=.\\SQLEXPRESS`.
5. Comprueba que `Initial Catalog=SistemaAgendamiento` y `Integrated Security=True` se mantengan.
6. Guarda el archivo y ejecuta `SistemaAgendamiento.exe` con doble clic.

### Si ejecutarás con Visual Studio

1. Abre la solución `sistema/codigo/SistemaAgendamiento.sln`.
2. Modifica **`sistema/codigo/SistemaAgendamiento/App.config`** de la misma forma.
3. En Visual Studio selecciona configuración `Release` o `Debug` y presiona **F5**.
4. Si Visual Studio ya había compilado, vuelve a compilar para que la configuración llegue a `SistemaAgendamiento.exe.config` en `bin`.

Ejemplo de cadena con autenticación Windows:

```xml
connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=SistemaAgendamiento;Integrated Security=True;TrustServerCertificate=True"
```

El nombre de instancia es **un ejemplo**, no un servidor público ni una cuenta que se entregue.

## C. Primera prueba del sistema

1. Verifica que aparezca la pantalla de bienvenida y luego el menú principal de BARBER & BEAUTY.
2. En **Clientes**, registra un cliente ficticio.
3. En **Profesionales**, registra un barbero o estilista activo.
4. En **Servicios**, registra un servicio de duración y precio válidos.
5. En **Citas y agenda**, elige un día y hora **futuros**, selecciona cliente, profesional y servicio, y confirma la cita.
6. Cierra y abre la aplicación. Verifica en la agenda que la cita sigue registrada. Prueba edición y cancelación.

## D. Si no conecta

- Revisa que SQL Server esté encendido y que el `Data Source` corresponda a la instancia correcta.
- En SSMS verifica que la base `SistemaAgendamiento` existe y que los scripts 01/02 se ejecutaron sin errores.
- Comprueba que tu cuenta Windows tenga permisos de acceso a esa base.
- Si usas un servidor remoto, pide al administrador la instancia y los permisos; **no publiques contraseñas ni abras puertos indiscriminadamente**.
- Si aparece una alerta al abrir el EXE, verifica que lo descargaste desde el repositorio del equipo y que Windows Defender no detecta amenazas.

## E. Qué debe poder hacer un estudiante QA

El estudiante debería poder descargar, configurar, abrir y completar un flujo de reserva siguiendo solo este documento. Deja el resultado en [06_LISTA_DE_PRUEBAS_QA.md](06_LISTA_DE_PRUEBAS_QA.md).
