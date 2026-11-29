namespace Member.PJM.Scripts.UI
{
    public interface IUIWindow
    {
        CanvasType Type { get; }
        bool IsOpen { get; }
        void CloseWindow();
    }
}
