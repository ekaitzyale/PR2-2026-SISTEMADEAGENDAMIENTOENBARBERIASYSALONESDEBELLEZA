using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SistemaAgendamiento.Datos
{
    internal sealed class EsquemaIncompatibleException : InvalidOperationException
    {
        public EsquemaIncompatibleException(string mensaje) : base(mensaje) { }
    }

    public static class ConexionBD
    {
        public static SqlConnection ObtenerConexion()
        {
            var configuracion = ConfigurationManager.ConnectionStrings["SistemaAgendamiento"];
            if (configuracion == null)
                throw new EsquemaIncompatibleException("Falta la conexión SistemaAgendamiento en la configuración.");
            var destino = new SqlConnectionStringBuilder(configuracion.ConnectionString);
            string servidor = Environment.GetEnvironmentVariable("BARBER_SQL_SERVER");
            if (!string.IsNullOrWhiteSpace(servidor)) destino.DataSource = servidor.Trim();
            if (string.IsNullOrWhiteSpace(destino.DataSource) || string.IsNullOrWhiteSpace(destino.InitialCatalog))
                throw new EsquemaIncompatibleException("Configura un servidor y un catálogo de SQL Server antes de iniciar.");
            return new SqlConnection(destino.ConnectionString);
        }

        internal static void PrepararBase()
        {
            using (var conexion = ObtenerConexion())
            {
                string catalogo = conexion.Database;
                if (catalogo.Length > 128 || Array.Exists(new[] { "master", "model", "msdb", "tempdb" },
                    nombre => string.Equals(nombre, catalogo, StringComparison.OrdinalIgnoreCase)))
                    throw new EsquemaIncompatibleException("Selecciona un catálogo de usuario válido para la aplicación.");
                try { conexion.Open(); }
                catch (SqlException ex) when (ex.Number == 4060 || ex.Number == 18456)
                {
                    CrearCatalogoSiFalta(conexion.ConnectionString);
                    // SqlClient conserva temporalmente el error de apertura del catálogo que aún no existía.
                    SqlConnection.ClearPool(conexion);
                    conexion.Open();
                }

                using (var tablas = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0;", conexion))
                {
                    if ((int)tablas.ExecuteScalar() == 0) InstalarEsquema(conexion);
                }
                VerificarEsquema(conexion);
            }
        }

        private static void CrearCatalogoSiFalta(string cadena)
        {
            var servidor = new SqlConnectionStringBuilder(cadena);
            string catalogo = servidor.InitialCatalog;
            servidor.InitialCatalog = "master";
            using (var conexion = new SqlConnection(servidor.ConnectionString))
            using (var comando = new SqlCommand(@"
                IF DB_ID(@catalogo) IS NULL
                BEGIN
                    DECLARE @sql nvarchar(300) = N'CREATE DATABASE ' + QUOTENAME(@catalogo);
                    EXEC (@sql);
                END;", conexion))
            {
                comando.Parameters.Add("@catalogo", SqlDbType.NVarChar, 128).Value = catalogo;
                comando.CommandTimeout = 120;
                conexion.Open();
                try { comando.ExecuteNonQuery(); }
                catch (SqlException ex) when (ex.Number == 1801) { } // Otra instancia lo creó.
            }
        }

        private static void InstalarEsquema(SqlConnection conexion)
        {
            const string inicio = "-- INICIO_ESQUEMA_APLICACION";
            const string fin = "-- FIN_ESQUEMA_APLICACION";
            using (var recurso = typeof(ConexionBD).Assembly.GetManifestResourceStream("SistemaAgendamiento.Instalador.sql"))
            {
                if (recurso == null) throw new InvalidOperationException("Falta el instalador SQL integrado.");
                string script;
                using (var lector = new StreamReader(recurso)) script = lector.ReadToEnd();
                int desde = script.IndexOf(inicio, StringComparison.Ordinal);
                int hasta = script.IndexOf(fin, StringComparison.Ordinal);
                if (desde < 0 || hasta <= desde + inicio.Length)
                    throw new InvalidOperationException("El instalador SQL integrado no tiene el formato esperado.");
                desde += inicio.Length;
                using (var comando = new SqlCommand(script.Substring(desde, hasta - desde), conexion))
                {
                    comando.CommandTimeout = 120;
                    comando.ExecuteNonQuery();
                }
            }
        }

        private static void VerificarEsquema(SqlConnection conexion)
        {
            using (var comando = new SqlCommand(@"
                SELECT CASE WHEN OBJECT_ID(N'dbo.TurnoHabilitado', N'IF') IS NOT NULL
                    AND NOT EXISTS (SELECT 1 FROM (VALUES
                        (N'CLIENTE', N'IdCliente'), (N'CLIENTE', N'Nombre'), (N'CLIENTE', N'Telefono'),
                        (N'CLIENTE', N'Email'), (N'CLIENTE', N'Preferencias'),
                        (N'PROFESIONAL', N'IdProfesional'), (N'PROFESIONAL', N'Nombre'),
                        (N'PROFESIONAL', N'Especialidad'), (N'PROFESIONAL', N'Activo'),
                        (N'SERVICIO', N'IdServicio'), (N'SERVICIO', N'Nombre'), (N'SERVICIO', N'DuracionMinutos'),
                        (N'SERVICIO', N'Precio'), (N'SERVICIO', N'Activo'),
                        (N'CITA', N'IdCita'), (N'CITA', N'IdCliente'), (N'CITA', N'IdProfesional'),
                        (N'CITA', N'IdServicio'), (N'CITA', N'FechaHoraInicio'), (N'CITA', N'FechaHoraFin'),
                        (N'CITA', N'Estado'), (N'CITA', N'Observacion'),
                        (N'HORARIO_PROFESIONAL', N'IdProfesional'), (N'HORARIO_PROFESIONAL', N'Dia'),
                        (N'HORARIO_PROFESIONAL', N'Apertura'), (N'HORARIO_PROFESIONAL', N'Cierre'),
                        (N'HORARIO_PROFESIONAL', N'DescansoInicio'), (N'HORARIO_PROFESIONAL', N'DescansoFin'),
                        (N'BLOQUEO_AGENDA', N'IdBloqueo'), (N'BLOQUEO_AGENDA', N'IdProfesional'),
                        (N'BLOQUEO_AGENDA', N'Inicio'), (N'BLOQUEO_AGENDA', N'Fin'), (N'BLOQUEO_AGENDA', N'Motivo')
                    ) AS v(Tabla, Columna) WHERE COL_LENGTH(N'dbo.' + v.Tabla, v.Columna) IS NULL)
                    AND NOT EXISTS (SELECT 1 FROM (VALUES
                        (N'CITA',N'CLIENTE',N'IdCliente'), (N'CITA',N'PROFESIONAL',N'IdProfesional'),
                        (N'CITA',N'SERVICIO',N'IdServicio'), (N'HORARIO_PROFESIONAL',N'PROFESIONAL',N'IdProfesional'),
                        (N'BLOQUEO_AGENDA',N'PROFESIONAL',N'IdProfesional')
                    ) v(Origen, Destino, Columna) WHERE NOT EXISTS (
                        SELECT 1 FROM sys.foreign_keys fk JOIN sys.foreign_key_columns c ON c.constraint_object_id=fk.object_id
                        WHERE fk.parent_object_id=OBJECT_ID(N'dbo.'+v.Origen)
                        AND fk.referenced_object_id=OBJECT_ID(N'dbo.'+v.Destino)
                        AND COL_NAME(c.parent_object_id,c.parent_column_id)=v.Columna
                        AND COL_NAME(c.referenced_object_id,c.referenced_column_id)=v.Columna
                        AND fk.is_disabled=0 AND fk.is_not_trusted=0 AND fk.delete_referential_action=0
                        AND NOT EXISTS (SELECT 1 FROM sys.foreign_key_columns extra
                            WHERE extra.constraint_object_id=fk.object_id AND extra.constraint_column_id>1)))
                    AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys
                        WHERE referenced_object_id IN (OBJECT_ID(N'dbo.CLIENTE'), OBJECT_ID(N'dbo.PROFESIONAL'),
                            OBJECT_ID(N'dbo.SERVICIO'), OBJECT_ID(N'dbo.CITA'))
                          AND delete_referential_action<>0)
                    THEN 1 ELSE 0 END;", conexion))
            {
                if ((int)comando.ExecuteScalar() != 1)
                    throw new EsquemaIncompatibleException("El catálogo configurado no tiene el esquema compatible. " +
                        "Respalda la base y aplica el instalador oficial de actualización antes de iniciar.");
            }
        }

        internal static SqlCommand CrearBloqueoAgenda(SqlConnection conexion, SqlTransaction transaccion, int profesional)
        {
            var comando = new SqlCommand(@"DECLARE @r INT;
                EXEC @r = sp_getapplock @Resource = @recurso, @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                SELECT @r;", conexion, transaccion);
            comando.Parameters.Add("@recurso", SqlDbType.NVarChar, 255).Value = "AgendaProfesional:" + profesional;
            return comando;
        }

        public static Task<DataTable> ConsultarAsync(string consulta, params SqlParameter[] parametros)
        {
            // SqlDataAdapter.Fill es síncrono en .NET Framework.
            return Task.Run(() =>
            {
                using (var conexion = ObtenerConexion())
                using (var comando = new SqlCommand(consulta, conexion))
                using (var adaptador = new SqlDataAdapter(comando))
                {
                    comando.Parameters.AddRange(parametros);
                    var datos = new DataTable();
                    adaptador.Fill(datos);
                    return datos;
                }
            });
        }

        public static bool ProbarConexion(out string mensaje)
        {
            try
            {
                using (SqlConnection conexion = ObtenerConexion())
                {
                    conexion.Open();
                }

                mensaje = "La conexión con la base de datos se realizó correctamente.";
                return true;
            }
            catch (SqlException)
            {
                mensaje = "No se pudo conectar con SQL Server. Revise el servidor y la cadena de conexión.";
                return false;
            }
            catch (System.Exception)
            {
                mensaje = "Ocurrió un error al intentar conectar con la base de datos.";
                return false;
            }
        }
    }
}
