# BARBER & BEAUTY — Ejecutable para Windows con almacenamiento local

## Descargar el programa

**[DESCARGAR BARBER_BEAUTY_RC1_WINDOWS.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/BARBER_BEAUTY_RC1_WINDOWS.zip)**

**[Ver la única Release publicada: v1.0.0-rc.1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1)**

### Cómo usarlo
1. Descarga el archivo `BARBER_BEAUTY_RC1_WINDOWS.zip`.
2. Extrae el ZIP en Windows.
3. Abre **`BarberBeauty.exe`**. Se necesita .NET Framework 4.8, pero **no SQL Server ni SSMS**.
4. Registra un cliente, un profesional y un servicio; luego programa una cita.
5. Cierra y vuelve a abrir el programa para verificar que los datos siguen guardados.

**Este programa sí dispone de almacenamiento persistente en una base de datos local de tipo JSON (no en SQL Server).** El sistema local guarda la información en `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`. Puedes abrir esa ubicación pegando la ruta en la barra de direcciones del Explorador de archivos.

## Qué incluye esta entrega
- Gestión local de clientes, profesionales y servicios.
- Citas con cliente, profesional, servicio, hora y duración.
- Edición, desactivación de profesionales y servicios, cancelación de citas y validación de horarios superpuestos.
- Almacenamiento persistente en JSON, sin conexión a SQL Server.

**Aclaración académica importante:** el ejecutable conserva el diseño de bienvenida, menú y citas del sistema original y adapta la persistencia a JSON local para facilitar las pruebas. Se conserva en `sistema/codigo/` el código original del equipo que usa SQL Server y ADO.NET, y la versión portátil reutiliza sus formularios visuales; **las consultas SQL Server no se ejecutan en el modo portátil y deben demostrarse por separado**. Los registros de ambos sistemas no se sincronizan. Si el docente exige demostrar ADO.NET/SQL Server, esa demostración sigue siendo independiente.

## Código y documentación
- [Código del ejecutable con almacenamiento local](sistema/portatil/)
- [Manual del ejecutable con almacenamiento local](sistema/portatil/README.md)
- [Guía de QA y datos ficticios](MISION_02_QA/README.md)
- [Código original de equipo, conservado como fuente](sistema/codigo/SistemaAgendamiento.sln)
- [Modelo de datos SQL original](documentacion/modelo-de-datos.md)
- [Plan de pruebas interno SQL](pruebas/casos-prueba/PLAN_DE_PRUEBAS.md)
- [Lista de comprobación de pruebas](MISION_02_QA/06_LISTA_DE_PRUEBAS_QA.md)
- [Limitaciones](MISION_02_QA/05_LIMITACIONES.md)
- [Issues pendientes](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/issues)

## Verificación
La compilación del ejecutable local en GitHub Actions fue satisfactoria. **La prueba manual de guardar, cerrar y volver a abrir en otra computadora aún no está documentada**; no debe marcarse aprobada antes de ejecutarla.

**Equipo:** Virus · Sistema de Agendamiento para Barberías y Salones de Belleza · UNIFRANZ.
