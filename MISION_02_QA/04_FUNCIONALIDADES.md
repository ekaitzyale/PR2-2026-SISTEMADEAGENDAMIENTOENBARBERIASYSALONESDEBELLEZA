# 04 — Funcionalidades disponibles

**Sistema de Agendamiento y Gestión para Barberías y Salones de Belleza** (BARBER & BEAUTY)

**Las funcionalidades detalladas a continuación describen la aplicación ORIGINAL con SQL Server.** La [Release RC2](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2) incluye adicionalmente un **modo local alternativo** con [funcionalidades y limitaciones propias](../sistema/portatil/README.md), que no usa las mismas pantallas ni el mismo almacenamiento.

Aplicación de escritorio en **C#, Windows Forms, .NET Framework 4.8 y SQL Server**, diseñada para facilitar el trabajo de recepción de barberías y salones.

## Módulos

**1. Bienvenida y panel principal.** Pantalla inicial, navegación por secciones, indicadores de clientes, profesionales, servicios activos y citas programadas.

**2. Clientes.** Registrar, consultar, buscar por nombre o teléfono y modificar datos. Hay validaciones de teléfono, campos vacíos y coincidencias.

**3. Profesionales.** Registrar y consultar barberos/estilistas, editar nombre o especialidad y activar o desactivar sin borrar sus citas anteriores.

**4. Servicios.** Registrar, consultar y editar servicios, duración y precio; activar o desactivar servicios conservando el historial.

**5. Citas y agenda.** Registrar, consultar, filtrar por fecha/profesional, modificar o cancelar citas, vinculando cliente, profesional y servicio.

**6. Prevención de solapamientos.** Rechaza citas que se cruzan para un mismo profesional y admite reservas simultáneas de profesionales distintos cuando están disponibles.

**7. Persistencia SQL Server.** Los datos se almacenan y consultan desde SQL Server mediante consultas ADO.NET parametrizadas.

## Operaciones CRUD

| Entidad | Crear | Consultar | Actualizar | Eliminar / acción equivalente |
|---|---|---|---|---|
| Cliente | Sí | Sí | Sí | Baja física no incluida: política pendiente |
| Profesional | Sí | Sí | Sí | Activar/desactivar (baja lógica) |
| Servicio | Sí | Sí | Sí | Activar/desactivar (baja lógica) |
| Cita | Sí | Sí | Sí | Cancelar (conserva historial) |

## Interfaz

Tema oscuro con acentos dorados, panel principal, catálogos y agenda. No hay interfaz web ni aplicación móvil. La finalidad es apoyar la recepción del establecimiento.

**Fuera del alcance de esta versión:** pagos en línea, notificaciones automáticas, inventario comercial, facturación y reservas desde celulares.
