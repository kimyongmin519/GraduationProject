using Member.KDH._03.Scripts.Item;

namespace Member.KYM.Scripts.CombatSystem.TutorialSystem
{
    public sealed class ItemPickedObjective : TutorialObjective
    {
        private readonly ItemPickup _pickup;

        public ItemPickedObjective(ItemPickedObjectiveDataSO data, TutorialContext context) : base(data)
        {
            _pickup = context.GetPickup(data.TargetPickup);
        }

        protected override void OnBegin()
        {
            _pickup.OnItemPickedUnityEvt.AddListener(HandlePicked);
            if (_pickup.IsPicked) HandlePicked();
        }

        protected override void OnEnd() => _pickup.OnItemPickedUnityEvt.RemoveListener(HandlePicked);

        private void HandlePicked() => AddProgress(ObjectiveData.TargetCount - CurrentCount);
    }
}
