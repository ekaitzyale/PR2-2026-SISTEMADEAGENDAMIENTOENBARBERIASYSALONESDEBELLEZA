# Sistema de Agendamiento y Gestión para Barberías y Salones de Belleza

## Diapositiva 1. Portada

- Universidad Privada Franz Tamayo · Facultad de Ingeniería · Programación II
- Equipo Virus · Ekaitz Yale Yauli, Leonor Alejandra Almanza Arroyo y Jairo Damian Rodríguez Huanca
- Docente · Ing. Diego Patrick Cárdenas Sejas

## Diapositiva 2. Problema y objetivo

- Los cuadernos y mensajes dispersos dificultan consultar la agenda y pueden ocasionar reservas superpuestas.
- La aplicación de escritorio centraliza clientes, profesionales, servicios y citas.
- El personal puede dar de alta y consultar catálogos, consultar la agenda y gestionar citas programadas.

## Diapositiva 3. Flujo de una cita

1. Seleccionar cliente, profesional, un servicio, fecha y hora.
2. Calcular el fin con la duración del servicio.
3. Comprobar el intervalo contra las citas no canceladas del mismo profesional.
4. Guardar la cita y mostrarla en la agenda, o informar por qué se rechazó.
5. Editar o cancelar una cita programada cuando corresponda. La cancelación conserva el registro y libera el intervalo.

## Diapositiva 4. Arquitectura y datos

- C#, Windows Forms y .NET Framework 4.8 para la aplicación de escritorio. ADO.NET comunica los formularios con SQL Server.
- El script 01 crea CLIENTE, PROFESIONAL, SERVICIO y CITA. El script 02 agrega la clave foránea del servicio en CITA.
- Cada cita nueva selecciona un servicio. Una cita anterior a la migración puede conservar ese campo vacío.
- La comprobación de solapamientos y el guardado se ejecutan en una transacción con bloqueo por profesional.

## Diapositiva 5. Beneficios y viabilidad

- Administración: consulta centralizada y menor trabajo manual esperado.
- Personal operativo: mejor visibilidad de turnos y menor riesgo de cruces.
- Clientes: confirmación más clara y potencial reducción de esperas.
- El piloto requiere equipos Windows y una instancia SQL Server. El dimensionamiento y los costos dependen de la infraestructura acordada y de las pruebas.

## Diapositiva 6. Estado y próximos pasos

- El código incluye panel, catálogos, agenda con filtros y gestión de citas. Falta registrar los resultados funcionales con la instalación y la migración actuales.
- Confirmar el alcance de búsqueda y edición de clientes. Reservas web, facturación y reportes avanzados quedan para etapas posteriores.
- El [cronograma](../documentacion/PLANIFICACION_Y_CRONOGRAMA.md) conserva los hitos de referencia del proyecto. Ekaitz coordina backend y base de datos, Leonor interfaz y experiencia de usuario, y Jairo pruebas y documentación.
- [Plan de pruebas](../pruebas/casos-prueba/PLAN_DE_PRUEBAS.md) · [Evidencias](../pruebas/evidencias/README.md) · [Modelo de datos](../documentacion/modelo-de-datos.md)
