# Ensayos técnicos complementarios

Paquete b235bfe, validación local del 12 de diciembre de 2026. Las evidencias están en evidencias/validacion-local-b235bfe desde este directorio.

| Ensayo | Esperado | Obtenido | Estado | Evidencia |
|---|---|---|---|---|
| Procedencia y arranque | ZIP de referencia y ventana visible | SHA-256 igual al manifiesto; el ejecutable abrió su ventana con destino temporal | Aprobado local | SHA-256 registrado en el Manual Técnico y apertura-ejecutable.txt |
| Instalación e idempotencia | Seis tablas, relaciones y función; una fila ficticia tras reejecutar | Seis tablas, cinco FK, función de tabla presente, una fila preservada y comprobaciones DBCC ejecutadas | Aprobado SQL | instalacion-integridad.txt y funcion-y-datos-ficticios.txt |
| Reconexión Agenda y Clientes | Aviso y recarga tras el retorno | Base temporal OFFLINE confirmó error SQL 4060; ambos formularios informaron el fallo y recuperaron el listado | Aprobado local | reconexion-Citas.txt y reconexion-Clientes.txt |
| Reserva concurrente | Un único guardado | Dos procesos de prueba independientes invocaron la persistencia del formulario compilado; Guardada y HorarioOcupado; una fila | Aprobado en lógica; variante visual parcial | concurrencia-proceso-1.txt, concurrencia-proceso-2.txt y concurrencia-persistencia.txt |
| Restauración | Backup válido, copia aislada e íntegra | Checksum, restauración del respaldo pre-RC2 en archivos propios, cuatro tablas recuperadas, CHECKDB y CHECKCONSTRAINTS ejecutados | Aprobado SQL | restauracion-integridad.txt |
| Migración y uso de la copia | Seis tablas, sin pérdida por conteos, agenda abre | Dos ejecuciones; conteos originales coincidentes; tres índices comprobados; agenda recuperó listado sin exportar datos | Aprobado local | migracion-tras-restaurar.txt y restauracion-winforms.txt |
| Cierre | Solo retirar las dos bases de ensayo | Las copias se retiraron; SistemaAgendamiento sigue ONLINE | Aprobado SQL | cierre-bases-temporales.txt |

El intento inicial de reconexión se conserva. La segunda ejecución confirmó el destino temporal, consultó el estado OFFLINE y limpió las conexiones en caché del proceso de prueba antes de comprobar el fallo, para garantizar una apertura nueva contra la base desconectada. El conteo inicial de funciones usó el tipo de función escalar y mostró cero; el ensayo complementario confirma el tipo real de TurnoHabilitado, una función de tabla en línea. Esta ronda no prueba pérdida de red, apagado del servicio ni aceptación externa.

