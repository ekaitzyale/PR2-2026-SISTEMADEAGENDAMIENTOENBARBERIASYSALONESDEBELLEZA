# Modelo de datos

**Base de datos:** SistemaAgendamiento  
**Motor:** Microsoft SQL Server  
**Esquema vigente en el repositorio:** seis tablas.  
**Fuente:** [script de instalación y actualización](../sistema/base-datos/01_Crear_Base_Datos.sql).

## 1. Entidades

| Tabla | Clave primaria | Propósito |
|---|---|---|
| CLIENTE | IdCliente | Datos de las personas que reservan |
| PROFESIONAL | IdProfesional | Datos de barberos y estilistas |
| SERVICIO | IdServicio | Catálogo de servicios, duración y precio |
| CITA | IdCita | Reserva de un cliente con un profesional |
| HORARIO_PROFESIONAL | IdProfesional, Dia | Jornada y descanso semanal por profesional |
| BLOQUEO_AGENDA | IdBloqueo | Intervalo bloqueado por una fecha o ausencia |

## 2. Campos principales

### CLIENTE
- `IdCliente`: INT, identidad y clave primaria.
- `Nombre`: NVARCHAR(100), obligatorio.
- `Telefono`: NVARCHAR(20), obligatorio.
- `Email`: NVARCHAR(120), opcional.
- `Preferencias`: NVARCHAR(500), opcional.

### PROFESIONAL
- `IdProfesional`: INT, identidad y clave primaria.
- `Nombre`: NVARCHAR(100), obligatorio.
- `Especialidad`: NVARCHAR(80), obligatoria.
- `Activo`: BIT, valor predeterminado 1.

### SERVICIO
- `IdServicio`: INT, identidad y clave primaria.
- `Nombre`: NVARCHAR(100), obligatorio.
- `DuracionMinutos`: INT, mayor que cero.
- `Precio`: DECIMAL(10,2), no negativo.
- `Activo`: BIT, valor predeterminado 1.

### CITA
- `IdCita`: INT, identidad y clave primaria.
- `FechaHoraInicio` y `FechaHoraFin`: DATETIME2, obligatorias.
- `Estado`: Programada, Llegó, Atendida, Ausente o Cancelada.
- `IdCliente`: clave foránea hacia CLIENTE.
- `IdProfesional`: clave foránea hacia PROFESIONAL.
- `IdServicio`: INT, clave foránea anulable hacia SERVICIO.
- `Observacion`: NVARCHAR(250), opcional.

## 3. Relaciones existentes

- CLIENTE 1:N CITA.
- PROFESIONAL 1:N CITA.
- PROFESIONAL 1:N HORARIO_PROFESIONAL y 1:N BLOQUEO_AGENDA.
- SERVICIO 1:N CITA. Cada cita admite como máximo un servicio.

## 4. Citas anteriores a la migración

La migración conserva las citas existentes con `IdServicio = NULL`. La agenda puede listarlas y el formulario permite corregir la cita en su turno original. Al reprogramarla se debe seleccionar un servicio activo. Las citas nuevas requieren un servicio activo. La alternativa histórica con `DETALLE_CITA` y `FACTURA` se conserva en [la rama de diseño auditada](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/cd9c6e1de1719c64973292a54ec96971c0132e86/sistema/base-datos/01_Crear_Base_Datos.sql).

## 5. Integridad

- Las claves foráneas impiden referencias a clientes, profesionales o servicios inexistentes.
- La fecha final debe ser posterior a la fecha inicial.
- El estado solo puede ser Programada, Llegó, Atendida, Ausente o Cancelada.
- La duración del servicio debe ser positiva y su precio no negativo.

## 6. Regla de disponibilidad

Para un mismo profesional existe solapamiento cuando:

`inicioNuevo < finExistente AND finNuevo > inicioExistente`

Las citas canceladas y las ausencias liberan el horario. `dbo.TurnoHabilitado` comprueba la jornada, los descansos y los bloqueos por fecha. `FrmCita` comprueba el cruce y guarda dentro de una transacción serializable con bloqueo por profesional. En una edición excluye la propia cita.

## 7. Inicialización

Seguir la [instalación SQL](../sistema/README.md#preparar-la-base-de-datos), con el script unificado. Para verificar las tablas:

```sql
USE SistemaAgendamiento;
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo';
```
