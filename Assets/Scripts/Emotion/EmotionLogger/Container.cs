using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace EmotionPopupInfoNS
{
    public class Container : MonoBehaviour
    {
        [SerializeField] private Sprite _angerContainer;
        [SerializeField] private Sprite _sorrowContainer;
        [SerializeField] private Sprite _fearContainer;
        [SerializeField] private Sprite _joyContainer;
        [SerializeField] private TextMeshProUGUI _emotionLogText;
        [SerializeField]private Image _myImage;
        // private void Awake()
        // {
        //     _myImage = GetComponent<Image>();
        // }
        private void ChangeContainer(EmotionState emotionState)
        {
            switch (emotionState)
            {
                case EmotionState.Anger:
                    _myImage.sprite = _angerContainer;
                    break;
                case EmotionState.Sorrow:
                    _myImage.sprite = _sorrowContainer;
                    break;
                case EmotionState.Fear:
                    _myImage.sprite = _fearContainer;
                    break;
                case EmotionState.Joy:
                    _myImage.sprite = _joyContainer;
                    break;
                default:
                    break;
            }
        }
        private void ChangeText(EmotionState emotionState, bool isPlayer = false)
        {
            if (isPlayer)
            {
                _emotionLogText.text = "Player's ";
            }
            else
            {
                _emotionLogText.text = "Enemy's ";
            }

            switch (emotionState)
            {
                case EmotionState.Anger:
                    _emotionLogText.text += "Anger\nAttacks!";
                    _emotionLogText.color = Color.yellow;
                    break;
                case EmotionState.Sorrow:
                    _emotionLogText.text += "Sorrow\nShares DMG!";
                    _emotionLogText.color = Color.cyan;
                    break;
                case EmotionState.Fear:
                    _emotionLogText.text += "Fear\n+Dodge rate!";
                    _emotionLogText.color = Color.white;
                    break;
                case EmotionState.Joy:
                    _emotionLogText.text += "Joy\nHeals HP!";
                    _emotionLogText.color = Color.magenta;
                    break;
                case EmotionState.Euphoria:
                    _emotionLogText.text = "Special Emotion Euphoria\nSteals HP!";
                    break;
                case EmotionState.Rage:
                    _emotionLogText.text = "Special Emotion Rage\nGamble Strike!";
                    break;
                case EmotionState.Paranoia:
                    _emotionLogText.text = "Special Emotion Paranoia\n100% Dodge!";
                    break;
                case EmotionState.Despair:
                    _emotionLogText.text = "Special Emotion Despair\n50% DMG share!";
                    break;
                default:
                    break;
            }
        }
        public void GetEffect(EmotionState emotionState, Vector2 startPos, Vector2 midPos, Vector2 endPos, float duration, bool isPlayer = false)
        {
            ChangeContainer(emotionState);
            ChangeText(emotionState, isPlayer);

            (transform as RectTransform).position = startPos;
            gameObject.SetActive(true);
            Vector2 offset = new Vector2(100f, 0);
            Sequence seq = DOTween.Sequence();
            seq.Append((transform as RectTransform).DOMove(midPos, duration * 0.15f).SetEase(Ease.OutQuad))
                .Append((transform as RectTransform).DOMove(midPos + offset, duration * 0.7f).SetEase(Ease.OutQuad))
                .Append((transform as RectTransform).DOMove(endPos, duration * 0.15f).SetEase(Ease.InQuad))
                .OnComplete(() => gameObject.SetActive(false));
        }
    }
}

