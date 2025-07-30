using UnityEngine;
using DG.Tweening;

    public enum ChoicePanelState
    {
	    Neutral,
	    ChoosingCard
    }
class ChoicePanel : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private RectTransform _rect;
    private ChoicePanelState _currentState = ChoicePanelState.Neutral;
    [SerializeField] GameObject _neutralGB;
    [SerializeField] GameObject _choosingCardGB;
    private int _choosingHiddenPos = -449;
    private int _choosingShownPos = -279;
    private int _neutralShownPos = -55;
    private int _neutralHiddenPos = -213;
    void Start()
    {
	    _rect = GetComponent<RectTransform>();
	    _currentState = ChoicePanelState.Neutral;
	    Debug.Log(_currentState);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnterCardChoiceMode()
    {
		    //SetTop(_rect, 953);
		    _currentState = ChoicePanelState.ChoosingCard;
		    _neutralGB.GetComponent<RectTransform>().DOAnchorPosY(_neutralHiddenPos, .25f);
		    _neutralGB.SetActive(false);
		    _choosingCardGB.SetActive(true);
		    _choosingCardGB.GetComponent<RectTransform>().DOAnchorPosY(_choosingShownPos, .5f);
    }

    public void ExitCardChoiceMode()
    {
		    //SetTop(_rect, 865);
		    _choosingCardGB.GetComponent<RectTransform>().DOAnchorPosY(_choosingHiddenPos, .25f);
		    _currentState = ChoicePanelState.Neutral;
		    _neutralGB.SetActive(true);
		    _choosingCardGB.SetActive(false);
		    _neutralGB.GetComponent<RectTransform>().DOAnchorPosY(_neutralShownPos, .5f);
    }

    void SetLeft(RectTransform rt, float left)
    {
//        rt.offsetMin = new Vector2(left, rt.offsetMin.y);

	DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(left, rt.offsetMax.y), 0.25f);
    }

    void SetRight(RectTransform rt, float right)
    {
        //rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
	DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(-right, rt.offsetMax.y), 0.25f);
    }

    void SetTop(RectTransform rt, float top)
    {
        //rt.offsetMax = new Vector2(rt.offsetMax.x, -top);

	DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(rt.offsetMax.x, -top), 0.25f);
    }

    void SetBottom(RectTransform rt, float bottom)
    {
        //rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
	
	DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(rt.offsetMax.x, bottom), 0.25f);
    }
}
