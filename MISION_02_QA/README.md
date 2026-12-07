# Misión 02 — Evaluación del ejecutable BARBER & BEAUTY sin SQL

La descarga publicada para evaluadores es **[BARBER_BEAUTY_RC1_WINDOWS.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip)** en la [Release RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1). Solo se distribuye esta modalidad.

**Nombre que debes abrir:** `BarberBeauty.exe`. Requiere Windows y .NET Framework 4.8; **no requiere SQL Server ni SSMS**.

## Preparación y QA
1. Descarga y descomprime el ZIP.
2. Abre `BarberBeauty.exe`.
3. Usa los [datos ficticios](03_DATOS_DE_PRUEBA.md) para crear cliente, profesional y servicio.
4. Programa una cita y comprueba que se rechaza una segunda cita superpuesta del mismo profesional.
5. Cierra el programa y vuelve a abrirlo; verifica que los registros siguen ahí.
6. Documenta el resultado en la [lista QA](06_LISTA_DE_PRUEBAS_QA.md).

### Documentos
- [Instalación y uso del ejecutable sin SQL](01_INSTALACION_CONFIGURACION_EJECUCION.md)
- [Descarga y compilación](02_EJECUTABLE_Y_COMPILACION.md)
- [Datos ficticios](03_DATOS_DE_PRUEBA.md)
- [Funciones](04_FUNCIONALIDADES.md)
- [Limitaciones](05_LIMITACIONES.md)
- [Pruebas QA](06_LISTA_DE_PRUEBAS_QA.md)

**Importante:** el código SQL/ADO.NET original del equipo se conserva en el repositorio, y este ZIP conserva los formularios originales usando JSON local; la prueba de funcionamiento en JSON no sustituye la prueba de integración SQL.
