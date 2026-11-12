using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.EnvironmentSystem
{
    /// <summary>
    /// 콜라이더랑 같은 오브젝트에 붙어져있어야합니다.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class GroundSurface : MonoBehaviour
    {
        [field:SerializeField] public GroundSurfaceSO SurfaceData { get; private set; }
    }
}