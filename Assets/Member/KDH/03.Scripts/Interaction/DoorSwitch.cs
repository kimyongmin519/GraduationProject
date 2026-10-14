using System.Collections;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class DoorSwitch : Interactable
    {
        public Transform door;
        public float height = 3f;
        public float time = 1f;

        private bool isOpen;

        public override void Interact()
        {
            if (isOpen)
                return;

            isOpen = true;
            StartCoroutine(OpenDoor());
        }

        private IEnumerator OpenDoor()
        {
            Vector3 start = door.position;
            Vector3 end = start + Vector3.up * height;
            float t = 0f;

            while (t < time)
            {
                t += Time.deltaTime;
                door.position = Vector3.Lerp(start, end, t / time);
                yield return null;
            }
            door.position = end;
        }
    }
}
