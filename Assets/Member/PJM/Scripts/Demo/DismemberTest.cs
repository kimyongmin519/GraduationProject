using System.Linq;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    public class DismemberTest : MonoBehaviour
    {
        public LayerMask objectPartLayer;

        private Collider _sourceCollider;
        private Rigidbody[] _partRbs;
        private Collider[] _partCols;

        private void Awake()
        {
            _sourceCollider = GetComponent<Collider>();
            
            _partRbs = GetComponentsInChildren<Rigidbody>()
                .Where(x => x.gameObject != gameObject && ((1 << x.gameObject.layer) & objectPartLayer.value) != 0)
                .ToArray();
            
            _partCols = GetComponentsInChildren<Collider>()
                .Where(x => x.gameObject != gameObject && ((1 << x.gameObject.layer) & objectPartLayer.value) != 0)
                .ToArray();
            
            for (int i = 0; i < _partRbs.Length; ++i)
            {
                _partRbs[i].useGravity = false;
                _partCols[i].enabled = false;
            }
        }

        public void DoDismember()
        {
            Destroy(_sourceCollider);
            for (int i = 0; i < _partRbs.Length; ++i)
            {
                _partRbs[i].useGravity = true;
                _partCols[i].enabled = true;
                _partCols[i].GetComponent<ObjectPartTest>().GiveLife();
            }
        }
    }
}
