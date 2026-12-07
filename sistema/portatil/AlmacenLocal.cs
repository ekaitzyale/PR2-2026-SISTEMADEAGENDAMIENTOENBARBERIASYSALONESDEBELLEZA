using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using BarberBeautyLocal;

namespace SistemaAgendamiento.Datos
{
    // Adaptador local del MISMO diseño del sistema original. No se necesita instalar SQL Server.
    public static class ConexionBD
    {
        public static Task<DataTable> ConsultarAsync(string consulta, params SqlParameter[] parametros)
        {
            return Task.Run(() => AlmacenLocal.Consultar(consulta, parametros));
        }
    }

    public static class AlmacenLocal
    {
        private static readonly object Sync = new object();
        private static readonly Regex FormatoTelefono = new Regex(@"^\+?(?:[0-9]|\([0-9]+\))(?:[ .-]*(?:[0-9]|\([0-9]+\)))*$");
        private static DataTable Tabla(params object[] campos)
        {
            var t = new DataTable();
            for (int i=0;i<campos.Length;i+=2) t.Columns.Add((string)campos[i],(Type)campos[i+1]);
            return t;
        }
        private static SqlParameter Parametro(SqlParameter[] p,string nombre)
        {
            return p == null ? null : p.FirstOrDefault(x=>string.Equals(x.ParameterName,nombre,StringComparison.OrdinalIgnoreCase));
        }
        private static string Texto(SqlParameter[] p,string nombre)
        {
            var x=Parametro(p,nombre);return x==null||x.Value==DBNull.Value?"":Convert.ToString(x.Value);
        }
        private static int Numero(SqlParameter[] p,string nombre)
        {
            int n;return int.TryParse(Texto(p,nombre),out n)?n:0;
        }
        private static object Vacio(string s) { return string.IsNullOrWhiteSpace(s)?(object)DBNull.Value:s; }
        private static int Siguiente(IEnumerable<int> ids) { return ids.DefaultIfEmpty().Max()+1; }
        private static string Digitos(string s) { return Regex.Replace(s??"","[^0-9]",""); }
        private static bool Coincide(Cliente x,string n,string tel) {
            return string.Equals(x.Nombre.Trim(),n,StringComparison.OrdinalIgnoreCase) && Digitos(x.Telefono)==Digitos(tel);
        }

