using System.Collections.Generic;
using Member.KDH._03.Scripts.Item.DataSO;
using UnityEngine;

namespace Member.KDH._03.Scripts.Item
{
    public static class ArmorAttach
    {
        public static List<GameObject> Attach(Transform body, ArmorDataSO armor)
        {
            List<GameObject> objects = new List<GameObject>();
            if (body == null || armor == null || armor.armorPrefab == null)
                return objects;

            foreach (string boneName in armor.GetBoneNames())
            {
                Transform bone = FindBone(body, boneName);
                if (bone == null)
                    continue;

                GameObject armorObject = Object.Instantiate(armor.armorPrefab, bone);
                armorObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                objects.Add(armorObject);
            }

            return objects;
        }

        public static void Remove(List<GameObject> objects)
        {
            foreach (GameObject armorObject in objects)
            {
                if (armorObject != null)
                    Object.Destroy(armorObject);
            }

            objects.Clear();
        }

        private static Transform FindBone(Transform body, string boneName)
        {
            foreach (Transform child in body.GetComponentsInChildren<Transform>())
            {
                if (child.name == boneName)
                    return child;
            }

            return null;
        }
    }
}
