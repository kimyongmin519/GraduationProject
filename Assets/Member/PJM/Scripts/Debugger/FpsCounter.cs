using System.Collections;
using EasyTextEffects;
using Member.PJM.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Member.PJM.Scripts.Debugger
{
    public class FpsCounter : AbstractUI
    {
        public int size = 25;
        public Color color = Color.red;
        [Range(0, 10f)] public float delay = 1f;
        public bool useTextEffects;
        [Range(10, 60)] public int frameDropWarningZone;
        public bool useBackground;

        private float _deltaTime;
        private float _fps;
        private float _ms;
        private Color _baseColor;
        private bool _warn;
        
        private TMP_Text _textCompo;   
        private TextEffect _textEffect;
        private Image _background;

        private void Awake()
        {
            _textCompo = GetComponentInChildren<TMP_Text>();
            _textEffect = GetComponentInChildren<TextEffect>();
            _background = GetComponent<Image>();
            _baseColor = _textCompo.color;
            
            StartCoroutine(nameof(UpdateUI));
        }
        
        private void OnValidate()
        {
            Initialize();
        }

        private void Update()
        {
            _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        }

        private void Initialize()
        {
            if (_textCompo == null) return;
            
            _textCompo.color = color;
            _textCompo.fontSize = size;

            if (_background == null) return;

            _background.enabled = useBackground;
        }

        private IEnumerator UpdateUI()
        {
            yield return null;
            
            while (true)
            {
                Calculate();
                Draw();
                yield return new WaitForSeconds(delay);
            }
        }

        private void Calculate()
        {
            if (_deltaTime <= 0) return;
            
            _ms = _deltaTime * 1000f;
            _fps = 1.0f / _deltaTime;
            
            if(!useTextEffects) return; 
            
            ChangeState(_fps <= frameDropWarningZone);
        }

        private void ChangeState(bool warn)
        {
            if (_warn == warn) return;

            _warn = warn;
            _textCompo.color = _warn ? Color.red : _baseColor;
            if (_warn)
                _textEffect.StartManualEffects();
            else
                _textEffect.StopAllEffects();
        }

        private void Draw()
        {
            string text = string.Format("{0:0.} FPS ({1:0.0} ms)", _fps, _ms);
            _textCompo.text = text;
        }
    }
}
