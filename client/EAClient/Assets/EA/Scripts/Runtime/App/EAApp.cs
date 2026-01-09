using UnityEngine;

namespace EA.Runtime
{
    public static class EAApp
    {
        private static bool _booted;

        public static bool IsBooted => _booted;

        public static void EnsureBooted()
        {
            if (_booted) return;
            _booted = true;

            EALog.Info($"Booted. Unity={Application.unityVersion} Platform={Application.platform} Env={Application.version}");
        }
    }
}
