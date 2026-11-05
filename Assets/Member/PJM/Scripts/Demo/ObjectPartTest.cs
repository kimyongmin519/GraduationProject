using System.Collections;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;

namespace Member.PJM.Scripts.Demo
{
    public class ObjectPartTest : MonoBehaviour
    {
        [SerializeField] private float lifetime = 2f;
        [SerializeField] private float fadeDuration = 1f;

        public void GiveLife()
        {
            StartCoroutine(Lifetime());
        }
        
        private IEnumerator Lifetime()
        {
            yield return new WaitForSeconds(lifetime);
            LMotion.Create(1f, 0.1f, fadeDuration)
                .WithEase(Ease.InBack)
                .WithOnComplete(() => 
                {
                    Destroy(gameObject);
                })
                .BindToLocalScaleXYZ(transform);
        }
    }
}