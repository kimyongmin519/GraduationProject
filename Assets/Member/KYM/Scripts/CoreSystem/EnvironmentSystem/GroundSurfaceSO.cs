using GGMLib.ObjectPool.Runtime;
using UnityEngine;
using GGMLib.SoundSystem;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    [CreateAssetMenu(fileName = "GroundSurface", menuName = "KymSO/Maps/Ground Surface", order = 0)]
    public class GroundSurfaceSO : ScriptableObject
    {
        [field: SerializeField] public GroundSurfaceType SurfaceType { get; private set; }
        [field: SerializeField] public PoolItemSO FootstepEffect { get; private set; }
        [field: SerializeField] public SoundClipSO FootstepSound { get; private set; }
    }
}
