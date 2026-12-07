# BARBER & BEAUTY — Release Candidate v1.0.0-rc.1

[Descargar BARBER_BEAUTY_RC1_SQL_SERVER.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_SQL_SERVER.zip)

La entrega oficial contiene `SistemaAgendamiento.exe`, una configuración de ejemplo con autenticación integrada de Windows, los scripts SQL 01 y 02 y las instrucciones. Requiere Windows, .NET Framework 4.8 y una instancia SQL Server accesible. Consulta la [guía de instalación](MISION_02_QA/01_INSTALACION_CONFIGURACION_EJECUCION.md).

## Resultados por misión

| Misión | Evidencia y resultado |
|---|---|
| **01 · Estabilización** | El [plan de pruebas](pruebas/casos-prueba/PLAN_DE_PRUEBAS.md) conserva los 47 escenarios de SQL Server aprobados. |
| **02 · QA** | La [guía de evaluación](MISION_02_QA/README.md) reúne la instalación, los datos ficticios y la lista de comprobación. Sigue pendiente la validación en otro equipo Windows. |
| **03 · Publicación** | La [Release existente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1) distribuye el ZIP oficial SQL Server. El binario del ZIP se verificó mediante una conexión ADO.NET de solo lectura, incluidas las cuatro tablas y `CITA.IdServicio`. |

## Procedencia

El ZIP se compiló en Release desde [`a291c2c`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/a291c2cdcdc9ded789071723f3db5a19df631b77). [Compilación del paquete SQL](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/47739798937)

La etiqueta `v1.0.0-rc.1` conserva el commit [`6713b7d`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/6713b7d69f0efb5aa5f389fb2ecf532c07b333ad). Los archivos automáticos de código fuente que muestra GitHub corresponden a la etiqueta. El ejecutable oficial se descarga de **Assets**.
