# BARBER & BEAUTY — Ejecutable SIN SQL Server

**Descarga única:** [**BARBER_BEAUTY_PORTATIL_SIN_SQL.zip**](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip)

**Archivo para ejecutar:** `BarberBeauty_SIN_SQL.exe`

## Instrucciones
1. Descarga el ZIP, haz clic derecho y elige **Extraer todo**.
2. Abre `BarberBeauty_SIN_SQL.exe` en Windows con .NET Framework 4.8.
3. Registra clientes, profesionales, servicios y citas.
4. Cierra y reabre para comprobar el guardado en JSON local (`%LOCALAPPDATA%\BarberBeautyRC2\datos.json`).

**No hace falta SQL Server, SSMS, ejecutar scripts SQL ni configurar conexión.**

La versión descargable es una **interfaz local alternativa**, no la misma aplicación SQL Server desarrollada originalmente por el equipo. El código SQL/ADO.NET original sigue en `sistema/codigo/`, sin eliminarlo, pero no se distribuye como otro ejecutable y sus datos no se sincronizan.

**Estado:** compilación satisfactoria en GitHub Actions. **Pendiente:** pruebas manuales de ejecución y persistencia en otra computadora Windows. Para demostrar SQL Server como requisito académico, el modo local no es suficiente.

[README general](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA) · [Guía de pruebas](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/main/MISION_02_QA) · [Código local](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/main/sistema/portatil)
