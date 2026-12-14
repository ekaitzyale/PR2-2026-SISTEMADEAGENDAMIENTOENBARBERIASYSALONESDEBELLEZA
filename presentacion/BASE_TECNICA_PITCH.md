# Base técnica para el pitch

**BARBER & BEAUTY | Equipo Virus | Hito 5**  
Material de apoyo para Leonor Alejandra Almanza Arroyo. Referencia técnica: [commit b235bfe](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/commit/b235bfe780aa3ed3140b747f2329bdc4602ca672).

[Presentación Demo Day (PDF)](Barber_Beauty_Demo_Day.pdf) · [Archivo editable (PowerPoint)](Barber_Beauty_Demo_Day.pptx)

## Qué mostrar

BARBER & BEAUTY organiza la agenda de una barbería o salón desde una aplicación de escritorio. El recorrido más representativo es elegir cliente, profesional y servicio, seleccionar un hueco y confirmar la cita. La agenda visual guía la selección. Al guardar, el sistema vuelve a comprobar duración, horario, descansos, bloqueos y cruces con otras reservas.

1. Abrir Agenda y señalar las columnas por profesional.
2. Crear un turno con datos ficticios y mostrarlo en la agenda.
3. Intentar reservar un intervalo superpuesto para el mismo profesional y mostrar el rechazo. Una cita consecutiva puede empezar cuando termina la anterior.
4. Abrir la ficha del cliente y mostrar el historial y la opción de repetir una visita. Si el tiempo lo permite, mostrar un bloqueo rechazado por coincidir con una cita vigente.

## Arquitectura y tecnologías

- Cliente Windows Forms en C# sobre .NET Framework 4.8, con Visual Studio/MSBuild y compilación en GitHub Actions.
- SQL Server mantiene los datos. ADO.NET con `System.Data.SqlClient` conecta el cliente al motor y usa parámetros tipados.
- `FrmMenu` contiene la navegación, la agenda y los catálogos. `FrmCita` valida y guarda reservas. `ConexionBD` comparte la creación de conexiones y del bloqueo de agenda.
- Parte de la lógica y de las consultas está en los formularios. La extracción de capas independientes y una versión web son ideas futuras.

[Diagrama de arquitectura](../documentacion/manual-tecnico/recursos/arquitectura.png) · [Manual técnico](../documentacion/manual-tecnico/Manual_Tecnico_Despliegue.md)

## POO y datos

| Concepto | Ejemplo concreto que se puede explicar |
|---|---|
| Herencia y polimorfismo | Los formularios derivan de `Form`. `EntradaConLimite` deriva de `TextBox` y sobrescribe `WndProc`. `Estilo.Portada` sobrescribe el dibujo del fondo de `Panel`. |
| Encapsulamiento y composición | Los formularios agrupan controles y mantienen su estado en campos privados. `ConexionBD.ObtenerConexion` concentra la lectura de configuración. |
| Seis tablas | `CLIENTE`, `PROFESIONAL`, `SERVICIO`, `CITA`, `HORARIO_PROFESIONAL` y `BLOQUEO_AGENDA`. Una cita relaciona cliente, profesional y, cuando corresponde, un servicio. |
| Integridad | Claves foráneas, estados permitidos, duraciones y rangos válidos. El servicio puede ser nulo en citas heredadas. El instalador unificado conserva esos registros. |

[Diagrama entidad-relación](../documentacion/manual-tecnico/recursos/modelo-er.png) · [Modelo documentado](../documentacion/modelo-de-datos.md)

## Decisiones y problemas solucionados

- **Evitar solapamientos.** La reserva valida el intervalo en una transacción serializable con un bloqueo exclusivo por profesional. Los bloqueos de agenda comparten ese mecanismo y rechazan intervalos con citas vigentes.
- **Proteger ediciones simultáneas.** Si cambió una cita después de abrir su detalle, la actualización verifica los valores originales y puede pedir volver a abrirla.
- **Conservar historial.** Las cancelaciones y ausencias liberan el horario mediante el estado. Profesionales y servicios se desactivan conservando sus referencias.
- **Inicialización de grillas.** Se corrigió la apertura de Ficha e historial y, en `b235bfe`, Horarios y descansos. En ambos diálogos el enlace ocurre con la grilla incorporada al contenedor antes de configurar las columnas autogeneradas.

## Límites para la defensa

- Requiere Windows y una instancia SQL Server accesible. El alcance actual no incluye web, facturación, inventario, baja de clientes ni perfiles de acceso internos.
- WhatsApp abre un borrador. El envío queda a cargo del operador. El asesor con OpenAI es opcional y requiere clave, consentimiento y conexión externa. La demostración principal puede realizarse sin ambas integraciones.
- La compilación y el empaquetado de `b235bfe` pasaron en Actions. La matriz reúne 61 escenarios de distintas rondas, con 30 aprobados, 20 parciales, 10 pendientes y 1 excluido. El equipo aún debe registrar la aceptación en otro equipo Windows.
- La ronda local verificó instalación y reejecución, restauración y migración con integridad, y recuperación de Agenda y Clientes después de una pérdida de acceso a la base temporal. Dos procesos confirmaron que solo una reserva incompatible se guardó. Sigue pendiente repetir la carrera desde los botones de ambas ventanas.
- Para la exposición comercial, usar los supuestos en bolivianos y el esquema de piloto del [análisis de costos y viabilidad](COSTOS_Y_VIABILIDAD.md).
- Presentar `b235bfe` como compilación de evaluación posterior a RC2. La [versión oficial v1.0.0](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0) tiene su propio paquete y notas de publicación.

[Compilación verificada](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/48941525758) · [Empaquetado verificado](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions/runs/48941525761)
