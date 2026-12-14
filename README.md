# Barber & Beauty

Sistema de escritorio para gestionar citas de barberías y salones de belleza. Equipo Virus · UNIFRANZ.

- **Agenda diaria por profesional** con reservas desde los huecos libres, estados de atención y resumen de hoy.
- **Clientes** con historial, preferencias, repetición de reservas y confirmaciones por WhatsApp.
- **Horarios y descansos** con jornada semanal, almuerzos recurrentes y bloqueos por fecha.
- **Asesor de estilo** que sugiere cortes y diseños a partir de una foto, con autorización del cliente.

## Instalación

[Descargar BARBER & BEAUTY v1.0.1 para Windows](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.1/BARBER_BEAUTY_v1.0.1_SQL_SERVER.zip) · [Notas de la versión y SHA-256](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.1)

Requiere Windows, .NET Framework 4.8 y SQL Server 2016 SP1 o posterior. Extrae el ZIP, ejecuta el script SQL incluido para instalar o actualizar la base y configura la conexión en `SistemaAgendamiento.exe.config`. El asesor de estilo con OpenAI es opcional, experimental y no validado con la API externa.

[Guía de instalación y configuración](documentacion/instalacion/Instalacion_Configuracion_y_Ejecucion.md) · [Compilar desde el código](documentacion/instalacion/Ejecutable_y_Compilacion.md)

## Entregables del Hito 5

| N.º | Entregable | Acceso |
|---|---|---|
| 01 | Versión final del software | [Release oficial v1.0.0](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0) |
| 02 | Repositorio de código fuente | [Solución Windows Forms](sistema/codigo/) · [Instalador SQL](sistema/base-datos/01_Crear_Base_Datos.sql) |
| 03 | Manual de usuario | [Guía en Markdown](documentacion/manual-usuario/Manual_de_Usuario.md) · [Manual ilustrado en PDF](documentacion/manual-usuario/Manual_de_Usuario.pdf) |
| 04 | Manual técnico y de despliegue | [Markdown](documentacion/manual-tecnico/Manual_Tecnico_Despliegue.md) · [PDF](documentacion/manual-tecnico/Manual_Tecnico_Despliegue.pdf) |
| 05 | Informe de QA y aceptación | [Informe](pruebas/hito-5/Informe_QA_y_Aceptacion.md) · [Matriz consolidada](pruebas/hito-5/MATRIZ_QA_CONSOLIDADA.csv) · [Evidencias](pruebas/hito-5/evidencias/README.md) |
| 06 | Video de demostración | [Enlace y datos del video](entregables/Video_Demostracion.md) |
| 07 | Presentación y defensa técnica | [PDF](presentacion/Barber_Beauty_Demo_Day.pdf) · [PowerPoint](presentacion/Barber_Beauty_Demo_Day.pptx) · [Base técnica](presentacion/BASE_TECNICA_PITCH.md) · [Costos y viabilidad](presentacion/COSTOS_Y_VIABILIDAD.md) |
| 08 | Informes individuales de contribución | [Ekaitz, Leonor y Jairo](entregables/contribuciones-individuales/README.md) |

El informe de QA y el video identifican la compilación de evaluación `b235bfe`. La fila 01 conserva la entrega original del Hito 5. La descarga vigente está en la sección de instalación.

## Repositorio

| Sección | Contenido |
|---|---|
| [Sistema](sistema/README.md) | Solución de Windows Forms y script de SQL Server |
| [Documentación](documentacion/README.md) | Modelo de datos, requisitos e informes |
| [Pruebas](pruebas/README.md) | Casos y evidencias de evaluación |
| [Equipo](documentacion/equipo/README.md) | Integrantes, acuerdos y contribuciones |
| [Archivo histórico](documentacion/historico/README.md) | Bootcamp y misiones de RC1 |
| [Registro de cambios](CHANGELOG.md) | Versiones y cambios principales |
