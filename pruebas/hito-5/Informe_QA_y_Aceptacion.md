# QA & Acceptance Report — Hito 5
Equipo Virus · Barber & Beauty · Programación II · 13/12/2026

Este informe conserva el corte de evaluación del 13/12/2026. El [video de demostración](../../entregables/Video_Demostracion.md), el [informe individual de Jairo](../../entregables/contribuciones-individuales/Jairo_Rodriguez.md) y la [versión oficial v1.0.0](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0) se publicaron después de ese corte.

## Alcance y versión
Consolidación grupal documental del paquete b235bfe, no una nueva ejecución de pruebas. SHA-256 del ZIP de referencia: `4d3b54d8f065415c7edb9af823467cf758706fb31285f1e3a9dfb8dd65f584ec`. Se evalúan catálogos, citas, agenda, ficha, horarios, bloqueos, persistencia, instalación e integración SQL. El asesor externo es opcional.

## Resultados
| Estado | Casos |
|---|---:|
| Aprobada | 30 |
| Parcial | 20 |
| Pendiente | 10 |
| Excluida | 1 |
| Total | 61 |

La [matriz consolidada](MATRIZ_QA_CONSOLIDADA.csv) contiene escenario, esperado, obtenido, estado, evidencia, versión y observaciones complementarias declaradas por Leonor. Se conserva la clasificación técnica de la [matriz de referencia](MATRIZ_QA_HITO5_b235bfe.csv): no se promueven casos sin evidencia suficiente. No equivale a 61 pruebas aprobadas.

## Ensayos y correcciones
| Escenario | Esperado | Obtenido |
|---|---|---|
| Instalación y reejecución SQL | Esquema íntegro y datos preservados | Seis tablas, cinco FK, función de tabla y fila ficticia preservada |
| Reconexión | Aviso y recuperación | Agenda y Clientes recuperaron datos tras volver ONLINE la base temporal |
| Concurrencia | Una sola reserva incompatible guardada | Dos procesos de ensayo: Guardada y HorarioOcupado; una fila; variante visual pendiente |
| Restauración y migración | Copia íntegra y esquema actualizado | Restauración aislada, comprobaciones DBCC y conteos conservados |
| Ficha e historial | Apertura y listado correcto | Corrección de inicialización de grilla; historial vacío y con citas verificados |
| Horarios y bloqueos | Abrir, editar y rechazar bloqueo incompatible | Fallo reproducido en acfe787 y corregido en b235bfe equivalente local |
| Estado obsoleto | Rechazar cambios sobre turno modificado | Ruta de persistencia rechazó copia obsoleta |

Evidencias: [ensayos técnicos locales](ENSAYOS_TECNICOS_LOCALES.md), [registros y capturas](evidencias). Correcciones de código: [acfe787](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/acfe787d57794aaa14e94f15797800b3ac03ffc4) y [b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe780aa3ed3140b747f2329bdc4602ca672).

## Aceptación funcional declarada por Leonor
Según su [informe individual en PR 20](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/pull/20), observó registro y edición de catálogos, precio de corte de Bs 50 a Bs 60, registro y reprogramación de cita a las 18:00, vistas lista/calendario, advertencia de horario ocupado, estados Llegó/Atendida/Cancelada/Ausente, apertura y mensaje de WhatsApp con envío manual (recepción no verificada), maximización/restauración y navegación Tab, foto y consentimiento del asesor sin generación. No se adjuntaron aquí las capturas originales ni se confirmó la versión exacta de esa ejecución. Se registran como declaraciones complementarias, no como pruebas independientes verificadas. El envío manual no acredita el escenario de borrador sin envío.

## Limitaciones y aceptación
Pendientes: instalación en segundo Windows acreditada, resolución/DPI reales, variantes de validación y edición, persistencia tras reapertura en prueba externa, concurrencia mediante dos ventanas y botones Guardar, interrupción real de red/servicio y, si se utiliza, conexión remota segura. La creación/eliminación de bloqueos por fecha no fue verificada concluyentemente por Leonor, aunque existe evidencia local. No se realizaron consultas pagadas ni envío de fotos al asesor en la ronda técnica; RC2-14 excluida. La matriz enumera cada variante pendiente.

**Dictamen:** aceptación técnica local parcial, con evidencia favorable para funciones principales. No se certifica aceptación externa completa ni se declara aprobada la totalidad de escenarios. La publicación de v1.0.0 corresponde al responsable de release tras revisar riesgos y pendientes.

## Trazabilidad y cierre
Fuentes: matriz y ensayos publicados en main, informe de Leonor en PR 20 y documentación técnica del equipo. Consolidación realizada por Ekaitz con asistencia de IA; no atribuye nuevas ejecuciones ni autoría a Jairo. Queda solicitar evidencias originales y resultados externos, enlace de video demo e informe individual de Jairo. Actualizar la matriz solo cuando existan resultados comprobables.
