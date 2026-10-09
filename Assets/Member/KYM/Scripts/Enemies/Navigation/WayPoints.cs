using System;
using Reflex.Core;
using UnityEngine;

namespace Member.KYM.Scripts.Enemies.Navigation
{
    [DefaultExecutionOrder(100)]
    public class WayPoints : MonoBehaviour, IInstaller
    {
        [Header("직렬화에 아무 값을 안 넣으면 Awake에서 자식 WayPoint를 넣는다.")]
        [SerializeField] private WayPoint[] wayPoints;
        public WayPoint this[int index] => wayPoints[index];


        private void Awake()
        {
            if (wayPoints.Length == 0)
            {
                wayPoints = GetComponentsInChildren<WayPoint>();
            }
        }

        public int GetNextWayPoint(int currentIndex)
        {
            return (currentIndex + 1) % wayPoints.Length;
        }

        public int GetClosestPointIndexFromPosition(Vector3 position)
        {
            float minDistance = float.MaxValue;
            int closestIndex = -1;

            for (int i = 0; i < wayPoints.Length; i++)
            {
                Vector3 wayPointPos = wayPoints[i].Position;
                float distance = Vector3.SqrMagnitude(wayPointPos - position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestIndex = i;
                }
            }

            return closestIndex;
        }

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(this);
        }
    }
}