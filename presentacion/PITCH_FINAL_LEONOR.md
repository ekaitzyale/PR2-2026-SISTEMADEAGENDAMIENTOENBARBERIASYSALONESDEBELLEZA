# Barber & Beauty — Pitch final
Equipo Virus · Demo Day 14/12/2026

1. Problema: citas dispersas, cruces de horarios y dificultad para consultar disponibilidad.
2. Solución: agenda de escritorio para recepción de pequeños salones y barberías.
3. Demo: seleccionar cliente, profesional y servicio; reservar; mostrar rechazo de solapamiento; consultar historial.
4. Arquitectura: Windows Forms C# / .NET Framework 4.8 → ADO.NET System.Data.SqlClient → SQL Server. FrmMenu, FrmCita y ConexionBD; parte de la lógica permanece en formularios.
5. Datos: CLIENTE, PROFESIONAL, SERVICIO, CITA, HORARIO_PROFESIONAL, BLOQUEO_AGENDA; cinco claves foráneas.
6. POO: herencia de Form, EntradaConLimite deriva de TextBox y sobrescribe WndProc; encapsulamiento de conexión y composición de controles.
7. Integridad: parámetros tipados, transacción serializable, bloqueo exclusivo por profesional, rechazo de ediciones obsoletas y conservación del historial.
8. QA consolidado: 61 escenarios, 30 aprobados, 20 parciales, 10 pendientes, 1 excluido. Aceptación técnica local parcial; no certificación externa. Instalación, restauración, reconexión y concurrencia técnica verificadas localmente; prueba visual simultánea pendiente.
9. Integraciones: WhatsApp con envío manual; asesor opcional requiere clave y consentimiento, generación no validada.
10. Viabilidad: SQL Server Express Bs 0 de licencia; instalación 2–4 h y mantenimiento 1–2 h/mes como supuestos. Tarifas por cotizar; no hay ventas ni costos históricos consolidados.
11. Cierre: piloto en una sede con Windows y SQL Server, aceptación externa y publicación v1.0.0 por responsable de release.

Fuentes: [QA](../pruebas/hito-5/Informe_QA_y_Aceptacion.md), [base técnica](BASE_TECNICA_PITCH.md), [costos](COSTOS_Y_VIABILIDAD.md). Versión de evaluación b235bfe. Archivos publicados: [PowerPoint](Barber_Beauty_Demo_Day.pptx) y [PDF](Barber_Beauty_Demo_Day.pdf).
