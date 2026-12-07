# Instalación de BARBER & BEAUTY RC1

## SQL Server · edición principal

**Requisitos:** Windows, .NET Framework 4.8, una instancia SQL Server en ejecución y SSMS o una herramienta compatible con lotes `GO`. Visual Studio solo es necesario para compilar desde código.

1. Extrae `BARBER_BEAUTY_RC1_SQL_SERVER.zip` conservando la estructura.
2. Para una instalación nueva, ejecuta `sql/01_Crear_Base_Datos.sql` y después `sql/02_Agregar_Servicio_A_Citas.sql` en la misma instancia. Si ya tienes una base del proyecto, respáldala y comprueba su esquema antes de aplicar la migración pendiente. Las citas anteriores conservan un servicio nulo hasta que se les asigne uno.
3. Abre `SistemaAgendamiento.exe.config` y sustituye `Data Source=localhost` por tu servidor o instancia, por ejemplo `.\SQLEXPRESS`. Conserva `Initial Catalog=SistemaAgendamiento`. La cuenta de Windows que ejecuta la aplicación necesita acceso a la base y permisos de lectura y escritura en las tablas del sistema. Ejecuta los scripts con una cuenta autorizada para preparar el esquema.
4. Ejecuta `SistemaAgendamiento.exe` y comprueba que cargan los catálogos. Utiliza solo datos ficticios para verificar las altas y la agenda.

Se distribuye una cadena de ejemplo con autenticación integrada, sin usuario ni contraseña. En un servidor remoto, usa un certificado confiable y ajusta las opciones de cifrado según el entorno.

## JSON · alternativa portátil

Extrae `BARBER_BEAUTY_RC1_WINDOWS.zip` y abre `BarberBeauty.exe` en Windows con .NET Framework 4.8. Consulta `LEEME_MODO_LOCAL.md` en ese ZIP. Su uso para evaluación está sujeto a aceptación del docente.

[Estado y descargas RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1)
