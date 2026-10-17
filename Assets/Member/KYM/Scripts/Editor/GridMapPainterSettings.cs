using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    // 프리팹은 GUID, 씬 오브젝트는 전역 ID로 저장해 에디터 재시작 후에도 찾는다.
    [FilePath("UserSettings/KymGridMapPainter.asset", FilePathAttribute.Location.ProjectFolder)]
    internal class GridMapPainterSettings : ScriptableSingleton<GridMapPainterSettings>
    {
        public bool hasSaved;
        public string rootId;
        public string[] prefabGuids = new string[0];
        public int selectedPrefab;
        public Vector2 cellSize = Vector2.one;
        public float height;
        public int rotation;
        public bool eraseMode;

        public void SaveToDisk() => Save(true);
    }
}
