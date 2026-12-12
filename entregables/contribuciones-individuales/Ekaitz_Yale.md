# 1. Portada académica

**Informe individual de contribución | Entregable 08**

**Universidad Privada Franz Tamayo**  
Carrera: Ingeniería de Sistemas  
Materia: Programación II  
Docente: Ing. Diego Patrick Cárdenas Sejas  
Software Engineering Bootcamp 2026 | Hito 5

**Proyecto:** BARBER & BEAUTY  
**Equipo:** Virus  
**Estudiante:** Ekaitz Yale Yauli

**Corte del historial:** [`b235bfe`](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe780aa3ed3140b747f2329bdc4602ca672). Los materiales posteriores se identifican por separado.

## 2. Introducción y rol dentro del equipo

Participé en BARBER & BEAUTY, una aplicación de escritorio para gestionar citas de barberías y salones de belleza. Mi trabajo se concentró en organizar el repositorio, consolidar documentación y evidencias, identificar problemas funcionales y coordinar la estabilización y publicación de las compilaciones de evaluación.

En este informe distingo las acciones que realicé directamente, los cambios desarrollados con asistencia de Codex bajo mi supervisión y las contribuciones de Leonor y Jairo que revisé o ayudé a consolidar. Uso el historial hasta `b235bfe` para vincular cada aporte con un resultado concreto. [Registro grupal de contribuciones](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/b235bfe780aa3ed3140b747f2329bdc4602ca672/documentacion/equipo/CONTRIBUCIONES_INDIVIDUALES_Y_ESTADO.md)

## 3. Principales contribuciones individuales

