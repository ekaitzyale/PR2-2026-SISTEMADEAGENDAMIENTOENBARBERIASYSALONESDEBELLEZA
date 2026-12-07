# Plan de pruebas del sistema

**Estado:** ejecución final de la MISIÓN 01 registrada en la sección 4.
**Datos de prueba:** usar registros ficticios.

## 1. Objetivo

Comprobar que las funciones principales cumplen los requisitos, que los datos se guardan correctamente y que no se permiten citas superpuestas del mismo profesional.

## 2. Estrategia

- **Funcionales:** registrar, consultar, modificar y cancelar.
- **Validación:** campos vacíos, duración inválida, precio negativo y fecha/hora incorrecta.
- **Reglas de negocio:** horario libre, solapamiento, cita cancelada y profesional distinto.
- **Persistencia:** comprobar que los datos se conservan en SQL Server.
- **Integración:** formularios, lógica de negocio y base de datos funcionando juntos.
- **Regresión:** repetir pruebas importantes después de corregir errores.

## 3. Casos de prueba

| ID | Caso | Acción/condición | Resultado esperado | Resultado MISIÓN 01 |
|---|---|---|---|---|
| CP-01 | Cliente válido | Guardar nombre y teléfono ficticios válidos | Se guarda y aparece en la lista | Aprobado |
| CP-02 | Cliente sin nombre | Dejar el nombre vacío y guardar | No se guarda; mensaje claro | Aprobado |
| CP-03 | Servicio válido | Guardar nombre, duración positiva y precio válido | Se guarda | Aprobado |
| CP-04 | Duración inválida | Intentar guardar duración cero o negativa | Se rechaza | Aprobado |
| CP-05 | Horario libre | Crear cita sin otra que se cruce para el profesional | Se guarda y aparece en agenda | Aprobado |
| CP-06 | Solapamiento parcial | Existente 10:00–10:30; nueva 10:20–10:50, mismo profesional | Se rechaza la nueva cita | Aprobado |
| CP-07 | Otro profesional | Mismo intervalo, pero profesional distinto | Se acepta si los demás datos son válidos | Aprobado |
| CP-08 | Citas consecutivas | Existente 10:00–10:30; nueva 10:30–11:00 | Se acepta si no hay otra restricción | Aprobado |
| CP-09 | Cita cancelada | Cancelar cita y reservar su intervalo | Cancelada no bloquea, según regla acordada | Aprobado |
| CP-10 | Modificación a ocupado | Cambiar una cita a intervalo que se cruza con otra | Cambio rechazado; datos anteriores conservados | Aprobado |
| CP-11 | Persistencia | Guardar cita y consultar nuevamente | La cita sigue registrada | Aprobado |
| CP-12 | Error de conexión | Dejar una base aislada fuera de línea y abrir el listado; volver a ponerla en línea | Se informa el fallo sin exponer datos técnicos. La agenda abre al recuperar la conexión | Aprobado |
| CP-13 | Entrada con caracteres especiales | Introducir caracteres especiales en un campo de texto de alta | Se trata como dato; no ejecuta SQL arbitrario | Aprobado |
| CP-14 | Cita incompleta | Omitir por separado cliente, profesional y servicio | Se rechazan los tres guardados y la selección vacía se conserva | Aprobado |
| CP-15 | Instalación limpia | Ejecutar 01 y 02 en orden y abrir la agenda | Se crean las cuatro tablas, la columna y su FK. La agenda carga sin error | Aprobado |
| CP-16 | Migración de citas heredadas | Crear una cita con el esquema anterior sin `IdServicio`, ejecutar dos veces el instalador unificado y consultar la cita | Se conserva la cita con servicio nulo. Se puede editar al seleccionar un servicio activo | Aprobado |
| CP-17 | Dos reservas concurrentes | Desde dos procesos WinForms, guardar el mismo intervalo para un profesional | Solo una reserva queda guardada y el otro proceso informa que el horario está ocupado | Aprobado |
| CP-18 | Navegación y filtros | Abrir catálogos, cambiar día mediante el calendario y escoger profesional | La agenda refleja el día y el profesional seleccionados | Aprobado |
| CP-19 | Catálogo desactivado | Abrir una cita cuya referencia de servicio o profesional se desactivó después de reservar | La agenda conserva la cita. El formulario exige selecciones activas antes de guardar cambios | Aprobado |

### Regresión de los hallazgos de la MISIÓN 01

| ID | Caso | Acción/condición | Resultado esperado | Resultado MISIÓN 01 |
|---|---|---|---|---|
| CP-20 | Longitudes y precisión | Probar el límite y un valor superior en nombres de los tres catálogos, teléfono, correo y especialidad. Probar un precio con más de dos decimales significativos | Se conserva el valor válido completo. Un valor excesivo o con precisión fuera de rango se rechaza antes de guardarlo | Aprobado |
| CP-21 | Reprogramar al pasado | Mover al pasado una cita futura. Consultar una cita histórica y comprobar que su inicio queda intacto | Se rechaza la reprogramación y se conserva el horario original. La consulta histórica sigue disponible | Aprobado |
| CP-22 | Cita que cruza medianoche | Guardar una cita de 23:45 a 00:15. Consultar ambos días e intentar una cita a las 00:05 con el mismo profesional | La cita aparece ambos días y el solapamiento se rechaza. Una cita que termina a las 00:00 no aparece en el día siguiente | Aprobado |
| CP-23 | Guardado lento y repetido | Retener el bloqueo SQL del profesional ficticio temporalmente y pulsar Guardar dos veces | Una sola cita persistida. La interfaz procesó un evento a los 60 ms durante un guardado de 2.576 ms | Aprobado |
| CP-24 | Formato de teléfono | Probar `abc`, `70#123456`, `70123456` y `+591 (7) 012-3456` | Se rechazan letras y símbolos ajenos al formato. Los formatos válidos se guardan íntegros | Aprobado |
| CP-25 | Aviso de coincidencia | Registrar el mismo nombre con el mismo teléfono y separadores distintos. Probar rechazar y confirmar la segunda ficha. Probar otro nombre con ese teléfono | Se muestra el aviso solo para la coincidencia. Sin confirmación no se inserta y se admiten teléfonos compartidos | Aprobado |

