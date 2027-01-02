using System;
using Member.PJM.Scripts.Actor;

namespace Member.CHJ.Scripts.UI.Hud
{
    // 화면이 아는 플레이어 상태. 화면은 읽기만 한다.
    public interface IHudModel
    {
        event Action Changed;
        (float Current, float Max) Health { get; }
        (float Current, float Max) Mana { get; }
        (float Current, float Max) Stamina { get; }
        ElementDataSO Element { get; }
    }
}