        public static DataTable Consultar(string sql, SqlParameter[] p)
        {
            lock(Sync)
            {
                var db=DatosLocales.Leer();
                string q=sql.ToUpperInvariant();
                DataTable t;
                if(q.Contains("SELECT COUNT(*) FROM DBO.CLIENTE") && q.Contains("FROM DBO.CITA"))
                {
                    t=Tabla("Clientes",typeof(int),"Profesionales",typeof(int),"Servicios",typeof(int),"Citas",typeof(int));
                    t.Rows.Add(db.Clientes.Count,db.Profesionales.Count(x=>x.Activo),db.Servicios.Count(x=>x.Activo),db.Citas.Count(x=>x.Estado=="Programada"));
                    return t;
                }
                if(q.Contains("FROM DBO.CITA"))
                {
                    if(q.Contains("WHERE IDCITA = @ID"))
                    {
                        t=Tabla("IdCliente",typeof(int),"IdProfesional",typeof(int),"IdServicio",typeof(int),"FechaHoraInicio",typeof(DateTime),"FechaHoraFin",typeof(DateTime),"Observacion",typeof(string));
                        var item=db.Citas.FirstOrDefault(x=>x.Id==Numero(p,"@id")&&x.Estado=="Programada");
                        if(item!=null)t.Rows.Add(item.IdCliente,item.IdProfesional,item.IdServicio,item.Inicio,item.Fin,Vacio(item.Observacion));
                        return t;
                    }
                    t=Tabla("IdCita",typeof(int),"Inicio",typeof(string),"Fin",typeof(string),"Estado",typeof(string),"Cliente",typeof(string),"Profesional",typeof(string),"Servicio",typeof(string),"Observacion",typeof(string));
                    DateTime dia; if(!DateTime.TryParse(Texto(p,"@dia"),out dia))dia=DateTime.Today;dia=dia.Date;
                    int pid=Numero(p,"@profesional");
                    foreach(var x in db.Citas.Where(c=>c.Inicio<dia.AddDays(1)&&c.Fin>dia&&(pid==0||c.IdProfesional==pid)).OrderBy(c=>c.Inicio))
                    {
                        var cl=db.Clientes.FirstOrDefault(c=>c.Id==x.IdCliente);
                        var pr=db.Profesionales.FirstOrDefault(c=>c.Id==x.IdProfesional);
                        var sv=db.Servicios.FirstOrDefault(c=>c.Id==x.IdServicio);
                        t.Rows.Add(x.Id,x.Inicio.ToString("HH:mm"),x.Fin.ToString("HH:mm"),x.Estado,cl?.Nombre??"",pr?.Nombre??"",sv?.Nombre??"",Vacio(x.Observacion));
                    }
                    return t;
                }
                if(q.Contains("FROM DBO.CLIENTE"))
                {
                    bool opcion=q.Contains(" N' · '") || q.Contains("+ N' · '");
                    t=opcion?Tabla("IdCliente",typeof(int),"Nombre",typeof(string)):Tabla("IdCliente",typeof(int),"Nombre",typeof(string),"Telefono",typeof(string),"Email",typeof(string));
                    var texto=Texto(p,"@termino");var tel=Texto(p,"@telefono");
                    foreach(var x in db.Clientes.OrderBy(c=>c.Nombre).ThenBy(c=>c.Id))
                    {
                        if(!opcion && !string.IsNullOrEmpty(texto) && x.Nombre.IndexOf(texto,StringComparison.OrdinalIgnoreCase)<0 && (string.IsNullOrEmpty(tel)||!Digitos(x.Telefono).Contains(tel)))continue;
                        if(opcion)t.Rows.Add(x.Id,x.Nombre+" · "+x.Telefono);
                        else t.Rows.Add(x.Id,x.Nombre,x.Telefono,Vacio(x.Email));
                    }
                    return t;
                }
                if(q.Contains("FROM DBO.PROFESIONAL"))
                {
                    bool soloActivos=q.Contains("WHERE ACTIVO = 1");
                    bool opcion=q.Contains("SELECT IDPROFESIONAL, NOMBRE FROM");
                    t=opcion?Tabla("IdProfesional",typeof(int),"Nombre",typeof(string)):Tabla("IdProfesional",typeof(int),"Nombre",typeof(string),"Especialidad",typeof(string),"Activo",typeof(bool));
                    foreach(var x in db.Profesionales.Where(c=>!soloActivos||c.Activo).OrderBy(c=>c.Nombre))
                    {
                        if(opcion)t.Rows.Add(x.Id,x.Nombre);
                        else t.Rows.Add(x.Id,x.Nombre,x.Especialidad,x.Activo);
                    }
                    return t;
                }
                if(q.Contains("FROM DBO.SERVICIO"))
                {
                    bool soloActivos=q.Contains("WHERE ACTIVO = 1");
                    bool opcion=q.Contains("AS NOMBRE, DURACIONMINUTOS");
                    t=opcion?Tabla("IdServicio",typeof(int),"Nombre",typeof(string),"DuracionMinutos",typeof(int)):Tabla("IdServicio",typeof(int),"Nombre",typeof(string),"DuracionMinutos",typeof(int),"Precio",typeof(decimal),"Activo",typeof(bool));
                    foreach(var x in db.Servicios.Where(c=>!soloActivos||c.Activo).OrderBy(c=>c.Nombre))
                    {
                        if(opcion)t.Rows.Add(x.Id,x.Nombre+" ("+x.Minutos+" min)",x.Minutos);
                        else t.Rows.Add(x.Id,x.Nombre,x.Minutos,x.Precio,x.Activo);
                    }
                    return t;
                }
                throw new NotSupportedException("Consulta no implementada en el modo local. Revisa el modulo.");
            }
        }

