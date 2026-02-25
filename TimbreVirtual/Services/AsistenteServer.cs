using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;
using TimbreVirtual.Models;

namespace TimbreVirtual.Services
{
    public class AsistenteServer
    {
        private TcpListener _listener;
        private Thread _thread;
        private bool _running;

        public delegate void NotificacionRecibidaHandler(Notificacion notif);
        public event NotificacionRecibidaHandler OnNotificacionRecibida;

        public void Start(int port = 9000)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _running = true;

            _thread = new Thread(ListenLoop);
            _thread.IsBackground = true;
            _thread.Start();
        }

        private void ListenLoop()
        {
            while (_running)
            {
                try
                {
                    if (!_listener.Pending())
                    {
                        Thread.Sleep(100);
                        continue;
                    }

                    var client = _listener.AcceptTcpClient();

                    using (client)
                    {
                        var stream = client.GetStream();
                        byte[] buffer = new byte[4096];
                        int bytes = stream.Read(buffer, 0, buffer.Length);

                        string json = Encoding.UTF8.GetString(buffer, 0, bytes);
                        var notif = JsonConvert.DeserializeObject<Notificacion>(json);

                        OnNotificacionRecibida?.Invoke(notif);
                    }
                }
                catch (SocketException)
                {
                    // 🔥 Sale cuando el listener se detiene
                    break;
                }
                catch
                {
                    // otros errores ignorados
                }
            }
        }

        public void Stop()
        {
            _running = false;

            try
            {
                _listener?.Stop();
            }
            catch { }

            // Espera a que el hilo termine
            if (_thread != null && _thread.IsAlive)
                _thread.Join(500);
        }
    }
}
