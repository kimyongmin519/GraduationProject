using System.Collections;
using Member.KYM.Scripts.Player;
using UnityEngine;

namespace Member.KDH._03.Scripts.NpcTalk
{
    public class TalkManager : MonoBehaviour
    {
        public static TalkManager Instance;

        public PlayerInputSO playerInput;
        public TalkUI talkUI;
        public ScreenFader fader;
        public GameObject[] hideObjects;
        
        public float blendTime = 1f;
        [Range(0f, 1f)]
        public float fadeAlpha = 0.5f;

        public static bool IsTalking { get; private set; }

        private TalkNpc _npc;
        private int _index;
        private bool _canNext;

        private void Awake()
        {
            Instance = this;
            IsTalking = false;
        }

        private void OnEnable()
        {
            playerInput.OnInteractKeyPressed += NextLine;
        }

        private void OnDisable()
        {
            playerInput.OnInteractKeyPressed -= NextLine;
        }

        public void StartTalk(TalkNpc target)
        {
            if (IsTalking)
                return;

            _npc = target;
            _index = 0;
            StartCoroutine(OpenTalk());
        }

        private IEnumerator OpenTalk()
        {
            IsTalking = true;
            playerInput.SetPlayerControl(false);
            ShowHud(false);

            _npc.talkCamera.SetActive(true);
            yield return StartCoroutine(FadeInOut());

            talkUI.Show();
            talkUI.ShowLine(_npc.talk.lines[_index]);
            _canNext = true;
        }

        private IEnumerator CloseTalk()
        {
            _canNext = false;
            talkUI.Hide();

            if (_npc != null)
                _npc.talkCamera.SetActive(false);

            yield return StartCoroutine(FadeInOut());

            ShowHud(true);
            playerInput.SetPlayerControl(true);
            IsTalking = false;
        }

        private IEnumerator FadeInOut()
        {
            yield return StartCoroutine(fader.Fade(fadeAlpha, blendTime / 2f));
            yield return StartCoroutine(fader.Fade(0f, blendTime / 2f));
        }

        private void NextLine()
        {
            if (_canNext == false)
                return;

            if (talkUI.IsTyping)
            {
                talkUI.Skip();
                return;
            }

            _index++;

            if (_npc != null && _index < _npc.talk.lines.Length)
                talkUI.ShowLine(_npc.talk.lines[_index]);
            else
                StartCoroutine(CloseTalk());
        }
        
        private void ShowHud(bool show)
        {
            for (int i = 0; i < hideObjects.Length; i++)
                hideObjects[i].SetActive(show);
        }
    }
}