        public static bool GuardarCatalogo(string modulo,List<TextBox> campos,DataRow original)
        {
            lock(Sync)
            {
                string nombre=campos[0].Text.Trim();
                if(nombre.Length<1||nombre.Length>100){MessageBox.Show("El nombre es obligatorio y admite hasta 100 caracteres.");return false;}
                var db=DatosLocales.Leer();
                if(modulo=="Clientes")
                {
                    string tel=campos[1].Text.Trim(),correo=campos[2].Text.Trim();
                    int nd=Digitos(tel).Length;
                    if(nd<6||nd>15||tel.Length>20||!FormatoTelefono.IsMatch(tel)){MessageBox.Show("Introduce un teléfono de 6 a 15 dígitos.");return false;}
                    if(correo.Length>120||(correo.Length>0&&!Regex.IsMatch(correo,@"^[^\s@]+@[^\s@]+\.[^\s@]+$"))){MessageBox.Show("Introduce un correo válido.");return false;}
                    Cliente x=original==null?null:db.Clientes.FirstOrDefault(c=>c.Id==(int)original["IdCliente"]);
                    if(original!=null&&x==null){MessageBox.Show("La ficha ya no existe.");return false;}
                    if(db.Clientes.Any(c=>c.Id!=(x==null?-1:x.Id)&&Coincide(c,nombre,tel)))
                        if(MessageBox.Show("Ya existe otra ficha con este nombre y teléfono. ¿Quieres continuar?","Posible cliente duplicado",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return false;
                    if(x==null){x=new Cliente{Id=Siguiente(db.Clientes.Select(c=>c.Id))};db.Clientes.Add(x);}
                    x.Nombre=nombre;x.Telefono=tel;x.Email=correo;
                }
                else if(modulo=="Profesionales")
                {
                    string especialidad=campos[1].Text.Trim();
                    if(especialidad.Length==0||especialidad.Length>80){MessageBox.Show("La especialidad es obligatoria (máximo 80 caracteres).");return false;}
                    var x=original==null?null:db.Profesionales.FirstOrDefault(c=>c.Id==(int)original["IdProfesional"]);
                    if(original!=null&&x==null){MessageBox.Show("El profesional ya no existe.");return false;}
                    if(x==null){x=new Profesional{Id=Siguiente(db.Profesionales.Select(c=>c.Id)),Activo=true};db.Profesionales.Add(x);}
                    x.Nombre=nombre;x.Especialidad=especialidad;
                }
                else if(modulo=="Servicios")
                {
                    int minutos;decimal precio;
                    if(!int.TryParse(campos[1].Text,out minutos)||minutos<=0||!decimal.TryParse(campos[2].Text,out precio)||precio<0||precio>99999999.99m||decimal.Round(precio,2)!=precio)
                    {MessageBox.Show("Introduce duración positiva y precio válido con hasta dos decimales.");return false;}
                    var x=original==null?null:db.Servicios.FirstOrDefault(c=>c.Id==(int)original["IdServicio"]);
                    if(original!=null&&x==null){MessageBox.Show("El servicio ya no existe.");return false;}
                    if(x==null){x=new Servicio{Id=Siguiente(db.Servicios.Select(c=>c.Id)),Activo=true};db.Servicios.Add(x);}
                    x.Nombre=nombre;x.Minutos=minutos;x.Precio=precio;
                }
                else return false;
                DatosLocales.Guardar(db);
                MessageBox.Show(original==null?"Registro guardado correctamente.":"Cambios guardados correctamente.","Guardado",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return true;
            }
        }

        public static void CambiarEstado(bool profesional,int id,bool activo)
        {
            lock(Sync)
            {
                var db=DatosLocales.Leer();
                if(profesional)
                {
                    var x=db.Profesionales.FirstOrDefault(c=>c.Id==id);
                    if(x==null||x.Activo!=activo)throw new InvalidOperationException("El estado ya cambió. Actualiza la tabla.");
                    x.Activo=!activo;
                }
                else
                {
                    var x=db.Servicios.FirstOrDefault(c=>c.Id==id);
                    if(x==null||x.Activo!=activo)throw new InvalidOperationException("El estado ya cambió. Actualiza la tabla.");
                    x.Activo=!activo;
                }
                DatosLocales.Guardar(db);
            }
        }
        public static bool CancelarCita(int id)
        {
            lock(Sync)
            {
                var db=DatosLocales.Leer();var x=db.Citas.FirstOrDefault(c=>c.Id==id&&c.Estado=="Programada");
                if(x==null)return false;
                x.Estado="Cancelada";DatosLocales.Guardar(db);return true;
            }
        }
        // Coincide con el orden de FrmCita.ResultadoGuardado.
        // Guardada=0, HorarioOcupado=1, Bloqueo=2, CitaNoEditable=3, CatalogoNoDisponible=4, DuracionActualizada=5.
        public static int GuardarCita(int? id,int cliente,int profesional,int servicio,DateTime inicio,DateTime fin,string nota,bool conservarIntervalo)
        {
            lock(Sync)
            {
                var db=DatosLocales.Leer();
                if(!db.Clientes.Any(x=>x.Id==cliente)||
                   !db.Profesionales.Any(x=>x.Id==profesional&&x.Activo)||
                   !db.Servicios.Any(x=>x.Id==servicio&&x.Activo)) return 4;
                var svc=db.Servicios.First(x=>x.Id==servicio);
                if(!conservarIntervalo&&TimeSpan.FromMinutes(svc.Minutos)!=fin-inicio)return 5;
                if(db.Citas.Any(x=>x.Id!=id&&x.IdProfesional==profesional&&x.Estado!="Cancelada"&&inicio<x.Fin&&fin>x.Inicio))return 1;
                Cita c=id.HasValue?db.Citas.FirstOrDefault(x=>x.Id==id.Value&&x.Estado=="Programada"):null;
                if(id.HasValue&&c==null)return 3;
                if(c==null){c=new Cita{Id=Siguiente(db.Citas.Select(x=>x.Id)),Estado="Programada"};db.Citas.Add(c);}
                c.IdCliente=cliente;c.IdProfesional=profesional;c.IdServicio=servicio;c.Inicio=inicio;c.Fin=fin;c.Observacion=nota;
                DatosLocales.Guardar(db);return 0;
            }
        }
    }
}
