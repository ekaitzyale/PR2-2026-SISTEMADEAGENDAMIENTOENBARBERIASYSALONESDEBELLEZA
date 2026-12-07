# BARBER & BEAUTY — Release Candidate RC1

**Versión oficial para Quality Assurance Day: `v1.0.0-rc.1`**

**[Descargar ejecutable: BARBER_BEAUTY_RC1_WINDOWS.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip)**

**El programa guarda datos de forma persistente en un archivo JSON local; no necesita instalar SQL Server.**

Extrae el ZIP y abre **`BarberBeauty.exe`** en Windows con .NET Framework 4.8. No necesita SQL Server ni SSMS.

## Funcionalidades disponibles
- Alta, consulta y edición de clientes, profesionales y servicios.
- Activación y desactivación de profesionales y servicios.
- Registro, consulta, modificación y cancelación de citas.
- Verificación de disponibilidad para evitar horarios superpuestos.
- Guardado y recuperación local mediante archivo JSON.

## Mejoras realizadas
- Ejecutable directo para Windows sin configurar servidor SQL.
- Validaciones de nombre, teléfono, duración, precio y horarios.
- Documentación de instalación, datos de prueba y procedimientos QA.
- Compilación automática del paquete Windows en GitHub Actions.

## Limitaciones conocidas
- **Este ejecutable conserva los formularios y el diseño original del equipo**, con las mismas pantallas visuales del sistema original, pero con guardado JSON en lugar de consultas SQL. El código original sigue en `sistema/codigo/`, pero el ZIP no demuestra la integración SQL.
- Los datos se guardan solo en `%LOCALAPPDATA%\BarberBeautyRC2\datos.json` y no se sincronizan con SQL Server ni entre computadoras.
- Solo funciona en Windows con .NET Framework 4.8; sin instalador MSI ni aplicación web.
- Las citas se cancelan sin borrarlas y los clientes no tienen eliminación física.
- **Queda pendiente la prueba de ejecución y persistencia en otra computadora**. Una compilación exitosa no sustituye esa verificación.

[README e instalación](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA) · [Guía QA](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/main/MISION_02_QA) · [Código local](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/main/sistema/portatil)
