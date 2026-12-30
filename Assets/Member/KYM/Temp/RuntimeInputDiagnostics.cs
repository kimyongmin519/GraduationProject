using System.Collections;
using System.Reflection;
using Member.KYM.Scripts.Agents.FSM;
using Member.KYM.Scripts.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace Member.KYM.Temp
{
    public class RuntimeInputDiagnostics : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (Application.isEditor) return;
            var runner = new GameObject("임시 입력 진단").AddComponent<RuntimeInputDiagnostics>();
            DontDestroyOnLoad(runner.gameObject);
            runner.StartCoroutine(runner.Record());
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            InputSystem.onActionChange += HandleActionChange;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            InputSystem.onActionChange -= HandleActionChange;
        }

        private static void HandleActionChange(object source, InputActionChange change)
        {
            if (change != InputActionChange.ActionMapDisabled) return;
            if (source is InputActionMap map && map.name == "Player")
                Debug.Log($"[입력 비활성화 경로] {System.Environment.StackTrace}");
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StopAllCoroutines();
            StartCoroutine(Record());
        }

        private IEnumerator Record()
        {
            for (int i = 0; i < 3; i++)
            {
                yield return new WaitForSecondsRealtime(3f);
                PlayerController player = FindAnyObjectByType<PlayerController>();
                if (player == null) continue;

                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                var machine = (StateMachine)typeof(PlayerController).GetField("_stateMachine", flags).GetValue(player);
                var controls = (Controls)typeof(PlayerInputSO).GetField("_controls", flags).GetValue(player.PlayerInput);
                var restrictions = (IDictionary)typeof(PlayerInputSO).GetField("_inputRestrictions", flags).GetValue(player.PlayerInput);
                string sources = string.Empty;
                foreach (DictionaryEntry entry in restrictions)
                    sources += $"{entry.Key.GetType().Name}:{entry.Value}; ";

                PlayerMover mover = player.GetModule<PlayerMover>();
                PlayerRenderer renderer = player.GetModule<PlayerRenderer>();
                Debug.Log($"[입력 진단] 씬={player.gameObject.scene.name}, 상태={machine?.CurrentState?.GetType().Name}, " +
                    $"잠금={player.GetModule<PlayerControlModule>().IsLocked}, 입력활성={controls?.Player.enabled}, " +
                    $"입력에셋존재={controls != null && controls.asset != null}, " +
                    $"허용={player.PlayerInput.AllowedInputs}, 이동입력={player.PlayerInput.Movement}, " +
                    $"수동이동={mover.CanManualMove}, 무버={mover.enabled}, 렌더러={renderer.enabled}, " +
                    $"애니메이터={renderer.Animator.enabled}, 시간배율={Time.timeScale}, 포커스={Application.isFocused}, " +
                    $"제한주체=[{sources}]");
            }
        }
    }
}
