using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;
using TimbreVirtual.Models;
using System.Net.Sockets;

namespace TimbreVirtual
{
    public partial class FrmDoctorConfig : DevExpress.XtraEditors.XtraForm
    {
        private AppConfig _config;
        private bool _modoEdicion;
        public FrmDoctorConfig(bool modoEdicion = false)
        {
            InitializeComponent();
            _modoEdicion = modoEdicion;
            LoadConfig();
        }
        private void LoadConfig()
        {
            _config = ConfigHelper.Load() ?? new AppConfig();

            txtNombre.Text = _config.Nombre;

            if (int.TryParse(_config.Consultorio, out int consultorio))
                spConsultorio.Value = consultorio;

            txtIP.Text = _config.ServidorIP;

            // Cambiar texto según modo
            if (_modoEdicion)
                btnGuardar.Text = "GUARDAR CAMBIOS";
        }
        private bool EsIPValida(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                return false;

            return System.Net.IPAddress.TryParse(ip, out _);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                XtraMessageBox.Show("Ingresa el nombre del doctor", "Validación");
                return;
            }

            if (spConsultorio.Value <= 0)
            {
                XtraMessageBox.Show("Ingresa un número de consultorio válido", "Validación");
                return;
            }

            if (!EsIPValida(txtIP.Text))
            {
                XtraMessageBox.Show("Ingresa una IP válida de la asistente", "Validación");
                return;
            }

            _config.Nombre = txtNombre.Text.Trim();
            _config.Consultorio = spConsultorio.Value.ToString();
            _config.ServidorIP = txtIP.Text.Trim();
            _config.Rol = "Doctor";

            ConfigHelper.Save(_config);

            if (!_modoEdicion)
                new FrmDoctor().Show();

            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var result = XtraMessageBox.Show(
             "¿Deseas cancelar sin guardar los cambios?",
             "Confirmación",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Si venimos desde edición, solo cerrar y volver al Doctor
            if (_modoEdicion)
            {
                this.Close();
                return;
            }

            // Primera configuración
            var config = ConfigHelper.Load();

            if (config != null &&
                config.Rol == "Doctor" &&
                !string.IsNullOrWhiteSpace(config.Nombre) &&
                !string.IsNullOrWhiteSpace(config.Consultorio))
            {
                new FrmDoctor().Show();
            }
            else
            {
                new FrmConfig().Show(); // selector Doctor / Asistente
            }

            this.Close();
        }
        private void ProbarConexion(string ip)
        {
            using (TcpClient client = new TcpClient())
            {
                // Timeout corto (2 segundos)
                var result = client.BeginConnect(ip, 9000, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(2000);

                if (!success)
                    throw new Exception("Tiempo de espera agotado");

                client.EndConnect(result);
            }
        }


        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            if (!EsIPValida(txtIP.Text))
            {
                XtraMessageBox.Show(
                    "Ingresa una IP válida",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ProbarConexion(txtIP.Text.Trim());

                XtraMessageBox.Show(
                    "Conexión exitosa con la asistente",
                    "Correcto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "No se pudo conectar con la asistente\n\n" + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}