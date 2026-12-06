# Modelo de datos

**Base de datos:** SistemaAgendamiento  
**Motor:** Microsoft SQL Server  
**Esquema vigente en el repositorio:** cuatro tablas.  
**Fuentes:** [script 01](../sistema/base-datos/01_Crear_Base_Datos.sql) y [migración 02](../sistema/base-datos/02_Agregar_Servicio_A_Citas.sql).

## 1. Entidades

| Tabla | Clave primaria | Propósito |
|---|---|---|
| CLIENTE | IdCliente | Datos de las personas que reservan |
| PROFESIONAL | IdProfesional | Datos de barberos y estilistas |
| SERVICIO | IdServicio | Catálogo de servicios, duración y precio |
| CITA | IdCita | Reserva de un cliente con un profesional |

## 2. Campos principales

### CLIENTE
- `IdCliente`: INT, identidad y clave primaria.
- `Nombre`: NVARCHAR(100), obligatorio.
- `Telefono`: NVARCHAR(20), obligatorio.
- `Email`: NVARCHAR(120), opcional.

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
- `Estado`: Programada, Atendida o Cancelada.
- `IdCliente`: clave foránea hacia CLIENTE.
- `IdProfesional`: clave foránea hacia PROFESIONAL.
- `IdServicio`: INT, clave foránea anulable hacia SERVICIO, añadida por el script 02.
- `Observacion`: NVARCHAR(250), opcional.

## 3. Relaciones existentes

- CLIENTE 1:N CITA.
- PROFESIONAL 1:N CITA.
- SERVICIO 1:N CITA. Cada cita admite como máximo un servicio.

## 4. Citas anteriores a la migración

La migración conserva las citas existentes con `IdServicio = NULL`. La agenda puede listarlas y el formulario exige seleccionar un servicio antes de guardar una edición. Las citas nuevas requieren un servicio activo. La alternativa histórica con `DETALLE_CITA` y `FACTURA` se conserva en [la rama de diseño auditada](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/blob/cd9c6e1de1719c64973292a54ec96971c0132e86/sistema/base-datos/01_Crear_Base_Datos.sql).

## 5. Integridad

- Las claves foráneas impiden referencias a clientes, profesionales o servicios inexistentes.
- La fecha final debe ser posterior a la fecha inicial.
- El estado solo puede ser Programada, Atendida o Cancelada.
- La duración del servicio debe ser positiva y su precio no negativo.

## 6. Regla de disponibilidad

Para un mismo profesional existe solapamiento cuando:

`inicioNuevo < finExistente AND finNuevo > inicioExistente`

Las citas canceladas liberan el horario. `FrmCita` comprueba el cruce y guarda dentro de una transacción serializable con bloqueo por profesional. En una edición excluye la propia cita.

## 7. Inicialización

Seguir la [instalación SQL](../sistema/README.md#preparar-la-base-de-datos), incluidos los scripts 01 y 02. Para verificar las tablas:

```sql
USE SistemaAgendamiento;
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = 'dbo';
```
