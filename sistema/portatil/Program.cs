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
    public class Ventana : Form {
        private BaseLocal db;
        private readonly DataGridView tabla = new DataGridView();
        private readonly TabControl secciones = new TabControl();
        private readonly Label estado = new Label();
        private readonly Color fondo = Color.FromArgb(17, 23, 32), oro = Color.FromArgb(214, 179, 113), texto = Color.FromArgb(238, 241, 245);
        private readonly Button nuevo = new Button(), editar = new Button(), alternar = new Button(), actualizar = new Button();
        private readonly DateTimePicker filtroFecha = new DateTimePicker();
        private readonly CheckBox usarFiltro = new CheckBox();
        private string Modulo { get { return secciones.SelectedTab == null ? "Clientes" : secciones.SelectedTab.Text; } }
        public Ventana() {
            db = DatosLocales.Leer();
            Text = "BARBER & BEAUTY — ALMACENAMIENTO LOCAL | Guardado local";
            MinimumSize = new Size(840, 560); Size = new Size(1080, 670);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = fondo; ForeColor = texto;
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Margin = new Padding(0), Padding = new Padding(0) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 77));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 37));
            Controls.Add(root);
            var cabecera = new Label { Dock = DockStyle.Top, Height = 77, Padding = new Padding(20, 12, 0, 0), BackColor = Color.FromArgb(25, 33, 44), ForeColor = oro, Text = "✦  BARBER & BEAUTY   |   MODO LOCAL con almacenamiento local", Font = new Font("Segoe UI", 19, FontStyle.Bold) };
            root.Controls.Add(cabecera, 0, 0);
            var franja = new Panel { Dock = DockStyle.Top, Height = 64, Padding = new Padding(14, 8, 14, 8) };
            root.Controls.Add(franja, 0, 1);
            ConfigurarBoton(nuevo, "＋ Nuevo registro", (s,e) => Nuevo(), 150);
            ConfigurarBoton(editar, "Editar registro", (s,e) => Editar(), 145);
            ConfigurarBoton(alternar, "Desactivar / Cancelar", (s,e) => CambiarEstado(), 200);
            ConfigurarBoton(actualizar, "Actualizar", (s,e) => Actualizar(), 120);
            var abrir = new Button { Text = "Carpeta de datos", Width = 155, Height = 36, BackColor = Color.FromArgb(58, 67, 80), ForeColor = texto, FlatStyle = FlatStyle.Flat };
            abrir.Click += (s,e) => { System.Diagnostics.Process.Start(DatosLocales.Carpeta); };
            foreach (var b in new []{nuevo, editar, alternar, actualizar, abrir}) { b.Margin = new Padding(3, 4, 7, 4); }
            var barra = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
            franja.Controls.Add(barra); barra.Controls.AddRange(new Control[] { nuevo, editar, alternar, actualizar, abrir });
            secciones.Dock = DockStyle.Top; secciones.Height = 36;
            foreach(var nombre in new []{"Clientes", "Profesionales", "Servicios", "Citas"}) secciones.TabPages.Add(nombre);
            secciones.SelectedIndexChanged += (s,e) => Actualizar();
            root.Controls.Add(secciones, 0, 2);
            var panelFiltro = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(12, 5, 0, 0) };
            usarFiltro.Text = "Filtrar citas por día"; usarFiltro.ForeColor = texto; usarFiltro.AutoSize = true;
            usarFiltro.CheckedChanged += (s,e) => Actualizar();
            filtroFecha.Format = DateTimePickerFormat.Short; filtroFecha.ValueChanged += (s,e) => { if (usarFiltro.Checked) Actualizar(); };
            panelFiltro.Controls.Add(usarFiltro); panelFiltro.Controls.Add(filtroFecha); root.Controls.Add(panelFiltro, 0, 3);
            estado.Dock = DockStyle.Bottom; estado.Height = 37; estado.ForeColor = oro; estado.Padding = new Padding(15,8,0,0); root.Controls.Add(estado, 0, 5);
            tabla.Dock = DockStyle.Fill;
            tabla.ReadOnly = true; tabla.MultiSelect = false; tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false; tabla.RowHeadersVisible = false;
            tabla.BackgroundColor = fondo; tabla.BorderStyle = BorderStyle.None;
            tabla.DefaultCellStyle.BackColor = Color.FromArgb(30,38,49); tabla.DefaultCellStyle.ForeColor = texto;
            tabla.DefaultCellStyle.SelectionBackColor = Color.FromArgb(93,76,46); tabla.DefaultCellStyle.SelectionForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = oro; tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            tabla.EnableHeadersVisualStyles = false; tabla.RowTemplate.Height = 31;
            tabla.CellDoubleClick += (s,e) => { if (e.RowIndex >= 0) Editar(); };
            root.Controls.Add(tabla, 0, 4);
            Actualizar();
        }
        private void ConfigurarBoton(Button b, string titulo, EventHandler action, int ancho) {
            b.Text=titulo; b.Width=ancho; b.Height=36; b.BackColor=oro; b.ForeColor=Color.Black;
            b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize=0; b.Click+=action;
        }
        private int Seleccion() {
            if (tabla.SelectedRows.Count==0) return -1;
            return Convert.ToInt32(tabla.SelectedRows[0].Cells["Id"].Value);
        }
        private string NombreCliente(int id) { var x=db.Clientes.FirstOrDefault(a=>a.Id==id); return x==null?"[No existe]":x.Nombre; }
        private string NombreProfesional(int id) { var x=db.Profesionales.FirstOrDefault(a=>a.Id==id); return x==null?"[No existe]":x.Nombre; }
        private string NombreServicio(int id) { var x=db.Servicios.FirstOrDefault(a=>a.Id==id); return x==null?"[No existe]":x.Nombre; }
        private void Actualizar() {
            switch(Modulo) {
                case "Clientes": tabla.DataSource=db.Clientes.Select(a=>new {a.Id,a.Nombre,a.Telefono,a.Email}).ToList(); break;
                case "Profesionales": tabla.DataSource=db.Profesionales.Select(a=>new {a.Id,a.Nombre,a.Especialidad, Estado=a.Activo?"Activo":"Inactivo"}).ToList(); break;
                case "Servicios": tabla.DataSource=db.Servicios.Select(a=>new {a.Id,a.Nombre,DuracionMinutos=a.Minutos,a.Precio,Estado=a.Activo?"Activo":"Inactivo"}).ToList(); break;
                default:
                    tabla.DataSource=db.Citas.Where(a=>!usarFiltro.Checked || a.Inicio.Date==filtroFecha.Value.Date)
                       .OrderBy(a=>a.Inicio).Select(a=>new {a.Id, Cliente=NombreCliente(a.IdCliente), Profesional=NombreProfesional(a.IdProfesional), Servicio=NombreServicio(a.IdServicio), Inicio=a.Inicio, Fin=a.Fin, a.Estado,a.Observacion}).ToList();
                    break;
            }
            alternar.Enabled = Modulo!="Clientes"; alternar.Text=Modulo=="Citas"?"Cancelar cita":"Activar / desactivar";
            estado.Text="Almacenamiento local JSON  •  "+db.Clientes.Count+" clientes  •  "+db.Profesionales.Count+" profesionales  •  "+db.Servicios.Count+" servicios  •  "+db.Citas.Count+" citas";
        }
        private void Persistir() {
            DatosLocales.Guardar(db); Actualizar();
            MessageBox.Show(this,"Registro guardado correctamente en este equipo.\nNo se necesita SQL Server.", "Guardado local", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Operar(Action accion) {
            try { accion(); }
            catch(Exception ex) { MessageBox.Show(this, "No se pudo guardar.\n"+ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void Nuevo() { Operar(()=> { switch(Modulo) {case "Clientes":ClienteDialogo(null);break;case "Profesionales":ProfesionalDialogo(null);break;case "Servicios":ServicioDialogo(null);break;default:CitaDialogo(null);break;} }); }
        private void Editar() {
            int id=Seleccion(); if(id<0) {MessageBox.Show(this,"Selecciona primero una fila.");return;}
            Operar(()=> {switch(Modulo) {
                case "Clientes": ClienteDialogo(db.Clientes.FirstOrDefault(a=>a.Id==id));break;
                case "Profesionales": ProfesionalDialogo(db.Profesionales.FirstOrDefault(a=>a.Id==id));break;
                case "Servicios": ServicioDialogo(db.Servicios.FirstOrDefault(a=>a.Id==id));break;
                default:CitaDialogo(db.Citas.FirstOrDefault(a=>a.Id==id));break;
            }});
        }
        private void CambiarEstado() {
            int id=Seleccion(); if(id<0) { MessageBox.Show(this,"Selecciona primero una fila.");return;}
            Operar(()=>{
                if(Modulo=="Profesionales") {var x=db.Profesionales.First(a=>a.Id==id);x.Activo=!x.Activo;Persistir();}
                else if(Modulo=="Servicios") {var x=db.Servicios.First(a=>a.Id==id);x.Activo=!x.Activo;Persistir();}
                else if(Modulo=="Citas") {var x=db.Citas.First(a=>a.Id==id);if(x.Estado!="Programada"){MessageBox.Show("Solo puedes cancelar citas programadas.");return;}x.Estado="Cancelada";Persistir();}
            });
        }
        private Form Dialogo(string titulo,int alto=330) {
            return new Form { Text=titulo, Width=540, Height=alto, Font=Font, BackColor=fondo, ForeColor=texto,
                FormBorderStyle=FormBorderStyle.FixedDialog, MaximizeBox=false, MinimizeBox=false, StartPosition=FormStartPosition.CenterParent };
        }
        private TextBox Campo(Form f,string nombre,string valor,int y) {
            f.Controls.Add(new Label {Text=nombre,Left=25,Top=y,Width=470,Height=24,ForeColor=oro});
            var t=new TextBox {Left=25,Top=y+25,Width=467,Text=valor??"",MaxLength=250};f.Controls.Add(t);return t;
        }
        private Button GuardarBoton(Form f,int y) {
            var b=new Button {Text="Guardar registro",Left=305,Top=y,Width=187,Height=39,BackColor=oro,ForeColor=Color.Black,FlatStyle=FlatStyle.Flat};
            f.Controls.Add(b);return b;
        }
        private void ClienteDialogo(Cliente original) {
            using(var f=Dialogo(original==null?"Nuevo cliente":"Editar cliente",360)) {
                var nom=Campo(f,"Nombre",original?.Nombre,18);
                var tel=Campo(f,"Teléfono (6 a 15 dígitos)",original?.Telefono,88);
                var mail=Campo(f,"Correo opcional",original?.Email,158);
                GuardarBoton(f,239).Click+=(s,e)=>{
                    string n=nom.Text.Trim(),t=tel.Text.Trim(),m=mail.Text.Trim();
                    if(n.Length==0||n.Length>100||Regex.Replace(t,@"\D","").Length<6||Regex.Replace(t,@"\D","").Length>15||t.Length>20 ||
                        (m.Length>0&&!Regex.IsMatch(m,@"^[^\s@]+@[^\s@]+\.[^\s@]+$"))) {
                        MessageBox.Show(f,"Revisa nombre, teléfono (6-15 dígitos) y correo.");return;
                    }
                    if(original==null) db.Clientes.Add(new Cliente{Id=db.Clientes.Count==0?1:db.Clientes.Max(a=>a.Id)+1,Nombre=n,Telefono=t,Email=m});
                    else {original.Nombre=n;original.Telefono=t;original.Email=m;}
                    try {Persistir(); f.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(f,ex.Message,"Error al guardar");}
                };
                f.ShowDialog(this);
            }
        }
        private void ProfesionalDialogo(Profesional original) {
            using(var f=Dialogo(original==null?"Nuevo profesional":"Editar profesional",290)) {
                var nom=Campo(f,"Nombre",original?.Nombre,18);
                var esp=Campo(f,"Especialidad",original?.Especialidad,88);
                GuardarBoton(f,169).Click+=(s,e)=>{
                    string n=nom.Text.Trim(),v=esp.Text.Trim();
                    if(n.Length==0||n.Length>100||v.Length==0||v.Length>80){MessageBox.Show(f,"Nombre y especialidad son obligatorios.");return;}
                    if(original==null)db.Profesionales.Add(new Profesional{Id=db.Profesionales.Count==0?1:db.Profesionales.Max(a=>a.Id)+1,Nombre=n,Especialidad=v,Activo=true});
                    else {original.Nombre=n;original.Especialidad=v;}
                    try {Persistir();f.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(f,ex.Message);}
                };
                f.ShowDialog(this);
            }
        }
        private void ServicioDialogo(Servicio original) {
            using(var f=Dialogo(original==null?"Nuevo servicio":"Editar servicio",370)) {
                var nom=Campo(f,"Servicio",original?.Nombre,15);
                var dur=Campo(f,"Duración en minutos (ej. 30)",original==null?"30":original.Minutos.ToString(),85);
                var pre=Campo(f,"Precio en Bs (ej. 35)",original==null?"35":original.Precio.ToString("0.00"),155);
                GuardarBoton(f,239).Click+=(s,e)=>{
                    int minutos;decimal precio;
                    if(nom.Text.Trim().Length==0||nom.Text.Trim().Length>100 || !int.TryParse(dur.Text,out minutos)||minutos<=0 || !decimal.TryParse(pre.Text,out precio)||precio<0||precio>99999999.99m||decimal.Round(precio,2)!=precio){
                        MessageBox.Show(f,"Revisa nombre, duración positiva y precio válido.");return;
                    }
                    if(original==null)db.Servicios.Add(new Servicio{Id=db.Servicios.Count==0?1:db.Servicios.Max(a=>a.Id)+1,Nombre=nom.Text.Trim(),Minutos=minutos,Precio=precio,Activo=true});
                    else {original.Nombre=nom.Text.Trim();original.Minutos=minutos;original.Precio=precio;}
                    try {Persistir();f.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(f,ex.Message);}
                };
                f.ShowDialog(this);
            }
        }
        private sealed class Opcion {public int Id {get;set;} public string Nombre {get;set;} public override string ToString(){return Nombre;} }
        private ComboBox Selector(Form f,string label,IEnumerable<Opcion> opciones,int y,int? seleccion) {
            f.Controls.Add(new Label{Text=label,Left=25,Top=y,Width=470,ForeColor=oro});
            var c=new ComboBox{Left=25,Top=y+25,Width=467,DropDownStyle=ComboBoxStyle.DropDownList};
            foreach(var x in opciones)c.Items.Add(x);
            int idx=-1;for(int i=0;i<c.Items.Count;i++)if(((Opcion)c.Items[i]).Id==seleccion){idx=i;break;}
            c.SelectedIndex=idx>=0?idx:(c.Items.Count>0?0:-1);
            f.Controls.Add(c);return c;
        }
        private void CitaDialogo(Cita original) {
            using(var f=Dialogo(original==null?"Nueva cita":"Editar cita",625)) {
                var cli=Selector(f,"Cliente",db.Clientes.Select(a=>new Opcion{Id=a.Id,Nombre=a.Nombre}),15,original?.IdCliente);
                var pro=Selector(f,"Profesional",db.Profesionales.Where(a=>a.Activo||a.Id==original?.IdProfesional).Select(a=>new Opcion{Id=a.Id,Nombre=a.Nombre}),86,original?.IdProfesional);
                var ser=Selector(f,"Servicio",db.Servicios.Where(a=>a.Activo||a.Id==original?.IdServicio).Select(a=>new Opcion{Id=a.Id,Nombre=a.Nombre+" ("+a.Minutos+" min)"}),157,original?.IdServicio);
                f.Controls.Add(new Label{Text="Fecha y hora de inicio",Left=25,Top=229,Width=467,ForeColor=oro});
                var inicio=new DateTimePicker {Left=25,Top=254,Width=467,Format=DateTimePickerFormat.Custom,CustomFormat="dd/MM/yyyy HH:mm",ShowUpDown=true,Value=original?.Inicio??DateTime.Now.AddHours(1)};
                f.Controls.Add(inicio);
                var observ=Campo(f,"Observaciones (opcional)",original?.Observacion,293);
                var guardar=GuardarBoton(f,415);
                guardar.Click+=(s,e)=>{
                    if(cli.SelectedItem==null||pro.SelectedItem==null||ser.SelectedItem==null){MessageBox.Show(f,"Registra primero cliente, profesional y servicio activos.");return;}
                    int ic=((Opcion)cli.SelectedItem).Id, ip=((Opcion)pro.SelectedItem).Id, ids=((Opcion)ser.SelectedItem).Id;
                    var servicio=db.Servicios.First(a=>a.Id==ids);
                    DateTime i=inicio.Value,fina=i.AddMinutes(servicio.Minutos);
                    if(original==null&&i<DateTime.Now){MessageBox.Show(f,"Selecciona una fecha futura.");return;}
                    if(db.Citas.Any(a=>a.Id!=original?.Id&&a.IdProfesional==ip&&a.Estado!="Cancelada"&&i<a.Fin&&fina>a.Inicio)){
                        MessageBox.Show(f,"Ese profesional ya tiene una cita en el horario seleccionado.");return;
                    }
                    if(observ.Text.Length>250){MessageBox.Show(f,"La observación supera 250 caracteres.");return;}
                    if(original==null)db.Citas.Add(new Cita{Id=db.Citas.Count==0?1:db.Citas.Max(a=>a.Id)+1,IdCliente=ic,IdProfesional=ip,IdServicio=ids,Inicio=i,Fin=fina,Estado="Programada",Observacion=observ.Text.Trim()});
                    else {original.IdCliente=ic;original.IdProfesional=ip;original.IdServicio=ids;original.Inicio=i;original.Fin=fina;original.Observacion=observ.Text.Trim();}
                    try {Persistir();f.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(f,ex.Message);}
                };
                f.ShowDialog(this);
            }
        }
    }
    static class Programa {
        [STAThread] static void Main() {
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            try { Application.Run(new Ventana()); }
            catch(Exception ex) {MessageBox.Show("No fue posible abrir el sistema local:\n"+ex.Message+"\nRevisa el archivo datos.json o datos.json.bak en %LOCALAPPDATA%\\BarberBeautyRC2.", "Error al iniciar",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }
    }
}
