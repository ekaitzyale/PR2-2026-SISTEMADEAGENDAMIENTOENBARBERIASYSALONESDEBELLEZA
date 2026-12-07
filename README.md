> **NUEVO: BARBER & BEAUTY SIN SQL SERVER — RC2** — [**DESCARGAR LA VERSIÓN LOCAL SIN SQL**](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.2/BARBER_BEAUTY_PORTATIL_SIN_SQL.zip). Abre `BarberBeauty_SIN_SQL.exe` en Windows: guarda los registros en JSON local y no requiere SSMS. **Es una aplicación alternativa**, no la misma interfaz ni los mismos datos de la versión SQL. [Comparación e instrucciones](sistema/portatil/README.md). La **versión SQL original del equipo sigue disponible** [aquí](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1).

# BARBER & BEAUTY — Descargar RC1

**[⬇ DESCARGAR EJECUTABLE BARBER & BEAUTY RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/download/v1.0.0-rc.1/EJECUTABLE_BARBER_BEAUTY_RC1.zip)**  
**[Ver publicación oficial de la Release v1.0.0-rc.1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1)**

El ZIP incluye `SistemaAgendamiento.exe`, `SistemaAgendamiento.exe.config`, `SQL/` e `INSTRUCCIONES/`. Para funcionar requiere **SQL Server configurado**, siguiendo la [guía paso a paso](MISION_02_QA/01_INSTALACION_CONFIGURACION_EJECUCION.md).

---

# Sistema de Agendamiento y Gestión para Barberías y Salones de Belleza

**Equipo:** Virus  
**Institución:** Universidad Privada Franz Tamayo — Facultad de Ingeniería  
**Sede:** Cochabamba, Bolivia  
**Asignatura:** Programación II (P2)  
**Docente:** Ing. Diego Patrick Cárdenas Sejas

## 1. Descripción y problema

El proyecto propone una aplicación de escritorio para apoyar la organización de clientes, profesionales, servicios y citas en barberías y salones de belleza. La gestión manual mediante agendas y mensajería puede dificultar la consulta de disponibilidad y provocar confusión o reservas superpuestas.

## 2. Objetivo y usuarios

**Objetivo general:** desarrollar un sistema de escritorio que centralice la información principal del establecimiento y facilite la administración de citas, incluyendo la validación de disponibilidad de los profesionales.

- **Administración/recepción:** registra clientes, profesionales, servicios y citas.
- **Barberos y estilistas:** necesitan consultar su agenda.
- **Clientes:** solicitan reservas mediante el personal del establecimiento. El MVP no contempla una aplicación pública web o móvil.

## 3. Alcance funcional propuesto

El MVP contempla la gestión de clientes, profesionales y servicios y una agenda para registrar, consultar, modificar y cancelar citas, con validación de solapamientos y persistencia en SQL Server. La tabla de estado distingue las operaciones implementadas de las pendientes.

Las reservas públicas, notificaciones automáticas, pagos en línea, facturación fiscal, inventario, múltiples sucursales y reportes avanzados se consideran fuera del MVP inicial, salvo indicación distinta del docente.

Cada cita nueva se registra con un servicio. El script 02 añade la relación al esquema base y conserva las citas anteriores sin servicio asignado.

## 4. Tecnologías y entorno

| Tecnología | Uso |
|---|---|
| C# | Lenguaje de programación |
| .NET Framework 4.8 | Plataforma del proyecto |
| Windows Forms | Interfaz de escritorio |
| SQL Server | Base de datos relacional |
| ADO.NET / System.Data.SqlClient | Acceso a datos |
| Visual Studio 2022 | Entorno de desarrollo |
| Git y GitHub | Control de versiones y colaboración |

## 5. Estado real del repositorio

Este estado describe los archivos versionados; no certifica que la aplicación se haya ejecutado en todos los equipos.

| Componente | Estado comprobable |
|---|---|
| Solución y proyecto | Existen `.sln` y `.csproj` para .NET Framework 4.8. |
| Inicio | `Program.cs` muestra `FrmBienvenida` y luego abre `FrmMenu`. |
| Interfaz | Panel principal, navegación a los catálogos y agenda con calendario y filtros por fecha y profesional. |
| Acceso a datos | Existe `Datos/ConexionBD.cs` con creación y prueba de conexión ADO.NET. |
| Configuración | Existe `App.config`; cada integrante debe adaptar `Data Source` a su instancia local. |
| Base de datos | El script 01 crea las cuatro tablas e índices. El script 02 agrega `CITA.IdServicio` y su clave foránea. |
| Funcionalidades | Alta, consulta, búsqueda y edición de clientes. Alta, consulta, edición y cambio de estado de profesionales y servicios. Registro, consulta, edición y cancelación de citas con validación de solapamientos. |
| Alcance pendiente | La baja de clientes requiere una política acordada. La facturación y las citas con varios servicios quedan fuera del alcance actual. |
| Pruebas | Hay casos diseñados; los resultados deben ejecutarse y registrarse antes de marcarlos como aprobados. |

