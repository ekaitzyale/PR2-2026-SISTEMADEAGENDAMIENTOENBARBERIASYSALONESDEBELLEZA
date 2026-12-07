using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BarberBeautyLocal
{
    [DataContract] public class Cliente {
        [DataMember] public int Id { get; set; }
        [DataMember] public string Nombre { get; set; }
        [DataMember] public string Telefono { get; set; }
        [DataMember] public string Email { get; set; }
    }
    [DataContract] public class Profesional {
        [DataMember] public int Id { get; set; }
        [DataMember] public string Nombre { get; set; }
        [DataMember] public string Especialidad { get; set; }
        [DataMember] public bool Activo { get; set; }
    }
    [DataContract] public class Servicio {
        [DataMember] public int Id { get; set; }
        [DataMember] public string Nombre { get; set; }
        [DataMember] public int Minutos { get; set; }
        [DataMember] public decimal Precio { get; set; }
        [DataMember] public bool Activo { get; set; }
    }
    [DataContract] public class Cita {
        [DataMember] public int Id { get; set; }
        [DataMember] public int IdCliente { get; set; }
        [DataMember] public int IdProfesional { get; set; }
        [DataMember] public int IdServicio { get; set; }
        [DataMember] public DateTime Inicio { get; set; }
        [DataMember] public DateTime Fin { get; set; }
        [DataMember] public string Estado { get; set; }
        [DataMember] public string Observacion { get; set; }
    }
    [DataContract] public class BaseLocal {
        [DataMember] public List<Cliente> Clientes { get; set; } = new List<Cliente>();
        [DataMember] public List<Profesional> Profesionales { get; set; } = new List<Profesional>();
        [DataMember] public List<Servicio> Servicios { get; set; } = new List<Servicio>();
        [DataMember] public List<Cita> Citas { get; set; } = new List<Cita>();
    }
    public static class DatosLocales {
        public static readonly string Carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BarberBeautyRC2");
        public static readonly string Archivo = Path.Combine(Carpeta, "datos.json");
        public static BaseLocal Leer() {
            Directory.CreateDirectory(Carpeta);
            if (!File.Exists(Archivo)) return new BaseLocal();
            using (var f = File.OpenRead(Archivo)) {
                var db = (BaseLocal)new DataContractJsonSerializer(typeof(BaseLocal)).ReadObject(f);
                if (db == null || db.Clientes == null || db.Profesionales == null || db.Servicios == null || db.Citas == null)
                    throw new InvalidDataException("El archivo de datos está incompleto.");
                return db;
            }
        }
        public static void Guardar(BaseLocal db) {
            Directory.CreateDirectory(Carpeta);
            string tmp = Archivo + ".tmp";
            using (var f = File.Create(tmp)) new DataContractJsonSerializer(typeof(BaseLocal)).WriteObject(f, db);
            if (File.Exists(Archivo)) {
                string bak = Archivo + ".bak";
                File.Replace(tmp, Archivo, bak, true);
            } else File.Move(tmp, Archivo);
        }
    }
    
}
