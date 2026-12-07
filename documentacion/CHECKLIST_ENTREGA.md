# Checklist de preparación del repositorio y entrega

Este checklist organiza los elementos que el equipo debe revisar según la consigna y los criterios de organización compartidos. No reemplaza la rúbrica oficial ni asigna puntajes; antes de entregar, contrastar cada punto con las instrucciones vigentes del docente.

## Estado de publicaciones RC1/RC2 (6 de diciembre de 2026)

- [x] [Release RC1 — aplicación original SQL](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1) y ZIP `EJECUTABLE_BARBER_BEAUTY_RC1.zip`.
- [x] [Release RC2 — ejecutable SQL + versión alternativa local](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2), con dos ZIP visibles.
- [x] README y guía de QA enlazan ambas modalidades y especifican cuál necesita SQL.
- [x] Compilación automática correcta de la versión original y del ejecutable local.
- [ ] Prueba manual en Windows de la versión **local**: crear registros, cerrar/reabrir, validar cruces.
- [ ] Prueba externa en otro equipo de la versión **SQL**: instalación, permisos, persistencia y capturas.
- [ ] Confirmar con el docente que el modo alternativo se ofrece como **facilitador de QA**, no como sustituto del SQL Server exigido en el trabajo grupal.

## 1. Repositorio y organización

| Elemento | Estado | Observación |
|---|---|---|
| README principal | Preparado | Incluye problema, objetivo, usuarios, equipo, tecnologías, estado e instrucciones. |
| `.gitignore` y `.editorconfig` | Presentes | Excluyen archivos generados y definen formato. |
| `documentacion/` | Preparada | Visión, requisitos, arquitectura, modelo de datos, planificación, informe y cuestionario. |
| `equipo/` | Preparada | Integrantes y responsabilidades consolidados. |
| `entregables/` | Preparada | Reservada para versiones finales. |
| `presentacion/` | Presente | Revisar y exportar la versión final solicitada. |
| `pruebas/` | Preparada | Plan presente; faltan resultados ejecutados. |
| `scripts/` | Reservada | No hay automatizaciones auxiliares todavía. |
| `sistema/` | Presente | Código original SQL Server, scripts y proyecto local alternativo JSON. |
| `.github/ISSUE_TEMPLATE/` | Presente | Formularios de error y tarea, y plantilla de propuesta de mejora. |
| `.github/pull_request_template.md` | Presente | Lista de comprobación para revisiones. |
| `.github/CODEOWNERS` | Presente | Responsable de revisión configurado. |
| `.github/workflows/` | Preparada | Flujo de compilación automatizada añadido en esta rama. |
| `CONTRIBUTING.md`, `CHANGELOG.md`, `SECURITY.md`, `LICENSE` | Presentes | Mantenerlos actualizados. |

## 2. Documentación del proyecto

- [ ] Confirmar requisitos y alcance con el docente.
- [ ] Incorporar evidencia primaria y anonimizada de entrevistas/observación.
- [ ] Verificar el modelo de un servicio por cita con la migración 02.
- [ ] Mantener arquitectura y modelo de datos alineados con el script SQL.
- [ ] Actualizar cronograma con fechas reales y responsables.
- [ ] Completar manual de usuario/técnico si lo solicita la consigna.
- [ ] Revisar que la presentación describa el estado real, no funciones futuras como terminadas.

## 3. Aplicación y base de datos

- [ ] Abrir y compilar la solución en Visual Studio 2022 con .NET Framework 4.8.
- [ ] Ejecutar 01 y 02 en una base limpia y comprobar 02 sobre una base anterior.
- [ ] Confirmar las cuatro tablas: CLIENTE, PROFESIONAL, SERVICIO y CITA.
- [ ] Verificar la conexión desde la versión actual de la aplicación.
- [ ] Probar las altas y consultas de clientes, profesionales y servicios.
- [ ] Probar agenda, modificación, cancelación y regla de solapamiento.
- [ ] Probar guardado y consulta del servicio y edición de citas heredadas.
- [ ] Confirmar que las consultas usan parámetros.
- [ ] Revisar manejo de errores y configuración local.

## 4. Pruebas y evidencias

- [ ] Ejecutar todos los casos de `pruebas/casos-prueba/PLAN_DE_PRUEBAS.md`.
- [ ] Registrar fecha, commit, responsable, resultado observado y estado.
- [ ] Adjuntar capturas actuales en `pruebas/evidencias/`.
- [ ] No incluir credenciales ni datos personales reales.
- [ ] Repetir la prueba de conexión, porque la captura disponible corresponde a una interfaz anterior.
- [ ] Corregir fallos y repetir pruebas de regresión.

## 5. Control de versiones y entrega

- [ ] Usar ramas para cambios y Pull Requests revisados.
- [ ] Mantener commits descriptivos.
- [ ] Revisar el diff antes de integrar a `main`.
- [ ] Confirmar que no se subieron `.vs`, `bin`, `obj`, secretos o archivos temporales.
- [ ] Verificar enlaces y pasos de instalación desde una copia limpia del repositorio.
- [ ] Preparar los archivos finales en `entregables/` solo cuando estén revisados.
- [ ] Subir al Moodle la presentación y los demás archivos que el docente solicite, además de mantener actualizado GitHub.

## 6. Estado de la entrega

La aplicación incorpora catálogos y gestión de citas. La entrega requiere ejecutar las pruebas funcionales, registrar los resultados y confirmar el alcance pendiente con el docente.