### Operaciones de catálogo de la MISIÓN 01

| ID | Caso | Acción/condición | Resultado observado | Resultado MISIÓN 01 |
|---|---|---|---|---|
| CP-26 | Buscar clientes | Buscar por nombre parcial con caracteres literales y por teléfono parcial con separadores. Consultar un valor inexistente y limpiar el campo | Las búsquedas encontraron la ficha correcta, el término inexistente devolvió un listado vacío y limpiar restauró el listado | Aprobado |
| CP-27 | Modificar cliente | Abrir el editor desde el listado y cambiar nombre, teléfono y correo | Se precargaron los datos. La ficha conservó su ID y la cita siguió visible con el nombre actualizado | Aprobado |
| CP-28 | Validar edición de cliente | Probar teléfono inválido, coincidencia con otra ficha y una edición basada en datos que otro operador cambió. Repetir la coincidencia confirmándola | Se rechazaron los datos inválidos, se pidió confirmación y se conservó el cambio concurrente. La coincidencia confirmada se guardó | Aprobado |
| CP-29 | Modificar profesional | Cambiar nombre y especialidad desde el editor. Probar especialidad vacía | Se actualizaron ambos campos y se rechazó la especialidad vacía. La cita mantuvo su profesional | Aprobado |
| CP-30 | Modificar servicio | Cambiar nombre, precio y duración de 30 a 45 minutos. Probar duración cero y editar una reserva anterior con el mismo servicio | Se guardaron los cambios válidos y se rechazó duración cero. La reserva anterior mantuvo 30 minutos y una nueva usó 45 | Aprobado |
| CP-31 | Desactivar y reactivar catálogos | Declinar la confirmación, desactivar y reactivar un profesional y un servicio vinculados a una cita | Declinar conservó el estado. Al desactivar se retiraron de la selección sin borrar la cita ni sus referencias. Al reactivar se ofrecieron nuevamente | Aprobado |
| CP-32 | Cambio de catálogo con una cita abierta | Desactivar el profesional o el servicio después de abrir el formulario. Cambiar la duración antes de guardar otro borrador | Las tres operaciones se rechazaron con un aviso. El borrador se pudo revisar sin crear una cita con datos obsoletos | Aprobado |
| CP-33 | Cancelar edición y operar sin selección | Cerrar el editor tras cambiar un campo. Intentar editar y cambiar estado sin elegir una fila | Cerrar descartó los cambios. Ambos controles pidieron seleccionar un registro | Aprobado |

## 4. Registro de ejecución

- **Fecha:** 6 de diciembre de 2026.
- **Responsable:** Codex, a solicitud del equipo.
- **Versión:** base de `main` `6084722` con los cambios locales de estabilización y catálogo, sin commit.
- **Entorno:** Windows Forms y .NET Framework 4.8 en Release, con SQL Server Express local y datos ficticios.

| Conjunto | Ejecutados | Aprobados | Fallidos |
|---|---:|---:|---:|
| Regresión anterior, incluidos CP-01 a CP-25 y los 14 escenarios complementarios | 39 | 39 | 0 |
| Operaciones nuevas, CP-26 a CP-33 | 8 | 8 | 0 |
| **Total** | **47** | **47** | **0** |

Los 14 escenarios complementarios de la regresión fueron bienvenida y cierre, correo inválido, alta y listado de profesionales, especialidad vacía, precios inválidos, edición válida de citas, alta de una cita pasada, indicadores, navegación rápida, redimensionamiento al mínimo, rechazo por clave foránea, profesional desactivado, reconexión del catálogo aislado y conservación del horario histórico. Todos aprobaron. Los seis hallazgos de la auditoría anterior están incluidos una sola vez en el total mediante CP-20 a CP-25.

La prueba de WinForms y SQL Server usó respuestas controladas para los diálogos en una copia temporal. Se verificaron aparte el arranque y cierre, la instalación, la doble migración y el fallo y recuperación de conexión con el ejecutable Release sin esa instrumentación. También compiló en Release una copia con solo los cambios recomendados para publicación y la configuración oficial del repositorio.

Se retiraron los registros ficticios y las bases aisladas de prueba. Las pruebas de carga representativa y otros DPI o monitores quedan pendientes y no forman parte del total. La baja de clientes queda fuera de esta ejecución hasta definir su política.

## 5. Evidencias

Guardar las capturas según el [índice de evidencias](../evidencias/README.md), con un nombre asociado al caso y sin datos personales reales ni credenciales.
