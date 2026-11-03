using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [FilePath("UserSettings/KymItemIconCapture.asset", FilePathAttribute.Location.ProjectFolder)]
    internal class ItemIconCaptureSettings : ScriptableSingleton<ItemIconCaptureSettings>
    {
        public string itemGuid;
        public string prefabGuid;
        public int resolution = 512;
        public Vector3 rotation = new(15f, 25f, -30f);
        public float padding = 1.12f;
        public float zoom = 1f;
        public Vector2 offset;
        public float keyLight = 1.3f;
        public float fillLight = 0.6f;
        public float ambientLight = 0.35f;
        public FilterMode filterMode = FilterMode.Point;
        public bool assignIcon = true;

        public void SaveToDisk() => Save(true);
    }
}
