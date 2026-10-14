using System;
using UnityEngine;

namespace Script.NpcTalk
{
    [Serializable]
    public class TalkLine
    {
        public string speaker;
        [TextArea(2, 4)] public string text;
    }

    [CreateAssetMenu(fileName = "Talk", menuName = "KDH/Talk")]
    public class TalkSO : ScriptableObject
    {
        public TalkLine[] lines;
    }
}
