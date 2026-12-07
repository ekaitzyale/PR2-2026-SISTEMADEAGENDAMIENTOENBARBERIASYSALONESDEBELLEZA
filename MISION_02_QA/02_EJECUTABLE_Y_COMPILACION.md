# Ejecutable y compilación

El [ZIP oficial](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_SQL_SERVER.zip) incluye `SistemaAgendamiento.exe`, su configuración, el esquema SQL y la guía correspondiente a ese paquete. El workflow del repositorio empaqueta ahora un único instalador SQL, `sql/01_Crear_Base_Datos.sql`.

Para compilar desde código en Windows, instala MSBuild y el paquete de destino de .NET Framework 4.8. Desde la raíz del repositorio:

```bat
msbuild "sistema\codigo\SistemaAgendamiento.sln" /p:Configuration=Release
```

El binario se genera en `sistema/codigo/SistemaAgendamiento/bin/Release`. El workflow de empaquetado prepara un artefacto de Actions de solo lectura respecto del repositorio. Las descargas de evaluación se administran en la [Release existente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1).

[Instrucciones de ejecución](01_INSTALACION_CONFIGURACION_EJECUCION.md)
