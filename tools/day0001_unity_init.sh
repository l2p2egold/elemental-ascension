#!/usr/bin/env bash
set -euo pipefail

UNITY_DIR="${1:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)/client/ElementalAscension}"

if [[ ! -d "$UNITY_DIR/Assets" || ! -d "$UNITY_DIR/ProjectSettings" || ! -d "$UNITY_DIR/Packages" ]]; then
  echo "ERROR: Unity project not found at: $UNITY_DIR"
  echo ""
  echo "Create a Unity URP project there via Unity Hub FIRST."
  echo "Then rerun:"
  echo "  $0 \"$UNITY_DIR\""
  exit 1
fi

echo "Using Unity project: $UNITY_DIR"

# --- Create folder structure (inside Unity project)
mkdir -p \
  "$UNITY_DIR/Assets/EA/_Core/Bootstrap" \
  "$UNITY_DIR/Assets/EA/_Core/Config" \
  "$UNITY_DIR/Assets/EA/_Core/Scenes" \
  "$UNITY_DIR/Assets/EA/_Core/UI" \
  "$UNITY_DIR/Assets/EA/Art" \
  "$UNITY_DIR/Assets/EA/Audio" \
  "$UNITY_DIR/Assets/EA/Prefabs" \
  "$UNITY_DIR/Assets/EA/Scenes" \
  "$UNITY_DIR/Assets/EA/Scripts/Runtime/Bootstrap" \
  "$UNITY_DIR/Assets/EA/Scripts/Runtime/Util" \
  "$UNITY_DIR/Assets/EA/Scripts/Editor"

# --- Write C# files
cat > "$UNITY_DIR/Assets/EA/Scripts/Runtime/Bootstrap/SceneId.cs" <<'CS'
namespace EA.Runtime.Bootstrap
{
    public enum SceneId
    {
        Bootstrap = 0,
        Login = 1,
        CharacterSelect = 2,
        HavenHub = 3
    }
}
CS

cat > "$UNITY_DIR/Assets/EA/Scripts/Runtime/Bootstrap/SceneMap.cs" <<'CS'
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
CS

cat > "$UNITY_DIR/Assets/EA/Scripts/Runtime/Bootstrap/Bootstrapper.cs" <<'CS'
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EA.Runtime.Bootstrap
{
    public sealed class Bootstrapper : MonoBehaviour
    {
        private static Bootstrapper _instance;

        [Header("Boot Target")]
        [SerializeField] private SceneId _firstScene = SceneId.Login;

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            Application.targetFrameRate = 60;
            LoadFirstScene();
        }

        private void LoadFirstScene()
        {
            var targetName = SceneMap.Name(_firstScene);
            if (SceneManager.GetActiveScene().name == targetName)
                return;

            SceneManager.LoadScene(targetName, LoadSceneMode.Single);
        }
    }
}
CS

# --- Ensure packages exist in Packages/manifest.json
python3 - <<'PY'
import json, pathlib, sys

unity_dir = pathlib.Path(sys.argv[1]).expanduser().resolve()
manifest = unity_dir / "Packages" / "manifest.json"

data = json.loads(manifest.read_text(encoding="utf-8"))
deps = data.setdefault("dependencies", {})

# Let Unity resolve compatible versions if needed; these are reasonable baselines.
deps.setdefault("com.unity.inputsystem", "1.7.0")
deps.setdefault("com.unity.cinemachine", "2.10.2")

manifest.write_text(json.dumps(data, indent=2, sort_keys=True) + "\n", encoding="utf-8")
print(f"Updated: {manifest}")
PY "$UNITY_DIR"

# --- Apply ProjectSettings tweaks (best-effort)
EDITOR_SETTINGS="$UNITY_DIR/ProjectSettings/EditorSettings.asset"
PROJECT_SETTINGS="$UNITY_DIR/ProjectSettings/ProjectSettings.asset"

if [[ -f "$EDITOR_SETTINGS" ]]; then
  # Force Text serialization
  if grep -q "m_SerializationMode:" "$EDITOR_SETTINGS"; then
    sed -i '' 's/m_SerializationMode: .*/m_SerializationMode: 2/' "$EDITOR_SETTINGS"
  else
    printf "\nm_SerializationMode: 2\n" >> "$EDITOR_SETTINGS"
  fi

  # Visible Meta Files
  if grep -q "m_VersionControlMode:" "$EDITOR_SETTINGS"; then
    sed -i '' 's/m_VersionControlMode: .*/m_VersionControlMode: Visible Meta Files/' "$EDITOR_SETTINGS"
  else
    printf "\nm_VersionControlMode: Visible Meta Files\n" >> "$EDITOR_SETTINGS"
  fi
fi

if [[ -f "$PROJECT_SETTINGS" ]]; then
  # activeInputHandler: 0=old, 1=new, 2=both
  if grep -q "activeInputHandler:" "$PROJECT_SETTINGS"; then
    sed -i '' 's/activeInputHandler: .*/activeInputHandler: 1/' "$PROJECT_SETTINGS"
  else
    printf "\nactiveInputHandler: 1\n" >> "$PROJECT_SETTINGS"
  fi
fi

echo ""
echo "DONE (terminal-side)."
echo ""
echo "Next MANUAL steps in Unity (cannot be safely generated from shell):"
echo "  1) Create scenes: Bootstrap, Login, CharacterSelect, HavenHub"
echo "  2) In Bootstrap scene: create GameObject EA_Bootstrap + add Bootstrapper component"
echo "  3) File > Build Settings: add scenes in order 0..3"
echo "  4) Let Unity reimport packages"
