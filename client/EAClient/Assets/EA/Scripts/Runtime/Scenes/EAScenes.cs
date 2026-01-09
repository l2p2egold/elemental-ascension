using System;

namespace EA.Runtime.Scenes
{
    /// <summary>
    /// Canonical scene names (must match the .unity filenames in Assets/EA/Scenes).
    /// Keep all scene references centralized here to avoid string drift.
    /// </summary>
    public static class EAScenes
    {
        public const string Bootstrap = "Bootstrap";
        public const string Login = "Login";
        public const string CharacterSelect = "CharacterSelect";
        public const string HavenHub = "HavenHub";

        public static readonly string[] All = { Bootstrap, Login, CharacterSelect, HavenHub };

        public static void ValidateNotEmpty(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
                throw new ArgumentException("sceneName is null/empty", nameof(sceneName));
        }
    }
}
