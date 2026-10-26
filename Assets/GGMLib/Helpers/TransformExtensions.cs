using UnityEngine;

namespace GGMLib.Helpers
{
    public static class TransformExtensions
    {
        /// <summary>
        ///바로 자기 아래의 하위 자식만 검사하니 유의
        /// </summary>
        public static T TryGetComponentInChildren<T>(this Transform parent) where T : Component
        {
            foreach (Transform child in parent.transform)
            {
                if (child.TryGetComponent(out T component))
                {
                    return component;
                }
            }

            return null;
        }
    }
}