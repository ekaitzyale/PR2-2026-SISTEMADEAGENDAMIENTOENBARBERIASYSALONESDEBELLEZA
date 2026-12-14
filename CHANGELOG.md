# Registro de cambios

## v1.0.1

- Preparación automática del catálogo configurado cuando falta o está vacío. Se utiliza el mismo instalador SQL que en la instalación manual.
- Actualización de catálogos antiguos que carecían de la columna `Activo`.
- Eliminación confirmada de citas y registros de catálogo. Se protegen las relaciones y se comprueba la vigencia de la fila seleccionada.

## v1.0.0

- Versión oficial para Windows con SQL Server. Incluye el ejecutable, una configuración de ejemplo, el instalador SQL único y las instrucciones.
- Incorpora las correcciones posteriores a RC2 en agenda, concurrencia de reservas y bloqueos, ficha de clientes y apertura de Horarios y descansos.
- El asesor de estilo con OpenAI permanece opcional, experimental y sin validación con la API externa. La evidencia del Hito 5 corresponde a validación local y conserva sus escenarios pendientes.

## v1.0.0-rc.2

- Interfaz renovada con navegación, panel principal, agenda y formularios rediseñados.
- Agenda visual por profesional, resumen de hoy, estados de atención y confirmaciones por WhatsApp.
- Historial y preferencias de clientes, con opción de repetir una reserva.
- Horarios semanales, descansos recurrentes y bloqueos por fecha.
- Asesor de cortes y diseños por foto con OpenAI.
- Protección frente a ediciones simultáneas de una cita y conservación de su turno al corregir datos de un catálogo inactivo.

## v1.0.0-rc.1

- Se distribuye un único ejecutable oficial en Windows Forms sobre .NET Framework 4.8, con ADO.NET y SQL Server.
- El ZIP incluye configuración de ejemplo, scripts de instalación y migración e instrucciones.
- Se completaron las operaciones de clientes, profesionales, servicios y agenda, junto con las validaciones y el ajuste visual.
- La Misión 01 registró 47 pruebas de SQL Server aprobadas.
- El workflow de empaquetado genera artefactos de Actions y la publicación se realiza sobre la Release existente.

El detalle de las contribuciones y las ediciones anteriores se conserva en el historial de commits.
