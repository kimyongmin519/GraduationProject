namespace Member.PJM.Scripts.UI
{
    public interface IUIVisibilityTarget
    {
        CanvasType Type { get; }
        bool IsVisible { get; }
        void SetVisible(bool visible, bool immediate = false);
    }
}
