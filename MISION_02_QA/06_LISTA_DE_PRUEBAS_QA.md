# 06 — Comprobación de instalación y ejecución por otro estudiante

**Selecciona cuál ejecutable estás probando:** [ ] Original SQL Server (`SistemaAgendamiento.exe`) / [ ] Alternativo local (`BarberBeauty_SIN_SQL.exe`). **Lleva un registro QA separado por cada modalidad**; que una funcione no comprueba la otra.

**Descargas de la [Release RC2](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.2):** [modo local](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip) y [modo SQL](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/EJECUTABLE_BARBER_BEAUTY_RC1.zip).

**Nombre del estudiante QA:** ____________________  
**Fecha:** ____________________  
**Equipo / versión de Windows:** ____________________  
**Versión o commit de GitHub:** ____________________

Marca únicamente lo que hayas comprobado realmente.

- [ ] Pude descargar el paquete o clonar el repositorio.
- [ ] Pude instalar o habilitar .NET Framework 4.8.
- [ ] **Solo modo SQL:** ejecuté scripts 01 y 02, configuré el servidor en `SistemaAgendamiento.exe.config` y vi la bienvenida y el panel principal.
- [ ] **Solo modo local:** abrí `BarberBeauty_SIN_SQL.exe` sin SQL Server y comprobé el archivo JSON en la carpeta de datos.
- [ ] Registré y consulté un cliente ficticio.
- [ ] Registré un profesional y un servicio.
- [ ] Creé una cita en un horario futuro.
- [ ] Intenté una cita superpuesta del mismo profesional; el sistema la rechazó.
- [ ] Edité una cita y cancelé otra.
- [ ] Cerré y volví a abrir: los datos seguían guardados.
- [ ] Verifiqué las instrucciones sin recibir ayuda adicional de los desarrolladores.

**Resultado final:** Aprobado / Fallido / Bloqueado  
**Errores observados:** ______________________________________________  
**Capturas o evidencia:** ____________________________________________

Para pruebas más completas, el equipo dispone de [PLAN_DE_PRUEBAS.md](../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md), que registra 47 pruebas internas aprobadas.
