using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
namespace EmotionPopupInfoNS
{
    public class LineBG : MonoBehaviour
    {
        [SerializeField] private Sprite _angerLineBG;
        [SerializeField] private Sprite _sorrowLineBG;
        [SerializeField] private Sprite _fearLineBG;
        [SerializeField] private Sprite _joyLineBG;
        [SerializeField]private Image _myImage;
        // private void Awake()
        // {
        //     _myImage = GetComponent<Image>();
        // }
        private void ChangeLineBG(EmotionState emotionState)
        {
            switch (emotionState)
            {
                case EmotionState.Anger:
                    _myImage.sprite = _angerLineBG;
                    break;
                case EmotionState.Sorrow:
                    _myImage.sprite = _sorrowLineBG;
                    break;
                case EmotionState.Fear:
                    _myImage.sprite = _fearLineBG;
                    break;
                case EmotionState.Joy:
                    _myImage.sprite = _joyLineBG;
                    break;
                default:
                    break;
            }
        }

        public void GetEffect(EmotionState emotionState, float duration)
        {
            ChangeLineBG(emotionState);

            Sequence seq = DOTween.Sequence();

            _myImage.rectTransform.DOScaleY(0f, 0.01f);
            gameObject.SetActive(true);

            seq.Append(_myImage.rectTransform.DOScaleY(1f, duration / 3f).SetEase(Ease.OutQuad))
                .AppendInterval(duration / 3f)
                .Append(_myImage.rectTransform.DOScaleY(0f, duration / 3f).SetEase(Ease.InQuad))
                .OnComplete(() => gameObject.SetActive(false));
        }
    }

}
