using Member.PJM.Scripts.Actor;

namespace Member.CHJ.Scripts.UI.ElementSwapper
{
    public interface IElementModel
    {
        ElementDataSO Current { get; }
        void Select(ElementDataSO element);
    }
}
