# BARBER & BEAUTY — Sistema de agendamiento

Aplicación académica para gestionar clientes, profesionales, servicios y citas de barberías y salones de belleza. Equipo Virus · UNIFRANZ.

| Edición | Uso |
|---|---|
| **SQL Server, principal** | C#, Windows Forms, .NET Framework 4.8, ADO.NET y SQL Server. Demuestra la integración SQL del proyecto. Abre `SistemaAgendamiento.exe`. |
| **JSON, alternativa portátil** | WinForms con almacenamiento por usuario de Windows. Abre `BarberBeauty.exe`. Facilita las pruebas en equipos sin SQL Server y su uso para la evaluación está sujeto a aceptación del docente. |

Los dos programas conservan sus datos por separado. Consulta el [informe RC1](RELEASE_RC1.md) para conocer qué archivo está publicado y qué paquetes esperan autorización.

- [Instalación SQL Server](MISION_02_QA/01_INSTALACION_CONFIGURACION_EJECUCION.md) y [uso del modo portátil](sistema/portatil/README.md)
- [Compilación de ambos proyectos](MISION_02_QA/02_EJECUTABLE_Y_COMPILACION.md)
- [Guía de QA](MISION_02_QA/README.md) y [plan de pruebas de SQL Server](pruebas/casos-prueba/PLAN_DE_PRUEBAS.md)
- [Modelo de datos](documentacion/modelo-de-datos.md) y [requisitos](documentacion/requisitos/REQUISITOS_Y_ALCANCE.md)
