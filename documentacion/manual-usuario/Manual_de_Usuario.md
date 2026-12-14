# Barber & Beauty — Manual de usuario
Equipo Virus · Hito 5 · Leonor Almanza

## Inicio
Solicita al encargado técnico instalar el esquema SQL y configurar la conexión según el [manual técnico](../manual-tecnico/Manual_Tecnico_Despliegue.md). Extrae el paquete Windows completo y abre SistemaAgendamiento.exe. Requiere .NET Framework 4.8 y SQL Server accesible.

## Operaciones
1. Clientes: Nuevo registro, completa nombre y teléfono, correo opcional, guarda. Busca por nombre o teléfono; selecciona una fila para editar o consultar Ficha e historial. Repetir reserva precarga los datos.
2. Profesionales: registra nombre y especialidad. Edita o activa/desactiva según disponibilidad. En Horarios y descansos configura jornada y descanso; guarda el día. Los bloqueos por fecha requieren un intervalo sin citas incompatibles.
3. Servicios: registra nombre, duración y precio. Guarda; edita o desactiva cuando corresponda.
4. Agenda: elige fecha y profesional; alterna Calendario / Lista. Pulsa Nueva cita o un hueco disponible. Selecciona cliente, profesional y servicio, revisa inicio y fin, y confirma. Si aparece Horario ocupado, selecciona otro turno.
5. Detalle de cita: selecciona la reserva; usa Editar cita para reprogramar y Guardar cambios. Los botones Llegó, Atendida, Ausente y Cancelada dependen del estado.
6. WhatsApp: desde el detalle abre el borrador, revisa destinatario y mensaje; el envío es manual.
7. Asesor de estilo: opcional; elige foto autorizada, indica preferencias y consentimiento. Requiere configuración API por el técnico. No se verificó generación en QA.

## Ayuda
Si no carga la agenda, revisa conexión SQL con el técnico. Si no guarda, verifica campos obligatorios y disponibilidad. No compartas credenciales.

## Versión y validación
Compilación de evaluación b235bfe; aceptación técnica local parcial. [QA consolidado](../../pruebas/hito-5/Informe_QA_y_Aceptacion.md): 30 aprobados, 20 parciales, 10 pendientes y 1 excluido. El [PDF ilustrado](Manual_de_Usuario.pdf) está publicado y complementa esta guía.