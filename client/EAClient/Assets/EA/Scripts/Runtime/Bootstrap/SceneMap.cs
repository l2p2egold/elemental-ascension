using System;
using System.Collections.Generic;

namespace EA.Runtime.Bootstrap
{
    public static class SceneMap
    {
        private static readonly Dictionary<SceneId, string> Map = new()
        {
            { SceneId.Bootstrap, "Bootstrap" },
            { SceneId.Login, "Login" },
            { SceneId.CharacterSelect, "CharacterSelect" },
            { SceneId.HavenHub, "HavenHub" },
        };

        public static string Name(SceneId id)
        {
            if (!Map.TryGetValue(id, out var sceneName))
                throw new ArgumentOutOfRangeException(nameof(id), id, "SceneId not mapped.");
            return sceneName;
        }
    }
}
