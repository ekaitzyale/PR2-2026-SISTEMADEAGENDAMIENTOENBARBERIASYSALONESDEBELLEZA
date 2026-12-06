# MISIÓN 02 — Guía para evaluadores QA

**Proyecto:** Sistema de Agendamiento y Gestión para Barberías y Salones de Belleza (BARBER & BEAUTY)  
**Equipo:** Virus — UNIFRANZ · Software Engineering Bootcamp 2026 · RC1

Esta carpeta reúne los **cinco entregables de preparación de pruebas externas** exigidos en la consigna. No hay cuentas personales ni contraseñas reales.

## Lee esto primero

**Este sistema sí necesita SQL Server.** El ejecutable abre el programa sin Visual Studio, pero requiere que la computadora tenga acceso a una base de datos `SistemaAgendamiento` configurada. No es un modo de guardado local como el NEXUS individual.

| Necesitas | Documento |
|---|---|
| Instalar, configurar SQL Server y ejecutar la aplicación | [01_INSTALACION_CONFIGURACION_EJECUCION.md](01_INSTALACION_CONFIGURACION_EJECUCION.md) |
| Descargar el EXE o compilar desde el código fuente | [02_EJECUTABLE_Y_COMPILACION.md](02_EJECUTABLE_Y_COMPILACION.md) |
| Datos ficticios para probar el programa | [03_DATOS_DE_PRUEBA.md](03_DATOS_DE_PRUEBA.md) |
| Descripción de las funcionalidades | [04_FUNCIONALIDADES.md](04_FUNCIONALIDADES.md) |
| Errores y limitaciones conocidas | [05_LIMITACIONES.md](05_LIMITACIONES.md) |
| Cómo comprobar que otra persona puede utilizarlo | [06_LISTA_DE_PRUEBAS_QA.md](06_LISTA_DE_PRUEBAS_QA.md) |

**Descarga directa:** [**EJECUTABLE_BARBER_BEAUTY_RC1.zip**](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/EJECUTABLE_BARBER_BEAUTY_RC1.zip) desde la [Release oficial RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1). Ya no necesitas buscarlo en Actions.

**Descarga alternativa del ejecutable:** en [GitHub Actions](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions), abre la ejecución correcta del flujo **RC1 - Ejecutable Windows Framework 4.8** y descarga el artefacto **`EJECUTABLE_BARBER_BEAUTY_RC1`**. El ZIP descargado se llama **`EJECUTABLE_BARBER_BEAUTY_RC1.zip`**. Extrae la carpeta del mismo nombre y abre **`SistemaAgendamiento.exe`** después de configurar SQL Server.

## Prueba corta en cinco pasos

1. Preparar SQL Server y ejecutar scripts **01 y 02**, en ese orden.
2. Ajustar `SistemaAgendamiento.exe.config` (ejecutable) o `App.config` (código) con la instancia correcta.
3. Iniciar el programa.
4. Crear un cliente, un profesional y un servicio con los datos ficticios del documento 03; reservar una cita futura.
5. Cerrar y abrir el sistema: comprobar que los datos permanecen.

**No es obligatorio un instalador:** la consigna permite entregar **un ejecutable o un procedimiento de compilación**. Este repositorio incluye ambas rutas.

**Pruebas registradas en la Misión 01:** el equipo documentó 47 casos aprobados en [PLAN_DE_PRUEBAS.md](../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md). Eso no sustituye el ensayo independiente de otro estudiante QA.

**Seguridad:** no subir `App.config` con contraseñas privadas, datos personales ni respaldo de una base real.
