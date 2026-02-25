using System;
using System.Windows.Forms;
using TimbreVirtual.Models;
using TimbreVirtual.Services;
using System.Net;
using System.Net.Sockets;
using System.Media;
using System.IO;
using System.Drawing;
using System.Collections.Generic;

namespace TimbreVirtual
{
    public partial class FrmAsistente : DevExpress.XtraEditors.XtraForm
    {
        // Mantiene la última notificación por consultorio
        private Dictionary<string, NotificacionItem> _ultimasPorConsultorio =
            new Dictionary<string, NotificacionItem>();

        private string ObtenerIPLocal()
        {
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }

            return "No se pudo detectar IP";
        }
        private void MostrarIP()
        {
            string ip = ObtenerIPLocal();
            lblIP.Text = ip;
        }

        private AsistenteServer _server;

        public FrmAsistente()
        {
            InitializeComponent();
            StartServer();
            MostrarIP();
        }

        private void StartServer()
        {
            _server = new AsistenteServer();
            _server.OnNotificacionRecibida += Server_OnNotificacionRecibida;
            _server.Start();
        }

        private void Server_OnNotificacionRecibida(Notificacion notif)
        {
            // ⚠️ Viene desde otro hilo
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    MostrarNotificacion(notif);
                    ReproducirSonido();
                }));
            }
            else
            {
                MostrarNotificacion(notif);
            }
        }
        private void MostrarNotificacion(Notificacion notif)
        {

            // Texto que se mostrará en la lista
            string texto =
                $"{notif.Hora} - {notif.Doctor} (Consultorio {notif.Consultorio}) {notif.Estado}";

            // 🔑 Usamos el consultorio como clave
            string claveConsultorio = notif.Consultorio;

            // Si ya existe una notificación previa de ese consultorio, la quitamos
            if (_ultimasPorConsultorio.ContainsKey(claveConsultorio))
            {
                var itemAnterior = _ultimasPorConsultorio[claveConsultorio];
                lstNotificaciones.Items.Remove(itemAnterior);
            }

            // Creamos el nuevo item
            var nuevoItem = new NotificacionItem
            {
                Consultorio = notif.Consultorio,
                Texto = texto
            };

            // Guardamos la última notificación de ese consultorio
            _ultimasPorConsultorio[claveConsultorio] = nuevoItem;

            // Insertamos siempre arriba
            lstNotificaciones.Items.Insert(0, nuevoItem);

            // -------- ALERTA VISUAL --------
            string titulo = notif.Estado == "DISPONIBLE"
                ? "Consultorio Disponible"
                : "Consultorio Ocupado";

            string mensaje =
                $"{notif.Doctor}\n" +
                $"Consultorio {notif.Consultorio}\n" +
                $"Hora: {notif.Hora}\n" +
                $"{notif.Estado}";

            alertControl1.Show(this,
                new DevExpress.XtraBars.Alerter.AlertInfo(
                    titulo,
                    mensaje
                ));
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _server?.Stop();
            base.OnFormClosing(e);
        }
        private void ReproducirSonido()
        {
            try
            {
                string ruta = Path.Combine(
                    Application.StartupPath,
                    "Sounds",
                    "timbre.wav");

                if (!File.Exists(ruta))
                    return;

                SoundPlayer player = new SoundPlayer(ruta);
                player.Play(); // No bloquea la UI
            }
            catch
            {
                // No hacemos nada si falla el sonido
            }
        }

        private TcpListener _listener;
        private void FrmAsistente_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Detener servidor, hilos, sonidos, etc.
                Application.ExitThread();
                _listener?.Stop();
            }
            finally
            {
                // 🔥 Mata el proceso completamente
                Environment.Exit(0);
            }
        }
    }
}