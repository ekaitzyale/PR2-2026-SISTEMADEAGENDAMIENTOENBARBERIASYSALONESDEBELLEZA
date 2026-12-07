# BARBER & BEAUTY — Modo local sin SQL Server

Esta **versión adicional independiente** reproduce el flujo principal del proyecto académico en Windows Forms: clientes, profesionales, servicios y citas, edición, desactivación de catálogos, cancelación de citas, prevención de solapamientos y guardado persistente **JSON local**. No requiere abrir SSMS, crear tablas ni configurar servidor.

**Importante:** conserva en el repositorio el sistema original SQL Server desarrollado por el equipo. La nueva interfaz local es una implementación alternativa para facilitar las pruebas sin SQL: no usa exactamente las mismas pantallas internas ni la misma base de datos del proyecto original. **Los datos de un modo NO se sincronizan automáticamente con el otro.**

## Descarga oficial

- [**BARBER_BEAUTY_PORTATIL_SIN_SQL.zip — descarga directa**](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip)
- [**Release v1.0.0-rc.2**](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2), con ambos ejecutables.
- [Versión original del equipo con SQL Server](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/EJECUTABLE_BARBER_BEAUTY_RC1.zip).

## Uso
1. Extraer `BARBER_BEAUTY_PORTATIL_SIN_SQL.zip`.
2. Abrir `BarberBeauty_SIN_SQL.exe` en Windows (requiere .NET Framework 4.8, componente habitualmente incluido en Windows actualizado).
3. Registrar un cliente, profesional y servicio. Después reservar una cita.
4. Cerrar y volver a abrir: verificar los registros.

Datos: `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`. Usa el botón **Carpeta de datos** para abrirla. Los datos no se eliminan al mover o extraer de nuevo el ZIP, y no se suben a GitHub.

La edición de citas vuelve a validar disponibilidad. Las citas canceladas no bloquean horarios. Las bajas de profesionales/servicios son lógicas; no está disponible borrar físicamente clientes para preservar integridad histórica.

Para utilizar el sistema original del equipo con SQL Server, descarga el ZIP original desde la misma Release RC2 y sigue [MISION_02_QA](../../MISION_02_QA/README.md). La versión original RC1 sigue disponible sin modificar.

**QA:** compilación automática no certifica ejecución en un equipo Windows. Probar apertura, registros, reinicio y conflictos de horarios antes de anunciar verificación externa. No almacena contraseñas.
