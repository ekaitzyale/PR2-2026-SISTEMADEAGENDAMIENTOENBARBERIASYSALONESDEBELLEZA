# 02 — Ejecutable y procedimiento de compilación (sin SQL)

## Descargar el ejecutable
**[Descargar BARBER_BEAUTY_RC1_WINDOWS.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip)** · [Release RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1)

Extrae el ZIP y haz doble clic en **`BarberBeauty.exe`**. No necesita SQL Server ni Visual Studio en la computadora de evaluación. Requiere Windows y .NET Framework 4.8.

## Compilar desde el código fuente
1. Descarga el repositorio con **Code → Download ZIP**.
2. En Windows abre `sistema/portatil/BarberBeautyLocal.csproj` con Visual Studio 2022 y las herramientas de .NET Framework 4.8.
3. Selecciona configuración **Release / Any CPU**.
4. Ejecuta **Compilar solución**.
5. El EXE aparecerá en `sistema/portatil/bin/Release/BarberBeauty.exe`.

Desde la consola para desarrolladores:
```bat
msbuild "sistema\portatil\BarberBeautyLocal.csproj" /p:Configuration=Release /verbosity:minimal
```

También hay un flujo de GitHub Actions llamado **BARBER BEAUTY - Portatil con almacenamiento local** que compila y publica el paquete en la Release.

**Diferencia:** el proyecto `sistema/codigo/SistemaAgendamiento.sln` es el original SQL Server del equipo y no produce el ejecutable sin SQL. Se conserva en el repositorio, pero no se distribuye como segunda Release.
