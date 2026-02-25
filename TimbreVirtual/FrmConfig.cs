using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;
using TimbreVirtual.Models;

namespace TimbreVirtual
{
    public partial class FrmConfig : DevExpress.XtraEditors.XtraForm
    {
        public FrmConfig()
        {
            InitializeComponent();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (rgRol.EditValue == null)
            {
                XtraMessageBox.Show(
                    "Selecciona si será Doctor o Asistente",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string rol = rgRol.EditValue.ToString();

            ConfigHelper.Save(new AppConfig { Rol = rol });

            if (rol == "Doctor")
            {
                new FrmDoctorConfig().Show();
            }
            else
            {
                new FrmAsistente().Show();
            }

            this.Hide();
        }
    }
}