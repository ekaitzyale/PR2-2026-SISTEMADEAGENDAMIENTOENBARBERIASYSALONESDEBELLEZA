# Sistema BARBER & BEAUTY

- [Solución Windows Forms con SQL Server](codigo/SistemaAgendamiento.sln) y [script de instalación y actualización](base-datos/01_Crear_Base_Datos.sql).
- [Instalación y configuración](../documentacion/instalacion/Instalacion_Configuracion_y_Ejecucion.md) y [compilación](../documentacion/instalacion/Ejecutable_y_Compilacion.md).
- [Descarga de la versión vigente](../README.md#instalación) e [informe histórico de RC1](../documentacion/historico/misiones/Informe_RC1.md).

## Preparar la base de datos

Abre `base-datos/01_Crear_Base_Datos.sql` en SSMS y ejecútalo completo en la instancia que usará la aplicación. Si la base `SistemaAgendamiento` ya existe, respáldala antes de actualizar. El script conserva las citas existentes y mantiene el servicio sin asignar en aquellas que no lo tenían.
