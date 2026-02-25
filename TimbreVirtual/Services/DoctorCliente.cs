using System.Text;
using System.Net.Sockets;
using Newtonsoft.Json;
using TimbreVirtual.Models;
using System;

namespace TimbreVirtual.Services
{
    public static class DoctorClient
    {
        public static void SendNotification(Notificacion notif)
        {
            var config = ConfigHelper.Load();

            // ✅ VALIDACIÓN AQUÍ
            if (config == null || string.IsNullOrWhiteSpace(config.ServidorIP))
                throw new Exception("No está configurada la IP de la asistente");

            using (TcpClient client = new TcpClient())
            {
                client.Connect(config.ServidorIP, 9000);

                string json = JsonConvert.SerializeObject(notif);
                byte[] data = Encoding.UTF8.GetBytes(json);

                using (NetworkStream stream = client.GetStream())
                {
                    stream.Write(data, 0, data.Length);
                }
            }
        }
    }
}
