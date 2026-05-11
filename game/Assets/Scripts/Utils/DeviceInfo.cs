using UnityEngine;

namespace Momentum.Utils
{
    public static class DeviceInfo
    {
        private const string DeviceIdKey = "momentum_device_id";

        public static string GetDeviceId()
        {
            var id = PlayerPrefs.GetString(DeviceIdKey, null);
            if (!string.IsNullOrEmpty(id)) return id;

            // Premier lancement : générer et persister un ID stable
            id = System.Guid.NewGuid().ToString("N");
            PlayerPrefs.SetString(DeviceIdKey, id);
            PlayerPrefs.Save();
            return id;
        }

        public static string Platform => Application.platform.ToString();
        public static string AppVersion => Application.version;
    }
}