**Identifiqué una brecha en el modelo de datos.** La aplicación debía recuperar el servicio elegido en una reserva, pero la cita todavía no tenía cómo persistir esa relación. Abrí una issue para plantear la decisión entre un servicio por cita y una relación con varios servicios, y vinculé el pendiente con el checklist. Jairo implementó la primera migración que incorporó `IdServicio`. Más adelante coordiné la unificación de los scripts. [Issue #13](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/issues/13) · [Checklist](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/f2b1dd8) · [Migración de Jairo](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/25c3571)

**Organicé evidencias de la interfaz.** Publiqué y reuní capturas de Windows Forms en la sección de pruebas. Esto dejó un registro del avance y facilitó localizar evidencias durante la consolidación. Su alcance es histórico y corresponde a las versiones que muestran. [Archivo de evidencias](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/3a2af4f) · [Incorporación de capturas](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/8917d0f)

**Reporté fallos reproducibles.** Señalé el problema visual de la agenda y, en una ronda posterior, el error al abrir Horarios y descansos. En este último reporte identifiqué `acfe787`, el archivo y la línea de la excepción. La reproducción controlada, el cambio de código y las verificaciones se realizaron con asistencia de IA. [Ajuste visual](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/ce174fe) · [Corrección de horarios](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe)

## 4. Aportes técnicos al desarrollo y estabilización

**Estabilización de RC1 con asistencia de IA.** Prioricé las operaciones de catálogos que faltaban y pedí corregir las validaciones y el guardado de citas. Revisé los resultados y autoricé la publicación. El cambio incorporó búsqueda y edición de clientes, mantenimiento de profesionales y servicios, y controles de entrada y concurrencia que protegieron la agenda. [Estabilización y operaciones de catálogos](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/e6b0235)

**Instalador SQL único con asistencia de IA.** Definí como requisito que el mismo archivo sirviera para instalar y actualizar una base compatible, conservando los registros y las citas heredadas. La unificación incorporó al instalador principal el vínculo con servicio, permitió volver a ejecutar el script y actualizó las instrucciones de distribución. Las comprobaciones se hicieron sobre bases temporales. [Unificación y actualización de guías](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/517e9c7)

**Protección de la agenda posterior a RC2 con asistencia de IA.** Solicité corregir los cambios de estado desde un detalle desactualizado y evitar que un bloqueo administrativo ocupara el turno de una cita vigente. La implementación usa el mismo bloqueo por profesional para coordinar reservas y bloqueos, y comprueba los datos originales antes de cambiar el estado. También se corrigió el orden de enlace de la grilla de la ficha. En `b235bfe` se aplicó el mismo criterio a la grilla de bloqueos, haciendo posible abrir Horarios y descansos con o sin registros. [Protección concurrente y ficha](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/acfe787) · [Corrección de la grilla de bloqueos](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe)

## 5. Organización del repositorio y preparación de versiones

Abrí dos propuestas de reorganización según la rúbrica. El PR #11 se cerró sin integrar y sus commits quedaron en la rama de respaldo. Jairo integró el PR #12. Después abrí e integré el PR #17, que consolidó informes, evidencias y contribuciones del equipo. En esa etapa también incorporé un workflow inicial para compilar la solución en GitHub Actions. [PR #11](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/11) · [PR #12](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/12) · [PR #17](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/17) · [Workflow inicial](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/0b69279)

Con asistencia de IA, dirigí la preparación de RC1 y decidí conservar SQL Server como edición oficial. La edición portátil de Leonor salió de la versión activa y su aporte permanece en Git. Para el corte `b235bfe` autoricé publicar la corrección de horarios y preparar un paquete de evaluación vinculado al commit. Las Releases RC1 y RC2 se conservaron. La publicación de `v1.0.0` está pendiente. [Preparación de RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/a291c2c) · [Consolidación SQL Server](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b0a837a) · [Empaquetado de b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/48941525761)

## 6. Coordinación de pruebas y control de calidad

Coordiné las rondas de validación, revisé los resultados y utilicé los hallazgos para decidir qué corregir. El plan de RC1 identifica a Codex como responsable de ejecutar los 47 escenarios internos a solicitud del equipo. En rondas posteriores se usaron datos ficticios y bases temporales para verificar migración, concurrencia y recarga de formularios. Mi ejecución manual acreditada en este informe se limita a los hallazgos que reporté directamente. [Plan histórico de RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/e6b0235/pruebas/casos-prueba/PLAN_DE_PRUEBAS.md)

La matriz preparada para el paquete `b235bfe` reúne 61 escenarios de distintas rondas: 28 aprobados, 20 parciales, 12 pendientes y 1 excluido. Para la corrección de horarios se registraron 20 comprobaciones sobre SQL temporal y compilaciones Debug y Release. La compilación y el empaquetado correctos de Actions verifican la generación del artefacto. La aceptación en otro equipo todavía requiere evidencia. [Compilación de b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/48941525758) · [Seguimiento histórico de QA externo](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/issues/10)

## 7. Elaboración de documentación técnica

Incorporé el Engineering Review grupal y contribuí a alinear requisitos, alcance y organización documental con el estado del sistema. La consolidación dejó reunidas referencias al esquema, la arquitectura y las pruebas, conservando los aportes de mis compañeros. [Incorporación del Engineering Review](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/0ccf939) · [Requisitos y alcance](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/76afdeb)

Después del corte `b235bfe`, coordiné con asistencia de IA la preparación del **Manual Técnico y de Despliegue**, que cubre arquitectura, esquema SQL, instalación, mantenimiento y recuperación. También preparé con asistencia de IA una **base técnica para el pitch de Leonor**, sin elaborar sus diapositivas. Ambos materiales se incorporan al repositorio junto con este informe. [Manual Técnico](../../documentacion/manual-tecnico/Manual_Tecnico_Despliegue.md) · [Base técnica del pitch](../../presentacion/BASE_TECNICA_PITCH.md)

## 8. Integración y colaboración con el equipo

Leonor implementó el esquema inicial y la primera versión de la conexión ADO.NET y aportó a la edición portátil y a la documentación. Jairo abrió e integró los PR #18 y #19, que incorporaron la renovación visual, la agenda por profesional, las fichas, los horarios y el asesor. Mi intervención sobre esos cambios fue coordinar la revisión posterior, priorizar las correcciones y autorizar la retirada de las ramas una vez confirmada su integración. [Esquema inicial de Leonor](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/ad04959) · [Primera conexión ADO.NET](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/4a67991) · [PR #18](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/18) · [PR #19](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/19)

## 9. Uso de herramientas de inteligencia artificial

Utilicé Codex para apoyar el análisis de errores, la preparación de cambios acotados, la ejecución de pruebas en bases temporales, la verificación de artefactos y la redacción técnica. Mi participación consistió en definir qué debía preservarse, reportar hallazgos, revisar los resultados y decidir cuándo autorizar cambios y publicaciones. Los commits firmados con mi identidad registran esos cambios en el repositorio. En este informe declaro la asistencia para que la autoría Git no se interprete como ejecución manual de todo el desarrollo o de todas las pruebas.

## 10. Aprendizajes y reflexión personal

Al revisar BARBER & BEAUTY aprendí que una compilación correcta solo cubre una parte de la validación. Durante mis pruebas manuales encontré el fallo de «Horarios y descansos» y reporté la versión, el archivo y la línea de la excepción. Revisé la corrección con tres criterios: que el diálogo abriera con y sin registros, que la tabla se actualizara al crear o quitar un bloqueo y que el sistema rechazara un bloqueo sobre una cita vigente sin modificarla. La reproducción controlada y esas comprobaciones se ejecutaron con asistencia de IA en una base temporal. Mi participación fue identificar el fallo, revisar los resultados y aprobar la corrección.

Ante un error similar, primero buscaría reproducirlo en la misma versión con datos ficticios. Después revisaría cuándo se incorpora la grilla al diálogo y en qué momento se generan sus columnas. Ese orden me permitiría comprobar la causa y decidir qué recorridos repetir antes de dar por resuelto el fallo. [Corrección de horarios](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe)

## 11. Conclusión y evidencias verificables

Mi aporte se concentró en consolidar el trabajo del equipo, reportar fallos y coordinar la estabilización y publicación de compilaciones verificables. La evidencia más representativa reúne la decisión sobre la relación cita–servicio, la integración documental, las correcciones supervisadas y el paquete de evaluación. La aceptación externa y la publicación de `v1.0.0` siguen pendientes.

- [Issue #13: relación cita–servicio](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/issues/13)
- [PR #17: consolidación de documentación y evidencias](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/17)
- [Estabilización RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/e6b0235) · [Instalador SQL único](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/517e9c7)
- [Corrección de concurrencia y ficha](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/acfe787) · [Corrección de horarios](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe)
