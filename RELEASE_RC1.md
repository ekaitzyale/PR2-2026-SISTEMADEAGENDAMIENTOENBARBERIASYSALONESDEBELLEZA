# BARBER & BEAUTY — Release Candidate RC1

**Versión:** `v1.0.0-rc.1`  
**Proyecto semestral:** Sistema de Agendamiento y Gestión para Barberías y Salones de Belleza  
**Equipo Virus · UNIFRANZ · Software Engineering Bootcamp 2026**

## Descargar y ejecutar

**[Descargar ejecutable Windows RC1 — EJECUTABLE_BARBER_BEAUTY_RC1.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/EJECUTABLE_BARBER_BEAUTY_RC1.zip)**

1. Descarga el ZIP desde la sección **Assets**, descomprímelo y abre la carpeta extraída.
2. Antes de abrir el programa, prepara **SQL Server** con `SQL/01_Crear_Base_Datos.sql` y después `SQL/02_Agregar_Servicio_A_Citas.sql`.
3. Edita `SistemaAgendamiento.exe.config` (junto al EXE): cambia **Data Source** por el nombre de tu instancia de SQL Server, sin incluir contraseñas reales.
4. Ejecuta **`SistemaAgendamiento.exe`** en Windows con .NET Framework 4.8.

**No requiere Visual Studio para ejecutarse**, pero sí **SQL Server configurado y accesible**. La carpeta `INSTRUCCIONES` contiene la guía paso a paso, datos ficticios, plan QA y compilación alternativa.

## Funcionalidades disponibles

- Pantalla de bienvenida, menú y panel principal con indicadores.
- Clientes: registro, consulta, búsqueda y edición.
- Profesionales: registro, consulta, edición, activación y desactivación.
- Servicios: registro, consulta, edición, activación y desactivación.
- Citas: registro, consulta, filtros por fecha y profesional, edición y cancelación.
- Validación de horarios para evitar citas superpuestas de un mismo profesional.
- Persistencia de información en SQL Server mediante ADO.NET.

## Mejoras y pruebas

- Correcciones de errores funcionales, visuales y validaciones.
- Mejora del diseño de la agenda y los catálogos.
- Código actualizado en `main` y compilación Windows Release comprobada mediante GitHub Actions.
- **47 pruebas internas aprobadas, según el plan de pruebas registrado por el equipo**. Esto no sustituye una prueba independiente de QA.
- Guía de instalación, scripts SQL, ejecutable y datos ficticios reunidos en un mismo paquete.

## Limitaciones técnicas conocidas

- El programa necesita SQL Server y una instancia configurada; no incluye una base local autónoma.
- Solo Windows con .NET Framework 4.8.
- Eliminar físicamente clientes no está implementado; se debe definir una política. Profesionales y servicios se desactivan y las citas se cancelan para conservar historial.
- No se incluye instalador tradicional ni se ha validado una ejecución multiusuario por red local.
- Reservas web, pagos, notificaciones, inventario y facturación están fuera del alcance de esta versión.
- Las pruebas de instalación por otro estudiante corresponden al Quality Assurance Day.

## Documentación

[Guía QA — Misión 02](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/main/MISION_02_QA) · [README principal](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA) · [Plan de pruebas](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/main/pruebas/casos-prueba/PLAN_DE_PRUEBAS.md) · [Issues](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/issues)

**Esta es la primera versión candidata destinada a pruebas externas.**
