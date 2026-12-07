# BARBER & BEAUTY — Release RC2

**Proyecto grupal: Sistema de Agendamiento para Barberías y Salones de Belleza · Equipo Virus**

Esta Release incluye **dos aplicaciones distintas** para Windows con .NET Framework 4.8. Descarga solo la modalidad que quieras evaluar.

## 1. Descarga rápida: modo local sin SQL Server

**[Descargar BARBER_BEAUTY_PORTATIL_SIN_SQL.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip)**

1. Extrae el ZIP.
2. Abre `BarberBeauty_SIN_SQL.exe`.
3. Registra un cliente, profesional y servicio. Después crea una cita.
4. Cierra y vuelve a abrir la aplicación para comprobar el guardado.

Esta aplicación **no necesita instalar, abrir ni configurar SQL Server**. Guarda datos locales en `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`. Permite altas, consultas y edición, desactivación de profesionales y servicios, cancelación de citas y comprobación de solapamientos.

**Es una implementación alternativa** con interfaz distinta; no sincroniza su JSON con la base de datos del proyecto original. [Ver manual y limitaciones](../../tree/main/sistema/portatil).

## 2. Sistema original con SQL Server

**[Descargar EJECUTABLE_BARBER_BEAUTY_RC1.zip](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/EJECUTABLE_BARBER_BEAUTY_RC1.zip)**

1. Extrae el ZIP.
2. En SQL Server ejecuta `SQL/01_Crear_Base_Datos.sql` y luego `SQL/02_Agregar_Servicio_A_Citas.sql`.
3. Edita `SistemaAgendamiento.exe.config` con el nombre de **tu propia instancia de SQL Server**.
4. Abre `SistemaAgendamiento.exe` y comprueba el guardado.

Este es **el software académico original con ADO.NET y SQL Server** trabajado por el equipo y conserva la interfaz original. [Ver guía completa de QA](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/tree/main/MISION_02_QA).

## Estado de verificación

- **Ambas modalidades se compilaron correctamente** en GitHub Actions.
- El equipo documentó 47 pruebas funcionales internas del sistema SQL original.
- **Todavía falta confirmar pruebas en otras computadoras**, incluidas creación, consulta y persistencia al reiniciar. Un compilado exitoso no demuestra ejecución satisfactoria.
- No se ofrece instalador MSI ni sincronización JSON/SQL. No se debe presentar la versión local como sustitución del requisito de SQL Server de la materia.

[README actualizado](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA) · [Plan QA para las dos modalidades](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/main/MISION_02_QA/06_LISTA_DE_PRUEBAS_QA.md) · [Issue QA pendiente](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/issues/10)
