using System.Reflection;
using Member.KYM.Scripts.Enemies;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Member.KYM.Tests.Editor
{
    public class NavAgentRendererTests
    {
        private static Vector2 Velocity(Vector2 displacement, float deltaTime, float remaining, float stopping)
            => (Vector2)typeof(NavAgentRenderer)
                .GetMethod("CalculateVelocity", BindingFlags.Static | BindingFlags.NonPublic)
                .Invoke(null, new object[] { displacement, deltaTime, remaining, stopping });

        [Test]
        public void ZeroDeltaTimeDoesNotPoisonAnimatorSpeed()
        {
            Assert.AreEqual(Vector2.zero, Velocity(Vector2.zero, 0f, 1f, 0f));
            Assert.AreEqual(Vector2.zero, Velocity(Vector2.one, 0f, 1f, 0f));
        }

        [Test]
        public void ZeroStoppingDistanceStopsWithoutNaNAndStillMovesBeforeArrival()
        {
            Assert.AreEqual(Vector2.zero, Velocity(Vector2.one, 0.02f, 0f, 0f));
            Assert.AreEqual(new Vector2(50f, 50f), Velocity(Vector2.one, 0.02f, 1f, 0f));
        }

        [Test]
        public void InvalidOrOverflowedMotionCannotReachAnimatorSpeed()
        {
            Assert.AreEqual(Vector2.zero, Velocity(new Vector2(float.NaN, 0f), 0.02f, 1f, 0f));
            Assert.AreEqual(Vector2.zero, Velocity(new Vector2(float.MaxValue, float.MaxValue), 0.02f, 1f, 0f));
            Assert.AreEqual(Vector2.zero, Velocity(Vector2.one, float.PositiveInfinity, 1f, 0f));
        }

        [Test]
        public void NormalMotionRetainsArrivalDeceleration()
        {
            Assert.AreEqual(new Vector2(5f, 0f), Velocity(new Vector2(0.2f, 0f), 0.02f, 0.5f, 1f));
        }

        [MenuItem("Tools/KYM/Run Nav Agent Renderer Tests")]
        public static void RunBatch()
        {
            var tests = new NavAgentRendererTests();
            tests.ZeroDeltaTimeDoesNotPoisonAnimatorSpeed();
            tests.ZeroStoppingDistanceStopsWithoutNaNAndStillMovesBeforeArrival();
            tests.InvalidOrOverflowedMotionCannotReachAnimatorSpeed();
            tests.NormalMotionRetainsArrivalDeceleration();
            Debug.Log("NAV_AGENT_RENDERER_TESTS_PASSED: 4");
        }
    }
}
