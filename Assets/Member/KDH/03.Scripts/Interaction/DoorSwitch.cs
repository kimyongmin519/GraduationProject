using LitMotion;
using Member.KYM.Scripts.CoreSystem.AnimationSystem;
using Member.KYM.Scripts.CoreSystem.DataSystem.SaveSystem;
using Member.KYM.Scripts.Player.Interaction;
using UnityEngine;
using UnityEngine.Events;

namespace Member.KDH._03.Scripts.Interaction
{
    public class DoorSwitch : MonoBehaviour, IAnimatedInteractable, ISaveable
    {
        [field: SerializeField] public Transform InteractionPoint { get; private set; }
        [field: SerializeField] public AnimParamSO InteractAnimParam { get; private set; }
        
        public UnityEvent OnSwitchOn;

        public Door door;
        public float doorDelay = 0.3f;

        [Header("Switch")]
        public Transform lever;
        public float pullAmount = -60f;
        public float pullTime = 1.2f;
        public Ease pullEase = Ease.InOutSine;
        public float switchShakePower = 3f;
        public int switchShakeCount = 30;

        private bool isPulled;
        private Quaternion switchStart;
        private float switchAngle;
        private float switchShake;
        private SphereCollider _interactionCollider;
        private InteractTrigger _interactTrigger;
        private bool _colliderWasEnabled;
        private bool _triggerWasEnabled;
        private MotionHandle _pullMotion;

        private void Awake()
        {
            switchStart = lever.localRotation;
            _interactionCollider = GetComponent<SphereCollider>();
            _interactTrigger = GetComponent<InteractTrigger>();
            _colliderWasEnabled = _interactionCollider.enabled;
            _triggerWasEnabled = _interactTrigger.enabled;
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
            return InteractionPoint != null && InteractAnimParam != null && !isPulled;
        }

        public void Interact()
        {
            if (!CanInteract())
                return;

            isPulled = true;
            PullLever();
            if (door != null) door.Open(doorDelay);
            Refresh();
        }

        public string GetInteractText()
        {
            return "레버 당기기";
        }

        public Transform GetTransform()
        {
            return transform;
        }

        private void PullLever()
        {
            _pullMotion = LSequence.Create()
                .Insert(0f, LMotion.Create(0f, pullAmount, pullTime)
                    .WithEase(pullEase)
                    .Bind(angle => { switchAngle = angle; UpdateSwitch(); }))
                .Insert(0f, LMotion.Shake.Create(0f, switchShakePower, pullTime)
                    .WithFrequency(switchShakeCount)
                    .WithDampingRatio(1f)
                    .Bind(shake => { switchShake = shake; UpdateSwitch(); }))
                .Run(builder => builder.WithOnComplete(() => OnSwitchOn?.Invoke()));
        }

        private void UpdateSwitch()
        {
            lever.localRotation = switchStart * Quaternion.AngleAxis(switchAngle + switchShake, Vector3.right);
        }

        [field: SerializeField] public SaveIdDataSO SaveId { get; private set; }
        public string GetSaveData() => isPulled.ToString();

        public void RestoreData(string data)
        {
            if (bool.TryParse(data, out bool pulled))
                isPulled = pulled;
            _pullMotion.TryCancel();
            Refresh();
        }

        private void Refresh()
        {
            if (!_pullMotion.IsActive())
            {
                switchAngle = isPulled ? pullAmount : 0f;
                switchShake = 0f;
                UpdateSwitch();
                if (door != null) door.RestoreOpenState(isPulled);
            }

            _interactionCollider.enabled = !isPulled && _colliderWasEnabled;
            _interactTrigger.enabled = !isPulled && _triggerWasEnabled;
        }

        private void OnDestroy() => _pullMotion.TryCancel();
    }
}
