using LitMotion;
using Member.KDH._03.Scripts.Item;
using Member.KDH._03.Scripts.Item.DataSO;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;

namespace Member.KDH._03.Scripts.Interaction
{
    public class Chest : MonoBehaviour, IAnimatedInteractable, ISaveable
    {
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }

        public Transform lid;
        public KeyItemDataSO needKey;

        [Header("Open")]
        public float openAngle = 96f;
        public float openTime = 0.8f;
        public Ease openEase = Ease.OutBack;
        public float shakePower = 2f;
        public int shakeCount = 20;
        
        private Vector3 lidStart;
        private float lidAngle;
        private float lidShake;

        private void Awake()
        {
            lidStart = lid.localEulerAngles;
        }

        private void Start()
        {
            Refresh();
        }

        public Pose GetInteractionPose(Vector3 playerPos)
        {
            return new Pose(InteractionPoint.position, InteractionPoint.rotation);
        }

        public bool CanInteract()
        {
            return InteractionPoint != null && InteractAnimParam != null
                && !_isOpen && HasKey();
        }

        public void Interact()
        {
            if (!CanInteract())
                return;

            if (needKey != null)
                InventoryManager.Instance.RemoveItem(needKey);

            _isOpen = true;
            OpenLid();
            GetComponentInChildren<InteractTrigger>(true).gameObject.SetActive(false);
        }

        public string GetInteractText()
        {
            if (!HasKey())
                return "열쇠 필요";

            return "상자 열기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        private bool HasKey()
        {
            if (needKey == null)
                return true;

            return InventoryManager.Instance.HasItem(needKey);
        }

        private void OpenLid()
        {
            lidAngle = lidStart.x;

            LSequence.Create()
                .Insert(0f, LMotion.Create(lidAngle, openAngle, openTime)
                    .WithEase(openEase)
                    .Bind(angle => { lidAngle = angle; UpdateLid(); }))
                .Insert(0f, LMotion.Shake.Create(0f, shakePower, openTime)
                    .WithFrequency(shakeCount)
                    .WithDampingRatio(1f)
                    .Bind(shake => { lidShake = shake; UpdateLid(); }))
                .Run();
        }

        private void UpdateLid()
        {
            lid.localRotation = Quaternion.Euler(lidAngle + lidShake, lidStart.y, lidStart.z);
        }

        [field:SerializeField] public SaveIdDataSO SaveId { get; private set; }
        
        private bool _isOpen;
        public string GetSaveData()
        {
            return _isOpen.ToString();
        }

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool isOpen))
            {
                _isOpen = isOpen;
            }

            Refresh();
        }

        private void Refresh()
        {
            if (!_isOpen)
                return;

            lidAngle = openAngle;
            lidShake = 0f;
            UpdateLid();
            GetComponentInChildren<InteractTrigger>(true).gameObject.SetActive(false);
        }
    }
}
