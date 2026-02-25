using System;
using System.Windows.Forms;
using TimbreVirtual.Models;

namespace TimbreVirtual
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var config = ConfigHelper.Load();

            if (config == null)
            {
                Application.Run(new FrmConfig());
            }
            else if (config.Rol == "Doctor" &&
                    (string.IsNullOrEmpty(config.Nombre) ||
                     string.IsNullOrEmpty(config.Consultorio)))
            {
                Application.Run(new FrmDoctorConfig());
            }
            else if (config.Rol == "Doctor")
            {
                Application.Run(new FrmDoctor());
            }
            else
            {
                Application.Run(new FrmAsistente());
            }
        }
    }
}