Las [evidencias](pruebas/evidencias/README.md) distinguen las capturas históricas de conexión e interfaz de los resultados funcionales que todavía deben registrarse.

## 6. Estructura del repositorio

Se conserva `documentacion/` como carpeta principal de documentación para evitar duplicar documentos y romper rutas existentes.

| Ruta | Contenido |
|---|---|
| `.github/` | CODEOWNERS, plantillas de incidencias y Pull Requests; flujo de CI |
| `documentacion/` | Visión, requisitos, arquitectura, modelo de datos, planificación, informe y cuestionario |
| `equipo/` | Integrantes y responsabilidades |
| `sistema/codigo/` | Solución de Visual Studio y código C# |
| `sistema/base-datos/` | Scripts SQL |
| `sistema/recursos/` | Recursos de la aplicación |
| `pruebas/` | Casos de prueba y evidencias |
| `presentacion/` | Material de exposición |
| `entregables/` | Archivos finales solicitados |
| `scripts/` | Automatizaciones auxiliares, si se incorporan |

## 7. Equipo

| Integrante | Responsabilidad principal |
|---|---|
| Ekaitz Yale Yauli | Coordinación técnica, base de datos y acceso a datos |
| Leonor Alejandra Almanza Arroyo | Formularios, interfaz y validaciones visuales |
| Jairo Damian Rodríguez Huanca | Pruebas, evidencias y documentación |
| Todo el equipo | Integración, revisión y decisiones de alcance |

Ver [responsabilidades](equipo/README.md), [contribuciones individuales](documentacion/equipo/CONTRIBUCIONES_INDIVIDUALES_Y_ESTADO.md) y [acuerdos de trabajo](documentacion/equipo/acuerdos-de-trabajo.md).

## 8. Requisitos previos

- Windows 10 o superior.
- Visual Studio 2022 con desarrollo de escritorio de .NET.
- .NET Framework 4.8 Developer Pack/Targeting Pack.
- SQL Server instalado y en ejecución.
- SQL Server Management Studio (SSMS) o herramienta compatible.
- Git.

## 9. Instalación, configuración y ejecución

1. Clonar el repositorio.
2. Abrir `sistema/codigo/SistemaAgendamiento.sln` en Visual Studio.
3. Preparar SQL Server siguiendo [la guía del sistema](sistema/README.md). En una instalación limpia, ejecutar primero `01_Crear_Base_Datos.sql` y después `02_Agregar_Servicio_A_Citas.sql`.
4. Revisar `sistema/codigo/SistemaAgendamiento/App.config` y adaptar `Data Source` al nombre de la instancia local.
5. Compilar y ejecutar desde Visual Studio.

La cadena incluida usa autenticación integrada como configuración de ejemplo. Cada integrante debe adaptarla a su entorno. No subir contraseñas ni credenciales privadas.

Registrar la compilación y los resultados con SQL Server siguiendo el [plan de pruebas](pruebas/casos-prueba/PLAN_DE_PRUEBAS.md).

## 10. Documentación y pruebas

- [Índice de documentación](documentacion/README.md)
- [Visión y alcance](documentacion/vision-y-alcance.md)
- [Requisitos y alcance del MVP](documentacion/requisitos/REQUISITOS_Y_ALCANCE.md)
- [Arquitectura técnica](documentacion/diagramas/ARQUITECTURA_Y_DATOS.md)
- [Modelo de datos](documentacion/modelo-de-datos.md)
- [Planificación y cronograma](documentacion/PLANIFICACION_Y_CRONOGRAMA.md)
- [Informe del problema y validación](documentacion/informe/PROBLEMA_OBJETIVOS_Y_VALIDACION.md)
- [Cuestionario de madurez — 52 preguntas](documentacion/GUIA_CUESTIONARIO_MADUREZ_52_PREGUNTAS.md)
- [Checklist de entrega](documentacion/CHECKLIST_ENTREGA.md)
- [Plan de pruebas](pruebas/casos-prueba/PLAN_DE_PRUEBAS.md)
- [Presentación](presentacion/Presentacion_Proyecto.md)
- [Engineering Review de la Jornada 01](BOOTCAMP_2026_JORNADA_01/ENGINEERING_REVIEW.md)

No declarar una función o prueba como terminada sin ejecutarla y registrar evidencia.

## 11. Colaboración y seguridad

Consultar [CONTRIBUTING.md](CONTRIBUTING.md), [CHANGELOG.md](CHANGELOG.md), [SECURITY.md](SECURITY.md) y [LICENSE](LICENSE). Los cambios deben ser pequeños, descriptivos y revisados antes de integrarse en `main`. No subir `.vs`, `bin`, `obj`, credenciales, datos personales reales ni archivos temporales.
