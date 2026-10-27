using System;
using UnityEngine;

namespace Member.KYM.Scripts.CoreSystem
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] private Vector3 rotate;

        private void Update()
        {
            transform.Rotate(rotate * Time.deltaTime);
        }
    }
}