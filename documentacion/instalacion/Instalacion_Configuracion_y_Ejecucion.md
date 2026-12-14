# Instalación de Barber & Beauty

## SQL Server · edición principal

**Requisitos:** Windows, .NET Framework 4.8, una instancia SQL Server en ejecución y SSMS o una herramienta compatible con lotes `GO`. Visual Studio solo es necesario para compilar desde código.

1. Extrae `BARBER_BEAUTY_v1.0.0_SQL_SERVER.zip` conservando la estructura.
2. Ejecuta `sql/01_Crear_Base_Datos.sql` completo en la instancia que usará la aplicación. En el repositorio, el archivo se encuentra en `sistema/base-datos/`. El mismo script sirve para instalar o actualizar y puede ejecutarse nuevamente. Si ya tienes una base del proyecto, respáldala antes de actualizar. Las citas que no tenían servicio conservan su valor nulo hasta que se les asigne uno.
3. Abre `SistemaAgendamiento.exe.config` y sustituye `Data Source=localhost` por tu servidor o instancia, por ejemplo `.\SQLEXPRESS`. Conserva `Initial Catalog=SistemaAgendamiento`. La cuenta de Windows que ejecuta la aplicación necesita acceso a la base y permisos de lectura y escritura en las tablas del sistema. Ejecuta los scripts con una cuenta autorizada para preparar el esquema.
4. Ejecuta `SistemaAgendamiento.exe` y comprueba que cargan los catálogos. Utiliza solo datos ficticios para verificar las altas y la agenda.

Se distribuye una cadena de ejemplo con autenticación integrada, sin usuario ni contraseña. En un servidor remoto, usa un certificado confiable y ajusta las opciones de cifrado según el entorno.

[Descarga de v1.0.0 para Windows](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0/BARBER_BEAUTY_v1.0.0_SQL_SERVER.zip)

## Agenda y asesor de estilo

La agenda visual necesita el esquema actualizado del ZIP. Ejecuta el script completo también si ya utilizabas la aplicación. Usa SQL Server 2016 SP1 o posterior y otorga a la cuenta de la app permiso de consulta sobre `dbo.TurnoHabilitado`, además de los permisos sobre las tablas nuevas.

- En **Profesionales → Horarios y descansos** puedes definir una jornada semanal, un descanso recurrente y bloqueos por fecha. Un día sin horario fijo admite reservas en cualquier horario sin bloqueo ni conflicto. Los cambios de horario se aplican a las reservas nuevas y a las reprogramaciones. Las citas ya registradas conservan su turno.
- En **Agenda** los huecos sugeridos representan 30 minutos libres. **Nueva cita** admite otros horarios según la duración del servicio. **Calendario / Lista** permite consultar también las citas canceladas y las ausencias. WhatsApp prepara el mensaje, y el operador lo revisa y envía desde su sesión. Registra el teléfono con prefijo internacional.
- En **Clientes → Ficha e historial** puedes guardar preferencias, consultar las últimas visitas y repetir una reserva si el profesional y servicio siguen disponibles.

**Asesor de estilo** es opcional, experimental y no está validado con la API externa. Para habilitarlo, configura `OPENAI_API_KEY` como variable de entorno del usuario de Windows y vuelve a iniciar la aplicación. Puedes fijar otro modelo con visión mediante `BARBER_OPENAI_MODEL`. El modelo predeterminado es `gpt-4.1-mini`. Usa una clave propia de la instalación y evita añadirla al repositorio o al ZIP. La API puede generar cargos en la cuenta configurada.

El asesor admite JPEG y PNG de hasta 15 MB. Muestra la foto localmente y la reescala antes de enviarla a OpenAI después de confirmar el consentimiento. La aplicación no escribe la foto ni el resultado en SQL Server ni en archivos nuevos. La consulta solicita recomendaciones de texto.
