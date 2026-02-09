using Newtonsoft.Json;
using System.IO;

namespace SesPaneli
{
    internal static class SettingsManager
    {
        private static string filePath = "settings.json";

        public static void Save(AppSettings settings)
        {
            string json = JsonConvert.SerializeObject(
                settings,
                Formatting.Indented
            );

            File.WriteAllText(filePath, json);
        }

        public static AppSettings Load()
        {
            if (!File.Exists(filePath))
            {
                return new AppSettings
                {
                    VirtualCableDeviceNumber = -1,
                    LocalDeviceNumber = -1
                };
            }

            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<AppSettings>(json);
        }
    }
}