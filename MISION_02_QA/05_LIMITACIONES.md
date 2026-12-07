# 05 — Limitaciones y pendientes del ejecutable sin SQL

| Tema | Situación real |
|---|---|
| SQL Server | No requerido en la versión local; los datos se guardan en JSON. |
| Almacenamiento | `%LOCALAPPDATA%\BarberBeautyRC2\datos.json` por usuario de Windows. |
| Sincronización | No comparte datos con el motor SQL Server ni con otras computadoras; conserva las pantallas WinForms originales. |
| Interfaz | Pantallas originales del proyecto, adaptadas solo en su persistencia. |
| Plataforma | Solo Windows con .NET Framework 4.8. |
| Borrar clientes | No hay baja física de clientes para conservar historial. |
| Profesionales y servicios | Se desactivan; no se borran físicamente. |
| Citas | Cancelación lógica, conserva historial. |
| Instalación | ZIP con EXE; no es instalador MSI. |
| Red | No implementa sincronización multiusuario ni uso compartido automático. |
| QA | Compilado en GitHub Actions; falta prueba manual documentada en otro Windows. |
| Alcance | Sin reservas web, pagos, facturación, notificaciones ni sucursales múltiples. |

**Requisito académico:** aunque el ejecutable publicado no usa SQL Server, el código original con ADO.NET/SQL Server permanece versionado. La versión JSON no demuestra por sí sola el cumplimiento del requisito de integración SQL.

Si ocurre un error, registra pasos, versión, mensaje exacto y captura (sin datos personales reales) en un Issue.
