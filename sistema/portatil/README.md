# BARBER & BEAUTY — Modo local con almacenamiento local

**[Descargar ZIP de la única Release RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip)**

Esta versión adicional independiente reproduce el flujo principal en Windows Forms: clientes, profesionales, servicios y citas; edición, desactivación de catálogos, cancelación de citas, comprobación de solapamientos y guardado JSON local. No necesita abrir SSMS, ejecutar scripts ni configurar servidor.

## Uso
1. Descarga `BARBER_BEAUTY_RC1_WINDOWS.zip` y extráelo.
2. Abre `BarberBeauty.exe` en Windows con .NET Framework 4.8.
3. Crea un cliente, un profesional y un servicio; programa una cita.
4. Cierra y vuelve a abrir para comprobar los registros.
5. En el Explorador de Windows, pega en la barra de direcciones la ruta `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`.

Los datos no se transfieren automáticamente al reinstalar Windows ni a otro usuario. Haz copia de seguridad del JSON si es importante.

**Importante:** la interfaz conserva el diseño original; los datos locales no se sincronizan con el programa SQL Server. El código del equipo que usa SQL Server sigue en `sistema/codigo/` para estudio y evaluación del requisito SQL; no se ha borrado.

**Verificación:** GitHub Actions compiló el proyecto. La ejecución en otra computadora y la persistencia deben comprobarse manualmente. No es instalador MSI ni una aplicación multiusuario.

## Fidelidad a las pantallas originales

El proyecto `BarberBeautyLocal.csproj` utiliza la pantalla de bienvenida original `FrmBienvenida.cs` y copias de los formularios originales `FrmMenu.cs` y `FrmCita.cs`, con el mismo diseño y controles. Lo que se adapta son las operaciones de datos para usar `datos.json`. El programa SQL Server original se conserva separado en `sistema/codigo/`.
