namespace EA.Scenes
{
    /// <summary>
    /// Canonical scene names used by runtime flow and tests.
    /// Must match the Unity scene asset names in Assets/EA/Scenes/*.unity.
    /// </summary>
    public static class EAScenes
    {
        public const string Bootstrap       = "Bootstrap";
        public const string Login           = "Login";
        public const string CharacterSelect = "CharacterSelect";
        public const string HavenHub        = "HavenHub";

        public static readonly string[] All =
        {
            Bootstrap,
            Login,
            CharacterSelect,
            HavenHub
        };
    }
}
