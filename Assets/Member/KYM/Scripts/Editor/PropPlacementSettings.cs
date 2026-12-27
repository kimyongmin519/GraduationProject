using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Scripts.Editor
{
    [Serializable]
    public class PropPrefabEntry
    {
        public GameObject prefab;
        public float weight = 1f;
    }

    [Serializable]
    public class PropPlacementOptions
    {
        public List<PropPrefabEntry> prefabs = new();
        public LayerMask surfaceMask = 1 << 3;
        public LayerMask obstacleMask = ~(1 << 3);
        public float brushRadius = 3f;
        public float strokeSpacing = 1f;
        public float density = .35f;
        public int count = 100;
        public float minimumGap = .25f;
        public float overlapAllowance = 1f;
        public float clustering = .2f;
        public float clusterRadius = 3f;
        public Vector2 scaleRange = new(.8f, 1.2f);
        public Vector2 yawRange = new(0f, 360f);
        public int seed = 12345;
        public float maxSlope = 35f;
        public float edgeMargin = .15f;
        public float obstacleGap = .15f;
        public float supportTolerance = .18f;
        public float surfaceOffset = .01f;
        public bool alignToSurface;
        public bool correctPivot = true;
        public bool brushSelectedOnly;
        public bool eraseMode;
        public float erasePercentage = 50f;
        public float placementPercentage = 50f;
        public int attemptMultiplier = 50;

        public void Clamp()
        {
            brushRadius = Mathf.Max(.1f, brushRadius);
            strokeSpacing = Mathf.Max(.05f, strokeSpacing);
            density = Mathf.Clamp(density, .01f, 20f);
            count = Mathf.Clamp(count, 1, 5000);
            minimumGap = Mathf.Max(0, minimumGap);
            overlapAllowance = Mathf.Clamp01(overlapAllowance);
            erasePercentage = Mathf.Clamp(erasePercentage, 0, 100);
            placementPercentage = Mathf.Clamp(placementPercentage, 0, 100);
            clusterRadius = Mathf.Max(.1f, clusterRadius);
            scaleRange.x = Mathf.Max(.01f, scaleRange.x);
            scaleRange.y = Mathf.Max(scaleRange.x, scaleRange.y);
            yawRange.y = Mathf.Max(yawRange.x, yawRange.y);
            edgeMargin = Mathf.Max(0, edgeMargin);
            obstacleGap = Mathf.Max(0, obstacleGap);
            supportTolerance = Mathf.Max(.01f, supportTolerance);
            maxSlope = Mathf.Clamp(maxSlope, 0, 85);
            attemptMultiplier = Mathf.Clamp(attemptMultiplier, 10, 200);
            foreach (var entry in prefabs) entry.weight = Mathf.Max(0, entry.weight);
        }
    }

    [FilePath("UserSettings/KymPropPainter.asset", FilePathAttribute.Location.ProjectFolder)]
    internal class PropPlacementSettings : ScriptableSingleton<PropPlacementSettings>
    {
        public PropPlacementOptions options = new();
        public string parentId;
        public void SaveToDisk() => Save(true);
    }
}
