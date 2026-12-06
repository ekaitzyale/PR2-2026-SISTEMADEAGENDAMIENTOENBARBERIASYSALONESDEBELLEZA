# Sistema

La aplicación de escritorio usa C#, Windows Forms, .NET Framework 4.8 y SQL Server mediante ADO.NET.

- [Solución de Visual Studio](codigo/SistemaAgendamiento.sln)
- [Proyecto y código](codigo/SistemaAgendamiento/)
- [Modelo de datos](../documentacion/modelo-de-datos.md)
- [Plan de pruebas](../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md)

## Preparar la base de datos

En una instalación limpia, ejecutar en SQL Server Management Studio, en la misma instancia y en este orden:

1. [01_Crear_Base_Datos.sql](base-datos/01_Crear_Base_Datos.sql) crea la base `SistemaAgendamiento`, las cuatro tablas y sus índices.
2. [02_Agregar_Servicio_A_Citas.sql](base-datos/02_Agregar_Servicio_A_Citas.sql) añade la columna anulable `dbo.CITA.IdServicio` y la clave foránea hacia SERVICIO.

Para actualizar una base existente creada con el script 01, hacer un respaldo de la base y ejecutar el script 02. La migración conserva las citas anteriores y deja sin asignar el servicio de los registros que carecían de él. Comprobar que el resultado del script muestra la columna y que existe `FK_CITA_SERVICIO`.

## Configurar y ejecutar

1. Abrir la solución en Visual Studio 2022 con el entorno de desarrollo de escritorio y el paquete de destino de .NET Framework 4.8.
2. Ajustar `Data Source` en [App.config](codigo/SistemaAgendamiento/App.config) al nombre de la instancia. La configuración de ejemplo usa autenticación integrada. Utilizar una cuenta autorizada en la base.
3. Compilar y ejecutar. La aplicación muestra una pantalla de bienvenida y abre el panel de gestión.
4. Verificar conexión, operaciones de catálogo y operaciones de agenda. Registrar los resultados con el SHA probado en [pruebas](../pruebas/README.md).

La agenda usa `CITA.IdServicio` tanto al consultar como al guardar citas. Las citas heredadas se conservan y para guardar una edición el formulario requiere seleccionar un servicio. Los clientes se pueden buscar por nombre o teléfono y editar. Profesionales y servicios se pueden editar, desactivar y reactivar. La desactivación conserva las citas existentes y retira el catálogo de la selección de reservas. Cambiar la duración de un servicio afecta las nuevas reservas; las reservas previas conservan su intervalo al editarse con el mismo servicio.
