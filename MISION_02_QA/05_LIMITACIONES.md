# 05 — Registro de errores, limitaciones y pendientes

El registro muestra el alcance **real** del software para el Quality Assurance Day.

| Tema | Estado o limitación | Consecuencia |
|---|---|---|
| SQL Server | **Obligatorio** para leer y guardar datos | El EXE no funciona completamente sin una instancia accesible y configurada |
| Configuración | Debe adaptarse el `Data Source` a cada computadora | Otro equipo debe seguir la guía de instalación |
| Baja de clientes | No hay borrado físico de clientes; la política está pendiente de acordarse | No anunciar eliminación definitiva de clientes como disponible |
| Bajas de catálogos | Profesionales/servicios se desactivan y reactivan | Se conserva la integridad de citas pasadas |
| Eliminación de citas | Cancelación lógica | No se borran físicamente del historial |
| Instalador | No hay instalador MSI/Setup | Se ofrece ZIP con EXE y procedimiento de compilación |
| Acceso en red | No se ha validado una instalación multiusuario en red local para QA | No declarar puntos extra por red local |
| Plataforma | Solo Windows / .NET Framework 4.8 | No se ejecuta en macOS, Linux ni navegador |
| Alcance | Sin reservas web, pagos, facturación, notificaciones ni varias sucursales | Fuera del MVP actual |
| Validación externa | El equipo documentó pruebas internas; otro estudiante debe ejecutar la guía | Mantener esa comprobación como parte de QA |

## Errores encontrados

El equipo registró 47 pruebas aprobadas en la Misión 01 (ver `pruebas/casos-prueba/PLAN_DE_PRUEBAS.md`). Esto no significa que sea imposible descubrir errores nuevos.

Si un evaluador encuentra un defecto, debe abrir un **Issue**, incluyendo:
- Qué pantalla y operación estaba utilizando.
- Cómo reproducir el problema.
- Resultado esperado y observado.
- Captura (sin datos reales).
- Fecha y versión / commit utilizado.

No publicar contraseñas, credenciales privadas, conexiones personales ni datos reales.

**Pendientes de gestión del repositorio:** revisar y cerrar Issues de implementación que se hayan resuelto; conservar abiertos solo defectos o tareas verificables restantes.
