using System;
using System.IO;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CombatSystem.WeaponSystem;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    public class ItemIconCaptureWindow : EditorWindow
    {
        private const string DefaultFolder = "Assets/Member/KYM/01.Graphics/_GenerateImage/ItemIcons";
        private static readonly int[] Resolutions = { 128, 256, 512, 1024, 2048 };
        private static readonly string[] ResolutionNames = { "128 × 128", "256 × 256", "512 × 512", "1024 × 1024", "2048 × 2048" };

        private AbstractItemDataSO _item;
        private GameObject _prefab;
        private ItemIconCaptureRenderer _renderer;
        private Texture2D _image;
        private bool _rebuild = true;
        private bool _dirty = true;
        private string _error;
        private Vector2 _scroll;

        [MenuItem("Tools/KYM/아이템 아이콘 촬영기")]
        private static void Open()
        {
            ItemIconCaptureWindow window = GetWindow<ItemIconCaptureWindow>("아이콘 촬영기");
            window.minSize = new Vector2(360f, 540f);
            window.UseSelection();
        }

        private void OnEnable()
        {
            ItemIconCaptureSettings settings = ItemIconCaptureSettings.instance;
            _item = AssetDatabase.LoadAssetAtPath<AbstractItemDataSO>(AssetDatabase.GUIDToAssetPath(settings.itemGuid));
            _prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(settings.prefabGuid));
            EditorApplication.projectChanged += InvalidateSource;
            InvalidateSource();
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= InvalidateSource;
            SaveSettings();
            ReleasePreview();
        }

        private void OnGUI()
        {
            ItemIconCaptureSettings settings = ItemIconCaptureSettings.instance;
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.LabelField("촬영 대상", EditorStyles.boldLabel);
            if (GUILayout.Button("Project에서 선택한 에셋 가져오기")) UseSelection();

            EditorGUI.BeginChangeCheck();
            AbstractItemDataSO item = (AbstractItemDataSO)EditorGUILayout.ObjectField("아이템 데이터", _item, typeof(AbstractItemDataSO), false);
            if (EditorGUI.EndChangeCheck())
            {
                _item = item;
                if (_item is WeaponDataSO weapon)
                    _prefab = weapon.WeaponPrefab != null ? weapon.WeaponPrefab.gameObject : null;
                InvalidateSource();
                SaveSettings();
            }

            EditorGUI.BeginChangeCheck();
            _prefab = (GameObject)EditorGUILayout.ObjectField("촬영 프리팹 / 모델", _prefab, typeof(GameObject), false);
            if (EditorGUI.EndChangeCheck())
            {
                InvalidateSource();
                SaveSettings();
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("촬영 설정", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            settings.resolution = EditorGUILayout.IntPopup("이미지 크기", settings.resolution, ResolutionNames, Resolutions);
            settings.rotation = EditorGUILayout.Vector3Field("모델 회전", settings.rotation);
            settings.padding = EditorGUILayout.Slider("자동 맞춤 여백", settings.padding, 1f, 2f);
            settings.zoom = EditorGUILayout.Slider("확대", settings.zoom, 0.25f, 3f);
            settings.offset = EditorGUILayout.Vector2Field("화면 중심 이동", settings.offset);
            settings.keyLight = EditorGUILayout.Slider("주 조명", settings.keyLight, 0f, 4f);
            settings.fillLight = EditorGUILayout.Slider("보조 조명", settings.fillLight, 0f, 4f);
            settings.ambientLight = EditorGUILayout.Slider("환경 조명", settings.ambientLight, 0f, 1f);
            settings.filterMode = (FilterMode)EditorGUILayout.EnumPopup("Sprite 필터", settings.filterMode);
            settings.assignIcon = EditorGUILayout.Toggle("저장 후 Icon 자동 연결", settings.assignIcon);
            if (EditorGUI.EndChangeCheck())
            {
                _dirty = true;
                SaveSettings();
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("구도 초기화"))
                {
                    settings.rotation = new Vector3(15f, 25f, -30f);
                    settings.padding = 1.12f;
                    settings.zoom = 1f;
                    settings.offset = Vector2.zero;
                    _dirty = true;
                    SaveSettings();
                }
                if (GUILayout.Button("미리보기 갱신")) InvalidateSource();
            }

            float width = Mathf.Max(200f, position.width - 40f);
            Rect previewRect = GUILayoutUtility.GetRect(width, Mathf.Min(width, 540f));
            if (Event.current.type == EventType.Repaint && _dirty) RefreshPreview();
            if (_image != null) EditorGUI.DrawTextureTransparent(previewRect, _image, ScaleMode.ScaleToFit);
            else EditorGUI.DrawRect(previewRect, new Color(0.15f, 0.15f, 0.15f));
            HandlePreviewInput(previewRect);

            if (!string.IsNullOrEmpty(_error)) EditorGUILayout.HelpBox(_error, MessageType.Error);
            else EditorGUILayout.HelpBox("투명 배경 PNG로 저장합니다. 미리보기 드래그: 회전 / 휠: 확대. 무기 데이터를 선택하면 연결된 프리팹을 가져옵니다.", MessageType.Info);

            using (new EditorGUI.DisabledScope(_prefab == null || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("PNG 저장 / Icon 연결", GUILayout.Height(32f))) SaveIcon();
            }
            if (_item != null)
                EditorGUILayout.ObjectField("현재 Icon", _item.icon, typeof(Sprite), false);
            EditorGUILayout.EndScrollView();
        }

        private void HandlePreviewInput(Rect rect)
        {
            Event current = Event.current;
            if (!rect.Contains(current.mousePosition)) return;
            ItemIconCaptureSettings settings = ItemIconCaptureSettings.instance;
            if (current.type == EventType.MouseDrag && current.button == 0)
            {
                settings.rotation += new Vector3(current.delta.y, -current.delta.x, 0f) * 0.5f;
                current.Use();
            }
            else if (current.type == EventType.ScrollWheel)
            {
                settings.zoom = Mathf.Clamp(settings.zoom * Mathf.Exp(-current.delta.y * 0.05f), 0.25f, 3f);
                current.Use();
            }
            else return;
            _dirty = true;
            SaveSettings();
            Repaint();
        }

        private void UseSelection()
        {
            if (Selection.activeObject is AbstractItemDataSO item)
            {
                _item = item;
                _prefab = item is WeaponDataSO weapon && weapon.WeaponPrefab != null ? weapon.WeaponPrefab.gameObject : null;
            }
            else if (Selection.activeObject is GameObject prefab && EditorUtility.IsPersistent(prefab))
            {
                _item = null;
                _prefab = prefab;
            }
            InvalidateSource();
            SaveSettings();
        }

        private void InvalidateSource()
        {
            _rebuild = true;
            _dirty = true;
            Repaint();
        }

        private void RefreshPreview()
        {
            _dirty = false;
            _error = null;
            if (_rebuild)
            {
                ReleasePreview();
                _rebuild = false;
            }
            if (_prefab == null) return;
            try
            {
                _renderer ??= new ItemIconCaptureRenderer(_prefab);
                Texture2D image = _renderer.Capture(ItemIconCaptureSettings.instance);
                if (_image != null) DestroyImmediate(_image);
                _image = image;
            }
            catch (Exception exception)
            {
                ReleasePreview();
                _error = exception.Message;
            }
        }

        private void SaveIcon()
        {
            if (_dirty) RefreshPreview();
            if (_image == null) return;
            Directory.CreateDirectory(DefaultFolder);
            string name = _item != null ? _item.name : _prefab.name;
            foreach (char invalid in Path.GetInvalidFileNameChars()) name = name.Replace(invalid, '_');
            string suggested = AssetDatabase.GenerateUniqueAssetPath($"{DefaultFolder}/{name}_Icon.png");
            string path = EditorUtility.SaveFilePanelInProject("아이콘 PNG 저장", Path.GetFileNameWithoutExtension(suggested), "png", "아이콘을 저장할 위치를 선택해 주세요.", DefaultFolder);
            if (string.IsNullOrEmpty(path)) return;

            try
            {
                Sprite sprite = SaveSprite(_image, path, ItemIconCaptureSettings.instance.filterMode);
                if (_item != null && ItemIconCaptureSettings.instance.assignIcon)
                {
                    Undo.RecordObject(_item, "아이템 아이콘 연결");
                    _item.icon = sprite;
                    EditorUtility.SetDirty(_item);
                    AssetDatabase.SaveAssetIfDirty(_item);
                }
                EditorGUIUtility.PingObject(sprite);
                ShowNotification(new GUIContent("아이콘을 저장했습니다."));
            }
            catch (Exception exception)
            {
                _error = exception.Message;
                Debug.LogException(exception);
            }
        }

        internal static Sprite SaveSprite(Texture2D image, string path, FilterMode filterMode)
        {
            File.WriteAllBytes(path, image.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = filterMode;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = Mathf.NextPowerOfTwo(Mathf.Max(image.width, image.height));
            importer.npotScale = TextureImporterNPOTScale.None;
            var textureSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(textureSettings);
            textureSettings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(textureSettings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private void SaveSettings()
        {
            ItemIconCaptureSettings settings = ItemIconCaptureSettings.instance;
            settings.itemGuid = _item != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(_item)) : "";
            settings.prefabGuid = _prefab != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(_prefab)) : "";
            settings.SaveToDisk();
        }

        private void ReleasePreview()
        {
            _renderer?.Dispose();
            _renderer = null;
            if (_image != null) DestroyImmediate(_image);
            _image = null;
        }
    }
}
