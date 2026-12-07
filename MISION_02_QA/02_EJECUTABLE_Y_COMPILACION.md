# Ejecutables y compilación

| Edición | Proyecto | Ejecutable | ZIP |
|---|---|---|---|
| SQL Server, principal | `sistema/codigo/SistemaAgendamiento.sln` | `SistemaAgendamiento.exe` | `BARBER_BEAUTY_RC1_SQL_SERVER.zip` |
| JSON, portátil | `sistema/portatil/BarberBeautyLocal.csproj` | `BarberBeauty.exe` | `BARBER_BEAUTY_RC1_WINDOWS.zip` |

En Windows, con MSBuild y el paquete de destino de .NET Framework 4.8:

```bat
msbuild "sistema\codigo\SistemaAgendamiento.sln" /p:Configuration=Release
msbuild "sistema\portatil\BarberBeautyLocal.csproj" /p:Configuration=Release
```

Las salidas se generan en el `bin/Release` de cada proyecto. Los workflows propuestos generan artefactos de Actions con nombres distintos y permisos de solo lectura del repositorio. La publicación se autoriza por separado sobre la [Release existente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1).

[Instrucciones de ejecución](01_INSTALACION_CONFIGURACION_EJECUCION.md)
