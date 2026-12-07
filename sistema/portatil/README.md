# BARBER & BEAUTY — Modo local SIN SQL Server

**[Descargar ZIP de la única Release RC2](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip)**

Esta versión adicional independiente reproduce el flujo principal en Windows Forms: clientes, profesionales, servicios y citas; edición, desactivación de catálogos, cancelación de citas, comprobación de solapamientos y guardado JSON local. No necesita abrir SSMS, ejecutar scripts ni configurar servidor.

## Uso
1. Descarga `BARBER_BEAUTY_PORTATIL_SIN_SQL.zip` y extráelo.
2. Abre `BarberBeauty_SIN_SQL.exe` en Windows con .NET Framework 4.8.
3. Crea un cliente, un profesional y un servicio; programa una cita.
4. Cierra y vuelve a abrir para comprobar los registros.
5. Usa el botón **Carpeta de datos** si necesitas ubicar `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`.

Los datos no se transfieren automáticamente al reinstalar Windows ni a otro usuario. Haz copia de seguridad del JSON si es importante.

**Importante:** la interfaz es alternativa y sus datos no se sincronizan con el programa SQL original. El código del equipo que usa SQL Server sigue en `sistema/codigo/` para estudio y evaluación del requisito SQL; no se ha borrado.

**Verificación:** GitHub Actions compiló el proyecto. La ejecución en otra computadora y la persistencia deben comprobarse manualmente. No es instalador MSI ni una aplicación multiusuario.
