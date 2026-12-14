# Barber & Beauty

Sistema de escritorio para gestionar citas de barberías y salones de belleza. Equipo Virus · UNIFRANZ.

- **Agenda diaria por profesional** con reservas desde los huecos libres, estados de atención y resumen de hoy.
- **Clientes** con historial, preferencias, repetición de reservas y confirmaciones por WhatsApp.
- **Horarios y descansos** con jornada semanal, almuerzos recurrentes y bloqueos por fecha.
- **Asesor de estilo** que sugiere cortes y diseños a partir de una foto, con autorización del cliente.

## Instalación

[Descargar BARBER & BEAUTY v1.0.0 para Windows](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0/BARBER_BEAUTY_v1.0.0_SQL_SERVER.zip) · [Notas de la versión y SHA-256](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0)

Requiere Windows, .NET Framework 4.8 y SQL Server 2016 SP1 o posterior. Extrae el ZIP, ejecuta el script SQL incluido para instalar o actualizar la base y configura la conexión en `SistemaAgendamiento.exe.config`. El asesor de estilo con OpenAI es opcional, experimental y no validado con la API externa.

[Guía de instalación y configuración](MISION_02_QA/01_INSTALACION_CONFIGURACION_EJECUCION.md) · [Compilar desde el código](MISION_02_QA/02_EJECUTABLE_Y_COMPILACION.md)

## Repositorio

| Sección | Contenido |
|---|---|
| [Sistema](sistema/README.md) | Solución de Windows Forms y script de SQL Server |
| [Documentación](documentacion/README.md) | Modelo de datos, requisitos e informes |
| [Pruebas](pruebas/README.md) | Casos y evidencias de evaluación |
| [Registro de cambios](CHANGELOG.md) | Versiones y cambios principales |

## Entregables del Hito 5

- **04 · Manual técnico y de despliegue.** [Markdown](documentacion/manual-tecnico/Manual_Tecnico_Despliegue.md) · [PDF](documentacion/manual-tecnico/Manual_Tecnico_Despliegue.pdf)
- **08 · Informe individual de Ekaitz Yale Yauli.** [Markdown](entregables/contribuciones-individuales/Ekaitz_Yale.md) · [PDF](entregables/contribuciones-individuales/Ekaitz_Yale.pdf)
- **07 · Presentación Demo Day, con aporte de Leonor Alejandra Almanza Arroyo.** [PDF](presentacion/Barber_Beauty_Demo_Day.pdf) · [PowerPoint](presentacion/Barber_Beauty_Demo_Day.pptx)
- **Apoyo al entregable 07.** [Base técnica para el pitch](presentacion/BASE_TECNICA_PITCH.md) · [Costos y viabilidad comercial](presentacion/COSTOS_Y_VIABILIDAD.md)
- **Validación del Hito 5.** [Matriz QA de 61 escenarios](pruebas/hito-5/MATRIZ_QA_HITO5_b235bfe.csv) · [Ensayos técnicos locales](pruebas/hito-5/ENSAYOS_TECNICOS_LOCALES.md) · [Evidencias](pruebas/hito-5/evidencias/)
