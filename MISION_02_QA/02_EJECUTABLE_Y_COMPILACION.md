# 02 — Ejecutable y procedimiento de compilación

La consigna admite cualquiera de estos dos medios. Para facilitar QA, preparamos los **dos**.

## Elegir la versión correcta

- **Sin SQL Server:** [BARBER_BEAUTY_PORTATIL_SIN_SQL.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip), ejecuta `BarberBeauty_SIN_SQL.exe`. Es una implementación alternativa, guarda en JSON local y no comparte los datos con SQL. [Cómo usar y compilar](../sistema/portatil/README.md).
- **Aplicación original con SQL Server:** [EJECUTABLE_BARBER_BEAUTY_RC1.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/EJECUTABLE_BARBER_BEAUTY_RC1.zip), ejecuta `SistemaAgendamiento.exe`, prepara SQL Server y edita `SistemaAgendamiento.exe.config` según el equipo.

[Release oficial v1.0.0-rc.2](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2) con ambas descargas. **Los siguientes pasos corresponden únicamente al modo SQL original.**

## Opción 1 — Ejecutable original con SQL Server

1. Abre la [**Release oficial RC1**](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1) y descarga desde **Assets** el archivo **[EJECUTABLE_BARBER_BEAUTY_RC1.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/EJECUTABLE_BARBER_BEAUTY_RC1.zip)**. También existe una compilación de respaldo en [GitHub Actions del repositorio](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/actions).
2. Si utilizas Actions como respaldo, busca el flujo **"RC1 - Ejecutable Windows Framework 4.8"** y elige una ejecución con estado **Success**.
3. Si utilizas Actions, en **Artifacts** descarga **`EJECUTABLE_BARBER_BEAUTY_RC1`**.
4. El archivo descargado se llamará **`EJECUTABLE_BARBER_BEAUTY_RC1.zip`**. Extráelo en la carpeta **`EJECUTABLE_BARBER_BEAUTY_RC1`**. Dentro debes encontrar `SistemaAgendamiento.exe`, `SistemaAgendamiento.exe.config`, los scripts SQL y estas instrucciones.
5. **Antes de ejecutarlo**, configura SQL Server siguiendo [01_INSTALACION_CONFIGURACION_EJECUCION.md](01_INSTALACION_CONFIGURACION_EJECUCION.md). Modifica `SistemaAgendamiento.exe.config` junto al EXE.
6. Haz doble clic sobre `SistemaAgendamiento.exe`.

**No requiere Visual Studio para ejecutar**, pero **sí** .NET Framework 4.8 y acceso a SQL Server. El EXE por sí solo no crea ni instala SQL Server.

**Estado:** el ejecutable original y el alternativo se han compilado en GitHub Actions. La ejecución real con datos y el QA externo deben comprobarse por separado.

## Opción 2 — Procedimiento reproducible de compilación

**Requisitos:** Windows, Visual Studio 2022 con herramientas de escritorio .NET y .NET Framework 4.8 Developer Pack.

1. Descarga el repositorio con **Code → Download ZIP** y extráelo.
2. Abre `sistema/codigo/SistemaAgendamiento.sln` con Visual Studio.
3. Comprueba que el proyecto `SistemaAgendamiento` esté seleccionado como proyecto de inicio.
4. Elige **Release / Any CPU**.
5. En el menú **Compilar → Compilar solución** (o `Ctrl + Shift + B`).
6. Localiza `sistema/codigo/SistemaAgendamiento/bin/Release/`.
7. Allí encontrarás `SistemaAgendamiento.exe` y su configuración `SistemaAgendamiento.exe.config`. Mantén ambos archivos juntos.
8. Configura la base de datos y el servidor como indica el documento 01; inicia el EXE con doble clic.

### Alternativa MSBuild

Desde una consola para desarrolladores de Visual Studio:

```bat
msbuild "sistema\codigo\SistemaAgendamiento.sln" /m /p:Configuration=Release /verbosity:minimal
```

Este proyecto usa **.NET Framework 4.8**, no .NET 8. No utilizar `dotnet publish --self-contained` de NEXUS, porque no es el mismo tipo de proyecto.

### ¿Qué archivo enviar?

Para la Misión 02, el código con este procedimiento **cumple la consigna**. El ZIP del ejecutable facilita que otros estudiantes prueben el sistema sin abrir Visual Studio.

**La aplicación SQL original no tiene instalador tradicional ni funciona sin SQL Server.** Existe una **aplicación local alternativa** sin SQL Server, descrita arriba; no debe presentarse como la misma aplicación ni como sustitución de las evidencias de conexión SQL.
