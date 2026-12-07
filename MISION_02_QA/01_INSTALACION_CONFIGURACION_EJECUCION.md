# 01 — Instalar y ejecutar sin SQL Server

**Descarga oficial:** [BARBER_BEAUTY_RC1_WINDOWS.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip)

## Requisitos
- Windows con .NET Framework 4.8.
- Permiso para guardar datos en la carpeta del usuario de Windows.
- **No** se necesitan SQL Server, SSMS, contraseñas, scripts SQL ni Visual Studio.

## Pasos
1. Descarga `BARBER_BEAUTY_RC1_WINDOWS.zip`.
2. En Descargas, haz clic derecho sobre el ZIP y selecciona **Extraer todo**.
3. En la carpeta extraída, abre `BarberBeauty.exe`.
4. Selecciona **Clientes** → **Nuevo registro** y guarda un cliente de prueba.
5. Registra un profesional, un servicio y una cita.
6. Cierra y reabre el programa. Comprueba que la información persiste.
7. Abre el Explorador de Windows, pega en la barra de direcciones `%LOCALAPPDATA%\BarberBeautyRC2`, que contiene `datos.json`.

## Si falla
- Si Windows bloquea el EXE, comprueba que descargaste el ZIP desde la Release del repositorio y revisa la advertencia de seguridad del equipo.
- Si falta .NET Framework 4.8, habilítalo o instálalo desde los componentes de Windows.
- Si no guarda, apunta el mensaje exacto y revisa que la carpeta de datos no esté bloqueada por permisos.
- No borres `datos.json` si contiene registros que quieras conservar; copia de seguridad antes de editarlo.

**Nota:** este ejecutable no usa la base SQL del proyecto original. El modo académico SQL se mantiene en `sistema/codigo/` como fuente.
