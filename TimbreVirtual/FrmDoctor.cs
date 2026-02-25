using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;
using TimbreVirtual.Models;
using TimbreVirtual.Services;

namespace TimbreVirtual
{
    public partial class FrmDoctor : DevExpress.XtraEditors.XtraForm
    {
        private AppConfig _config;
        public FrmDoctor()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            _config = ConfigHelper.Load();

            lblDoctor.Text = $"{_config.Nombre}";
            lblConsultorio.Text = $"{_config.Consultorio}";
        }
        private void EnviarEstado(string estado) 
        {
            try
            {
                // 🔄 SIEMPRE cargar la configuración actual
                var config = ConfigHelper.Load();

                if (config == null)
                {
                    XtraMessageBox.Show(
                        "No existe configuración del médico",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                var notif = new Notificacion
                {
                    Doctor = config.Nombre,
                    Consultorio = config.Consultorio,
                    Hora = DateTime.Now.ToString("HH:mm"),
                    Estado = estado
                };

                DoctorClient.SendNotification(notif);

                XtraMessageBox.Show(
                    $"Consultorio marcado como {estado}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "No se pudo enviar la notificación\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnDisponible_Click(object sender, EventArgs e)
        {
            EnviarEstado("DISPONIBLE");
        }

        private void CargarInfo()
        {
            var config = ConfigHelper.Load();

            lblDoctor.Text = config.Nombre;
            lblConsultorio.Text = $"Consultorio {config.Consultorio}";
        }


        private void btnEditarInfo_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmDoctorConfig(modoEdicion: true))
            {
                frm.ShowDialog();
            }

            CargarInfo(); // recargar nombre/consultorio en pantalla
        }

        private void FrmDoctor_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Detener servidor, hilos, sonidos, etc.
                Application.ExitThread();
            }
            finally
            {
                // 🔥 Mata el proceso completamente
                Environment.Exit(0);
            }
        }

        private void btnOcupado_Click(object sender, EventArgs e)
        {
            EnviarEstado("OCUPADO");
        }
    }
}