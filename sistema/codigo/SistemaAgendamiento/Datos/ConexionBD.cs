using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace SistemaAgendamiento.Datos
{
    public static class ConexionBD
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager.ConnectionStrings["SistemaAgendamiento"].ConnectionString;
            return new SqlConnection(cadena);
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
