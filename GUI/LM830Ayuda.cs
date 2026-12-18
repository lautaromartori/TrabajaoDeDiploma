using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LM830GUI
{
    internal static class LM830Ayuda
    {
        internal static readonly string LM830Carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Ayuda");

        private static readonly Dictionary<string, string> LM830_temaPorPantalla = new Dictionary<string, string>
        {
            { "LM830FrmConexionInicial", "conexion.html" },
            { "LM830Login", "login.html" },
            { "LM830Menu", "menu.html" },
            { "LM830frmRegistrarCliente", "registrar-cliente.html" },
            { "LM830frmSaldo", "consultar-saldo.html" },
            { "LM830frmVenta", "registrar-venta.html" },
            { "LM830frmComprobantes", "comprobantes.html" },
            { "LM830frmReclamo", "registrar-reclamo.html" },
            { "LM830frmResolverReclamos", "resolver-reclamos.html" },
            { "LM830frmGestionProductos", "productos.html" },
            { "LM830frmPremios", "premios-canjeables.html" },
            { "LM830frmAutorizarCanjes", "autorizar-canjes.html" },
            { "LM830frmEntregarPremio", "entregar-premio.html" },
            { "LM830frmAnularCanje", "anular-canje.html" },
            { "LM830frmGestionPremios", "administrar-premios.html" },
            { "LM830FormBitacora", "bitacora-eventos.html" },
            { "LM830frmBitacoraCambios", "bitacora-cambios.html" },
            { "LM830Usuarios", "usuarios.html" },
            { "LM830frmGestionPerfiles", "perfiles.html" },
            { "LM830FormBackup", "backup-restore.html" },
            { "LM830FormRestore", "backup-restore.html" },
            { "LM830frmReparacionDV", "digito-verificador.html" },
            { "LM830CambiarIdioma", "idioma-y-clave.html" },
            { "LM830CambiarContraseña", "idioma-y-clave.html" },
        };

        internal static readonly List<KeyValuePair<string, string>> LM830Temas = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>("Inicio", "index.html"),
            new KeyValuePair<string, string>("Primer inicio y conexión", "conexion.html"),
            new KeyValuePair<string, string>("Iniciar sesión", "login.html"),
            new KeyValuePair<string, string>("Menú principal", "menu.html"),
            new KeyValuePair<string, string>("Registrar venta", "registrar-venta.html"),
            new KeyValuePair<string, string>("Registrar cliente", "registrar-cliente.html"),
            new KeyValuePair<string, string>("Consultar saldo", "consultar-saldo.html"),
            new KeyValuePair<string, string>("Registrar reclamo", "registrar-reclamo.html"),
            new KeyValuePair<string, string>("Resolver reclamos", "resolver-reclamos.html"),
            new KeyValuePair<string, string>("Comprobantes (PDF, XML y JSON)", "comprobantes.html"),
            new KeyValuePair<string, string>("Productos", "productos.html"),
            new KeyValuePair<string, string>("Registrar solicitud de canje", "premios-canjeables.html"),
            new KeyValuePair<string, string>("Autorizar canjes", "autorizar-canjes.html"),
            new KeyValuePair<string, string>("Entregar premio", "entregar-premio.html"),
            new KeyValuePair<string, string>("Anular canje", "anular-canje.html"),
            new KeyValuePair<string, string>("Administrar premios", "administrar-premios.html"),
            new KeyValuePair<string, string>("Usuarios", "usuarios.html"),
            new KeyValuePair<string, string>("Perfiles y permisos", "perfiles.html"),
            new KeyValuePair<string, string>("Bitácora de eventos", "bitacora-eventos.html"),
            new KeyValuePair<string, string>("Bitácora de cambios", "bitacora-cambios.html"),
            new KeyValuePair<string, string>("Backup y restore", "backup-restore.html"),
            new KeyValuePair<string, string>("Dígitos verificadores", "digito-verificador.html"),
            new KeyValuePair<string, string>("Idioma y contraseña", "idioma-y-clave.html"),
        };

        private static LM830frmAyuda? LM830_ventana;

        public static void LM830Mostrar(Form? LM830pantalla)
        {
            string LM830archivo = "index.html";
            if (LM830pantalla != null && LM830_temaPorPantalla.TryGetValue(LM830pantalla.GetType().Name, out string? LM830tema))
                LM830archivo = LM830tema;
            LM830MostrarTema(LM830archivo);
        }

        public static void LM830MostrarTema(string LM830archivo)
        {
            if (LM830_ventana == null || LM830_ventana.IsDisposed) LM830_ventana = new LM830frmAyuda();
            LM830_ventana.LM830Abrir(LM830archivo);
            LM830_ventana.Show();
            LM830_ventana.Activate();
        }
    }

    internal sealed class LM830FiltroAyuda : IMessageFilter
    {
        private const int LM830WM_KEYDOWN = 0x0100;

        public bool PreFilterMessage(ref Message LM830m)
        {
            if (LM830m.Msg != LM830WM_KEYDOWN || (Keys)(int)LM830m.WParam != Keys.F1) return false;
            Form? LM830activa = Form.ActiveForm;
            if (LM830activa is LM830frmAyuda) return true;
            LM830Ayuda.LM830Mostrar(LM830activa);
            return true;
        }
    }

    internal sealed class LM830frmAyuda : Form
    {
        private readonly ListBox LM830lstTemas = new ListBox();
        private readonly WebBrowser LM830navegador = new WebBrowser();

        public LM830frmAyuda()
        {
            Text = "Ayuda - Le Marchant";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(700, 450);

            LM830lstTemas.Dock = DockStyle.Left;
            LM830lstTemas.Width = 250;
            LM830lstTemas.Font = new Font("Segoe UI", 10F);
            LM830lstTemas.IntegralHeight = false;
            foreach (var LM830t in LM830Ayuda.LM830Temas) LM830lstTemas.Items.Add(LM830t.Key);
            LM830lstTemas.SelectedIndexChanged += (LM830s, LM830e) =>
            {
                if (LM830lstTemas.SelectedIndex >= 0) LM830Navegar(LM830Ayuda.LM830Temas[LM830lstTemas.SelectedIndex].Value);
            };

            LM830navegador.Dock = DockStyle.Fill;
            LM830navegador.ScriptErrorsSuppressed = true;
            LM830navegador.IsWebBrowserContextMenuEnabled = false;

            Controls.Add(LM830navegador);
            Controls.Add(LM830lstTemas);
        }

        public void LM830Abrir(string LM830archivo)
        {
            int LM830i = LM830Ayuda.LM830Temas.FindIndex(LM830t => LM830t.Value == LM830archivo);
            if (LM830i >= 0 && LM830lstTemas.SelectedIndex != LM830i) LM830lstTemas.SelectedIndex = LM830i;
            else LM830Navegar(LM830archivo);
        }

        private void LM830Navegar(string LM830archivo)
        {
            string LM830ruta = Path.Combine(LM830Ayuda.LM830Carpeta, LM830archivo);
            if (File.Exists(LM830ruta))
                LM830navegador.Navigate(new Uri(LM830ruta));
            else
                LM830navegador.DocumentText = "<html><body style='font-family:Segoe UI'><h2>Ayuda no disponible</h2><p>No se encontró el archivo " + LM830archivo + ".</p></body></html>";
        }
    }
}
