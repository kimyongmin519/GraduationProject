using System;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem.MapSystem.InteractObjs
{
    public class Ladder : MonoBehaviour
    {
        [field:Header("지점들")]
        [field:SerializeField] public Transform TopPoint { get; private set; }
        [field:SerializeField] public Transform BottomPoint { get; private set; }
        
        [field:Header("일반 조작 지점")]
        [field:Tooltip("사다리를 타거나 빠져나올 때 다시 기본 조작으로 돌아오는 위치점.")]
        [field:SerializeField] public Transform TopExitPoint { get; private set; }
        [field:SerializeField] public Transform BottomExitPoint { get; private set; }
        
        [SerializeField] private bool drawGizmos = true;

        public Vector3 ClimbDirection
            => (TopPoint.position - BottomPoint.position).normalized;

        public float ClimbLength
            => Vector3.Distance(BottomPoint.position, TopPoint.position); //기즈모 디버그 용

        private void OnDrawGizmos()
        {
            if (BottomPoint == null || TopPoint == null || !drawGizmos) return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(BottomPoint.position, TopPoint.position);
            Gizmos.DrawWireSphere(BottomPoint.position, 0.1f);
            Gizmos.DrawWireSphere(TopPoint.position, 0.1f);
        }
    }
}