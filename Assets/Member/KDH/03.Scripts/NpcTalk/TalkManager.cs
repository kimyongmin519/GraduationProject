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

        private TalkNpc npc;
        private int index;
        private bool canNext;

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

            npc = target;
            index = 0;
            StartCoroutine(OpenTalk());
        }

        private IEnumerator OpenTalk()
        {
            IsTalking = true;
            playerInput.SetPlayerControl(false);
            ShowHud(false);

            npc.talkCamera.SetActive(true);
            yield return StartCoroutine(FadeInOut());

            talkUI.Show();
            talkUI.ShowLine(npc.talk.lines[index]);
            canNext = true;
        }

        private IEnumerator CloseTalk()
        {
            canNext = false;
            talkUI.Hide();

            if (npc != null)
                npc.talkCamera.SetActive(false);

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
            if (canNext == false)
                return;

            if (talkUI.IsTyping)
            {
                talkUI.Skip();
                return;
            }

            index++;

            if (npc != null && index < npc.talk.lines.Length)
                talkUI.ShowLine(npc.talk.lines[index]);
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
