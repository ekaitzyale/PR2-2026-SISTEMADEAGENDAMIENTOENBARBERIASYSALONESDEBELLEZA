# BARBER & BEAUTY — Release Candidate v1.0.0-rc.1

[Descargar BARBER_BEAUTY_RC1_SQL_SERVER.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_SQL_SERVER.zip)

La entrega oficial contiene `SistemaAgendamiento.exe`, una configuración de ejemplo con autenticación integrada de Windows, las instrucciones y un único instalador SQL, [`01_Crear_Base_Datos.sql`](../../../sistema/base-datos/01_Crear_Base_Datos.sql). Requiere Windows, .NET Framework 4.8 y una instancia SQL Server accesible. Consulta la [guía de instalación](../../instalacion/Instalacion_Configuracion_y_Ejecucion.md).

## Resultados por misión

| Misión | Evidencia y resultado |
|---|---|
| **01 · Estabilización** | El [plan de pruebas](../../../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md) conserva los 47 escenarios de SQL Server aprobados. |
| **02 · QA** | La [guía de evaluación](mision-02-qa/README.md) reúne la instalación, los datos ficticios y la lista de comprobación. Sigue pendiente la validación en otro equipo Windows. |
| **03 · Publicación** | La [Release existente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1) distribuye el ZIP oficial SQL Server. La unificación se verificó en bases temporales de SQL Server mediante instalación, actualización, reejecución y carga de la agenda de Windows Forms. |

## Procedencia

La etiqueta `v1.0.0-rc.1` identifica el código fuente de la entrega. Las notas de la [Release existente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1) registran el commit exacto con el que GitHub Actions compiló el ejecutable, la ejecución del workflow y el SHA-256 del ZIP oficial.
