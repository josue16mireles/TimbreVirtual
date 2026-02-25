using System.IO;
using Newtonsoft.Json;
using System.Windows.Forms;

namespace TimbreVirtual.Models
{
    public static class ConfigHelper
    {
        public static string ConfigPath =>
        Path.Combine(Application.StartupPath, "config.json");

        public static void Save(AppConfig config)
        {
            var json = JsonConvert.SerializeObject(config, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
        }

        public static AppConfig Load()
        {
            if (!File.Exists(ConfigPath))
                return null;

            var json = File.ReadAllText(ConfigPath);
            return JsonConvert.DeserializeObject<AppConfig>(json);
        }
    }
}
