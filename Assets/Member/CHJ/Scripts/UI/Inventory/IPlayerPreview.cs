using Member.KYM.Scripts.CombatSystem.ItemSystem;

namespace Member.CHJ.Scripts.UI.Inventory
{
    // 화면이 아는 플레이어 모습. 보여주는 동안에만 찍는다.
    public interface IPlayerPreview
    {
        void Show();
        void Hide();

        // 장착하지 않고 입은 모습만 따로 찍는다.
        void TryOn(AbstractItemDataSO item);
        void StopTryOn();
    }
}
