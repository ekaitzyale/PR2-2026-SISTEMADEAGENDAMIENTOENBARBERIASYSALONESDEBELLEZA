# 02 — Ejecutable y procedimiento de compilación (sin SQL)

## Descargar el ejecutable
**[Descargar BARBER_BEAUTY_PORTATIL_SIN_SQL.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip)** · [Release RC2](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2)

Extrae el ZIP y haz doble clic en **`BarberBeauty_SIN_SQL.exe`**. No necesita SQL Server ni Visual Studio en la computadora de evaluación. Requiere Windows y .NET Framework 4.8.

## Compilar desde el código fuente
1. Descarga el repositorio con **Code → Download ZIP**.
2. En Windows abre `sistema/portatil/BarberBeautyLocal.csproj` con Visual Studio 2022 y las herramientas de .NET Framework 4.8.
3. Selecciona configuración **Release / Any CPU**.
4. Ejecuta **Compilar solución**.
5. El EXE aparecerá en `sistema/portatil/bin/Release/BarberBeauty_SIN_SQL.exe`.

Desde la consola para desarrolladores:
```bat
msbuild "sistema\portatil\BarberBeautyLocal.csproj" /p:Configuration=Release /verbosity:minimal
```

También hay un flujo de GitHub Actions llamado **BARBER BEAUTY - Portatil SIN SQL** que compila y publica el paquete en la Release.

**Diferencia:** el proyecto `sistema/codigo/SistemaAgendamiento.sln` es el original SQL Server del equipo y no produce el ejecutable sin SQL. Se conserva en el repositorio, pero no se distribuye como segunda Release.
