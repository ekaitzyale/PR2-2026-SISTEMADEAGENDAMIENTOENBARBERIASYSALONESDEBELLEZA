# 03 — Datos ficticios para pruebas QA

**Estos son ejemplos para ingresar manualmente por los formularios, no registros precargados ni contraseñas.**

| Módulo | Dato 1 | Dato 2 |
|---|---|---|
| Clientes | Nombre: Ana Prueba · Teléfono: 70123456 · Correo: ana.qa@example.invalid | Nombre: Luis Demo · Teléfono: 71234567 · Correo: luis.qa@example.invalid |
| Profesionales | Nombre: Mario QA · Especialidad: Barbería · Activo | Nombre: Sofía Demo · Especialidad: Estilismo · Activo |
| Servicios | Corte clásico · 30 minutos · Bs 35.00 | Peinado · 45 minutos · Bs 50.00 |

## Citas ficticias

**Selecciona una fecha futura en el calendario** (no copies una fecha vencida).

- **Cita A:** Ana Prueba + Mario QA + Corte clásico, a las 10:00.
- **Cita B:** Luis Demo + Sofía Demo + Peinado, a las 10:00. Debe admitirse si ambos profesionales están disponibles.
- **Cita C (conflicto intencional):** Ana Prueba + Mario QA + Corte clásico, a las 10:15 del mismo día de la cita A. Debe rechazarse porque se superpone con A.
- **Cita D (consecutiva):** Ana Prueba + Mario QA + Corte clásico, a las 10:30 del mismo día. Debe permitirse si no existe otra restricción.

## Cómo usar estos datos

1. Primero registra los clientes; después los profesionales; luego los servicios.
2. Finalmente abre **Citas y agenda**, crea las citas A y B.
3. Prueba C para verificar que el horario ocupado sea rechazado.
4. Prueba D para comprobar las citas consecutivas.
5. Modifica una cita; cancela otra; vuelve a abrir el sistema y consulta los datos.

Si el horario elegido ya quedó en el pasado o tu sistema tiene otras citas, utiliza otro día futuro y conserva los mismos intervalos.

### Datos de acceso

La aplicación **no tiene un inicio de sesión de usuario independiente** en el MVP revisado. Por eso no se inventan usuarios ni claves. La edición SQL conecta con la cuenta de Windows autorizada. La edición JSON guarda los datos en el perfil local de Windows.

**Privacidad:** `example.invalid` y los nombres anteriores son datos ficticios. No introduzcas personas, teléfonos o credenciales reales durante QA.
