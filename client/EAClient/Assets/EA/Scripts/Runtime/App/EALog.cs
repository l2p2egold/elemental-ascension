using UnityEngine;

namespace EA.Runtime
{
    public static class EALog
    {
        public static bool Enabled = true;

        public static void Info(string message)
        {
            if (!Enabled) return;
            Debug.Log($"[EA] {message}");
        }

        public static void Warn(string message)
        {
            if (!Enabled) return;
            Debug.LogWarning($"[EA] {message}");
        }

        public static void Error(string message)
        {
            if (!Enabled) return;
            Debug.LogError($"[EA] {message}");
        }
    }
}
