# BARBER & BEAUTY — Release Candidate v1.0.0-rc.1

La edición principal del proyecto usa C#, Windows Forms, .NET Framework 4.8, ADO.NET y SQL Server. La edición JSON es una alternativa portátil para facilitar las pruebas en Windows, sujeta a aceptación del docente. Las dos ediciones guardan sus datos por separado.

| Paquete preparado | Ejecutable | Contenido |
|---|---|---|
| `BARBER_BEAUTY_RC1_SQL_SERVER.zip` | `SistemaAgendamiento.exe` | Edición principal. Configuración de ejemplo con autenticación de Windows, scripts 01 y 02 e instrucciones para configurar la instancia. |
| `BARBER_BEAUTY_RC1_WINDOWS.zip` | `BarberBeauty.exe` | Alternativa JSON. Ejecutable e instrucciones, sin un archivo de datos precargado. |

## Resultados por misión

| Misión | Evidencia y resultado |
|---|---|
| **01 · Estabilización** | El [plan SQL](pruebas/casos-prueba/PLAN_DE_PRUEBAS.md) registra 47 escenarios aprobados en la sesión de estabilización. Después se repitieron 43 pruebas funcionales por el ajuste visual, cuyo commit [`ce174fe`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/ce174fe7abcfc0c3a5cb900ecd0271cfcf9685e7) compiló [en GitHub Actions](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/47627909574). En la preparación actual se compiló SQL en Release y se verificó en modo de solo lectura la conexión ADO.NET desde el binario extraído y la presencia de las cuatro tablas y `CITA.IdServicio`. |
| **02 · QA** | Se conservaron las [guías, datos ficticios y lista de comprobación](MISION_02_QA/README.md). En esta preparación la alternativa JSON aprobó sus **15 comprobaciones propias**. La validación en otro equipo y la aceptación del docente siguen pendientes. |
| **03 · Publicación** | La [Release existente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1) es una versión preliminar. En la revisión del 6 de diciembre de 2026 su etiqueta apuntaba a `6713b7d` y su único activo era `BARBER_BEAUTY_RC1_WINDOWS.zip`. Se prepararon ambos ZIP en Release a partir de `main` `6e585da` y los ajustes locales de preparación. Se comprobó su contenido. La actualización de activos y notas queda pendiente de autorización. |

### Verificación independiente de JSON

- **Catálogos:** altas, consulta, búsqueda por nombre y teléfono, edición de los tres catálogos, aviso de duplicado y rechazo de entradas inválidas.
- **Agenda:** alta y duración, rechazo de solapamiento, aceptación de turnos consecutivos y de profesionales distintos, edición válida y conflicto al editar, rechazo de citas pasadas e incompletas, cancelación y reutilización del intervalo. Se comprobó la baja lógica, la reactivación y el filtro por fecha y profesional.
- **Persistencia:** en un proceso posterior se abrió el ejecutable extraído del ZIP, con un perfil de datos ficticio aislado, y se recuperaron los registros guardados. Se observó bienvenida, menú y cierre. Los casos funcionales usaron respuestas de diálogo controladas en una copia de pruebas. El arranque posterior usó el binario del ZIP sin instrumentación de diálogos.

La edición JSON conserva la ruta histórica `%LOCALAPPDATA%\BarberBeautyRC2\datos.json` para acceder a instalaciones previas. Funciona con una instancia abierta a la vez. Las pruebas de SQL Server y las de JSON se contabilizan por separado.

## Actualización de la Release existente

1. Revisar y autorizar los cambios y los ZIP. Los workflows preparados compilan y suben artefactos de Actions con `contents: read`. Las definiciones que aún están en GitHub pueden modificar los activos hasta que se publiquen las correcciones de los workflows.
2. Una vez aprobados y actualizados los workflows, incorporar el ZIP SQL a la Release existente y reemplazar explícitamente el ZIP JSON que tiene el mismo nombre. Actualizar estas notas para reflejar el estado publicado. Conservar la etiqueta, la versión y los demás activos.
3. Comprobar los ZIP desde otro equipo antes de cerrar la evaluación y confirmar con el docente el uso de la alternativa JSON.

[Instalación](MISION_02_QA/01_INSTALACION_CONFIGURACION_EJECUCION.md) · [Compilación](MISION_02_QA/02_EJECUTABLE_Y_COMPILACION.md)
