# Arquitectura técnica

**Estado:** arquitectura implementada en WinForms, con separación en capas como diseño objetivo.

## 1. Tecnologías

- C# y Windows Forms.
- .NET Framework 4.8.
- SQL Server.
- ADO.NET mediante `System.Data.SqlClient`.
- Visual Studio 2022.

## 2. Arquitectura objetivo

La separación prevista es:

1. **Presentación:** formularios Windows Forms para capturar datos y mostrar resultados.
2. **Lógica de negocio:** validaciones, reglas de citas, cálculo de duración y disponibilidad.
3. **Acceso a datos:** clases ADO.NET que ejecutan consultas parametrizadas contra SQL Server.

Flujo objetivo: Formulario → lógica de negocio → acceso a datos → SQL Server.

Los formularios no deberían concentrar las reglas de negocio ni construir consultas SQL concatenando entradas del usuario.

## 3. Componentes existentes en el código

- `Program.cs`: configura WinForms, muestra `FrmBienvenida` y abre `FrmMenu`.
- `Forms/FrmMenu.cs`: panel, navegación, altas y consultas de catálogo, calendario y agenda.
- `Forms/FrmCita.cs`: alta y edición de citas, cálculo de duración y verificación de disponibilidad.
- `Datos/ConexionBD.cs`: obtiene una conexión desde `App.config` y contiene un método `ProbarConexion()`.
- `App.config`: cadena de conexión de ejemplo/local, que cada integrante debe adaptar a su instancia.

Los formularios contienen validaciones y consultas ADO.NET parametrizadas. `ConexionBD` centraliza la creación de conexiones. La extracción de reglas y consultas a capas independientes pertenece al diseño objetivo.

## 4. Modelo de datos

El modelo relacional detallado y las relaciones implementadas se mantienen en [modelo-de-datos.md](../modelo-de-datos.md). El script SQL vigente contiene seis tablas: CLIENTE, PROFESIONAL, SERVICIO, CITA, HORARIO_PROFESIONAL y BLOQUEO_AGENDA.

El instalador SQL incorpora `CITA.IdServicio`; el formulario requiere un servicio para guardar la cita.

## 5. Regla de solapamiento

Para un mismo profesional existe cruce de horarios cuando:

`inicioNuevo < finExistente AND finNuevo > inicioExistente`

Las citas canceladas liberan el horario y una edición excluye la propia cita. `FrmCita` combina la comprobación y la escritura en una transacción serializable con un bloqueo por profesional.

## 6. Prueba técnica y verificación

1. Ejecutar el script unificado según la [guía de instalación](../../sistema/README.md#preparar-la-base-de-datos).
2. Confirmar las seis tablas y la clave foránea `CITA.IdServicio`.
3. Ajustar `Data Source` en `App.config` a la instancia local.
4. Probar conexión, lectura y escritura desde la versión actual de la aplicación.
5. Registrar resultados y capturas en `pruebas/evidencias`.

El [índice de evidencias](../../pruebas/evidencias/README.md#conexión-y-base-de-datos) reúne las capturas históricas. Registrar una comprobación de conexión y persistencia con la versión vigente.
