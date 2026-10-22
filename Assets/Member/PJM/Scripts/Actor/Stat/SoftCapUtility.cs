using System.Collections.Generic;
using UnityEngine;

namespace Member.PJM.Scripts.Actor.Stat
{
    public static class SoftCapUtility
    {
        // 각 step을 증가량 곡선의 제어점으로 사용합니다.
        public static AnimationCurve CreateRatioCurve(IReadOnlyList<SoftCap> softCaps)
        {
            var curve = new AnimationCurve();
            curve.preWrapMode = WrapMode.ClampForever;
            curve.postWrapMode = WrapMode.ClampForever;
            if (softCaps == null || softCaps.Count == 0)
                return curve;

            if (softCaps[0].step > 1)
                curve.AddKey(new Keyframe(1f, Mathf.Max(0f, softCaps[0].ratio), 0f, 0f));

            int previousStep = 0;
            foreach (SoftCap softCap in softCaps)
            {
                if (softCap.step < 1 || softCap.step <= previousStep)
                    continue;

                curve.AddKey(new Keyframe(softCap.step, Mathf.Max(0f, softCap.ratio), 0f, 0f));
                previousStep = softCap.step;
            }

            return curve;
        }

        public static float CalculateGrowth(int mainValue, AnimationCurve ratioCurve)
        {
            float total = 0f;
            // 기본 스탯 1에는 보너스가 없고, 각 도달 수치의 증가량을 누적합니다.
            for (int value = 1; value < mainValue; value++)
                total += ratioCurve.Evaluate(value + 1);

            return total;
        }
    }
}
