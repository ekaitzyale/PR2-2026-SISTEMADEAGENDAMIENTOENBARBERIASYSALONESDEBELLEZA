# 04 — Funciones del ejecutable sin SQL Server

La [versión local BARBER & BEAUTY](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip) conserva los formularios WinForms originales, pero usa almacenamiento JSON local y **no requiere SQL Server**.

- **Clientes:** crear, consultar y editar nombre, teléfono y correo.
- **Profesionales:** crear, consultar, editar, activar y desactivar.
- **Servicios:** crear, consultar y editar duración y precio; activar/desactivar.
- **Citas:** crear, consultar, editar y cancelar asociando cliente, profesional y servicio.
- **Disponibilidad:** rechaza horarios superpuestos de un mismo profesional cuando las citas no están canceladas.
- **Persistencia:** almacenamiento JSON en `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`.
- **Interfaz:** pestañas para Clientes, Profesionales, Servicios y Citas, con botones de registro, edición y cambio de estado.

**El ejecutable local no tiene exactamente la misma interfaz ni todas las funcionalidades del sistema SQL original.** El equipo conserva el código SQL/ADO.NET en `sistema/codigo/`, pero sus 47 pruebas internas reportadas corresponden al sistema original, no certifican automáticamente este ejecutable.
