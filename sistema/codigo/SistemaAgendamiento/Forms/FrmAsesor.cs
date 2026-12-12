using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace SistemaAgendamiento.Forms
{
    internal sealed class FrmAsesor : Form
    {
        private static readonly HttpClient ClienteHttp = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };
        private readonly PictureBox vista = new PictureBox();
        private readonly TextBox pedido = new EntradaConLimite();
        private readonly TextBox resultado = new TextBox();
        private readonly CheckBox consentimiento = new CheckBox();
        private readonly Button cargar = new Button();
        private readonly Button generar = new Button();
        private readonly Label estado = new Label();
        private readonly CancellationTokenSource cancelacion = new CancellationTokenSource();
        private byte[] foto;
        private bool consultaActiva;

        internal FrmAsesor()
        {
            Text = "Asesor de estilo";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(850, 575);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Estilo.Fondo;
            ForeColor = Estilo.Texto;
            Font = new Font("Segoe UI", 10);
            var titulo = new Label
            {
                Text = Text, Font = Estilo.Titulo(26), ForeColor = Estilo.Oro,
                Bounds = new Rectangle(24, 18, 790, 58)
            };
            vista.Bounds = new Rectangle(26, 90, 277, 303);
            vista.BackColor = Estilo.Superficie;
            vista.SizeMode = PictureBoxSizeMode.Zoom;
            vista.AccessibleName = "Foto del cliente";
            cargar.Text = "Elegir foto";
            cargar.SetBounds(26, 406, 277, 41);
            Estilo.Boton(cargar, false);
            cargar.Click += (s, e) => ElegirFoto();

            var etiqueta = new Label
            {
                Text = "¿Qué quiere probar el cliente? (opcional)",
                Bounds = new Rectangle(328, 90, 496, 24)
            };
            pedido.Bounds = new Rectangle(328, 119, 496, 67);
            pedido.Multiline = true;
            pedido.MaxLength = 450;
            pedido.AccessibleName = etiqueta.Text;
            Estilo.Campo(pedido);
            consentimiento.Text = "El cliente autoriza enviar a OpenAI esta foto y las preferencias indicadas.";
            consentimiento.Bounds = new Rectangle(328, 195, 496, 47);
            consentimiento.CheckedChanged += (s, e) => ActualizarBoton();
            generar.Text = "Sugerir estilos";
            generar.SetBounds(328, 246, 192, 42);
            Estilo.Boton(generar, true);
            generar.Click += async (s, e) => await Consultar();
            resultado.Bounds = new Rectangle(328, 306, 496, 211);
            resultado.Multiline = true;
            resultado.ReadOnly = true;
            resultado.ScrollBars = ScrollBars.Vertical;
            resultado.AccessibleName = "Recomendaciones de estilo";
            Estilo.Campo(resultado);
            estado.Bounds = new Rectangle(328, 529, 496, 40);
            estado.ForeColor = Estilo.Secundario;
            estado.Text = string.IsNullOrWhiteSpace(Clave()) ? "Asesor opcional. Configura OPENAI_API_KEY para activarlo." : "Carga una foto JPEG o PNG.";
            Controls.AddRange(new Control[] { titulo, vista, cargar, etiqueta, pedido, consentimiento, generar, resultado, estado });
            ActualizarBoton();
        }

        private static string Clave() => Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        private void ActualizarBoton()
        {
            generar.Enabled = foto != null && consentimiento.Checked && !consultaActiva && !string.IsNullOrWhiteSpace(Clave());
        }

        private void ElegirFoto()
        {
            using (var archivo = new OpenFileDialog { Filter = "Fotos (JPEG, PNG)|*.jpg;*.jpeg;*.png", CheckFileExists = true })
            {
                if (archivo.ShowDialog(this) != DialogResult.OK) return;
                foto = null;
                var fotoAnterior = vista.Image;
                vista.Image = null;
                fotoAnterior?.Dispose();
                consentimiento.Checked = false;
                resultado.Clear();
                ActualizarBoton();
                try
                {
                    using (var flujo = File.OpenRead(archivo.FileName))
                    {
                        if (flujo.Length > 15 * 1024 * 1024)
                        {
                            MessageBox.Show(this, "Elige una foto menor a 15 MB.");
                            return;
                        }
                        using (var original = Image.FromStream(flujo, false, true))
                        {
                            if (original.RawFormat.Guid != ImageFormat.Jpeg.Guid && original.RawFormat.Guid != ImageFormat.Png.Guid)
                                throw new ArgumentException("Formato de imagen no admitido.");
                            if ((long)original.Width * original.Height > 45000000)
                                throw new ArgumentException("La imagen es demasiado grande.");
                            float escala = Math.Min(1, 1200f / Math.Max(original.Width, original.Height));
                            var imagen = new Bitmap(Math.Max(1, (int)(original.Width * escala)), Math.Max(1, (int)(original.Height * escala)));
                            try
                            {
                                using (var lienzo = Graphics.FromImage(imagen))
                                using (var datos = new MemoryStream())
                                {
                                    lienzo.Clear(Color.White);
                                    lienzo.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                    lienzo.DrawImage(original, 0, 0, imagen.Width, imagen.Height);
                                    imagen.Save(datos, ImageFormat.Jpeg);
                                    foto = datos.ToArray();
                                }
                            }
                            catch { imagen.Dispose(); throw; }
                            vista.Image = imagen;
                        }
                    }
                    estado.Text = string.IsNullOrWhiteSpace(Clave()) ? "Asesor opcional. Configura OPENAI_API_KEY para activarlo." :
                        "Confirma que el cliente autorizó el envío.";
                    ActualizarBoton();
                }
                catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is UnauthorizedAccessException ||
                    ex is System.Runtime.InteropServices.ExternalException || ex is OutOfMemoryException)
                {
                    estado.Text = "No se pudo leer la foto. Elige un JPEG o PNG válido.";
                }
            }
        }

        private async Task Consultar()
        {
            if (!generar.Enabled || consultaActiva) return;
            consultaActiva = true;
            cargar.Enabled = pedido.Enabled = consentimiento.Enabled = false;
            ActualizarBoton();
            resultado.Clear();
            estado.Text = "Preparando recomendaciones…";
            try
            {
                string sugerencias = await SolicitarEstilos(foto, pedido.Text.Trim(), cancelacion.Token);
                if (IsDisposed) return;
                resultado.Text = sugerencias;
                estado.Text = "Sugerencias listas para comentar con el cliente.";
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed) estado.Text = "La consulta tardó demasiado. Puedes intentarla de nuevo.";
            }
            catch (EstiloApiException ex)
            {
                if (!IsDisposed) estado.Text = ex.Message;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Error en el asesor de estilo: {0}", ex.GetType().Name);
                if (!IsDisposed) estado.Text = "El asesor no pudo responder. Comprueba la conexión e inténtalo de nuevo.";
            }
            finally
            {
                consultaActiva = false;
                if (IsDisposed) cancelacion.Dispose();
                else
                {
                    cargar.Enabled = pedido.Enabled = consentimiento.Enabled = true;
                    ActualizarBoton();
                }
            }
        }

        private static async Task<string> SolicitarEstilos(byte[] imagen, string preferencias, CancellationToken token)
        {
            var json = new JavaScriptSerializer { MaxJsonLength = 10000000 };
            string modelo = Environment.GetEnvironmentVariable("BARBER_OPENAI_MODEL");
            var solicitud = new
            {
                model = string.IsNullOrWhiteSpace(modelo) ? "gpt-4.1-mini" : modelo.Trim(),
                store = false,
                max_output_tokens = 750,
                instructions = "Eres un asesor de barbería y salón. Responde en español y texto plano. Da tres opciones concretas de corte, peinado, color o diseño según preferencias y cabello visible. Para cada una da un nombre, por qué encaja y qué pedir al profesional, más mantenimiento. Si el cabello no se ve, indica qué foto se necesita. No identifiques a nadie ni infieras edad, género, etnia, salud u otros rasgos sensibles. No valores el atractivo. Presenta las opciones como sugerencias, no garantías.",
                input = new[]
                {
                    new
                    {
                        role = "user",
                        content = new object[]
                        {
                            new { type = "input_text", text = "Preferencias indicadas por el cliente: " + preferencias },
                            new { type = "input_image", image_url = "data:image/jpeg;base64," + Convert.ToBase64String(imagen), detail = "auto" }
                        }
                    }
                }
            };
            using (var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses"))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Clave().Trim());
                req.Content = new StringContent(json.Serialize(solicitud), Encoding.UTF8, "application/json");
                using (var respuesta = await ClienteHttp.SendAsync(req, token))
                {
                    if (!respuesta.IsSuccessStatusCode)
                    {
                        int estado = (int)respuesta.StatusCode;
                        throw new EstiloApiException(estado == 401 || estado == 403 ? "Comprueba la clave y su acceso al modelo." :
                            estado == 429 ? "La cuenta alcanzó un límite de uso. Intenta más tarde o revisa su saldo." :
                            "OpenAI no pudo procesar la consulta (" + estado + ").");
                    }
                    var cuerpo = json.DeserializeObject(await respuesta.Content.ReadAsStringAsync()) as Dictionary<string, object>;
                    string texto = ObtenerTexto(cuerpo);
                    if (string.IsNullOrWhiteSpace(texto)) throw new EstiloApiException("No se recibieron sugerencias. Prueba con otra foto.");
                    return texto.Replace("\r\n", "\n").Replace("\n", "\r\n");
                }
            }
        }

        private static string ObtenerTexto(Dictionary<string, object> cuerpo)
        {
            var frases = new List<string>();
            foreach (var item in Elementos(cuerpo, "output"))
                foreach (var bloque in Elementos(item, "content"))
                    if (bloque.TryGetValue("type", out object tipo) &&
                        Equals(tipo, "output_text") && bloque.TryGetValue("text", out object texto))
                        frases.Add(Convert.ToString(texto));
            return string.Join("\n", frases);
        }

        private static IEnumerable<Dictionary<string, object>> Elementos(Dictionary<string, object> entrada, string clave)
        {
            if (entrada == null || !entrada.TryGetValue(clave, out object lista) || !(lista is object[] elementos)) yield break;
            foreach (var elemento in elementos)
                if (elemento is Dictionary<string, object> diccionario) yield return diccionario;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !IsDisposed)
            {
                cancelacion.Cancel();
                if (!consultaActiva) cancelacion.Dispose();
                vista.Image?.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class EstiloApiException : Exception
        {
            internal EstiloApiException(string mensaje) : base(mensaje) { }
        }
    }

    public partial class FrmMenu
    {
        private void AbrirAsesor()
        {
            using (var asesor = new FrmAsesor()) asesor.ShowDialog(this);
        }
    }
}
