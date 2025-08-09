using CustomObjectPool;
using UnityEngine;

public class CombatTextManager : MonoBehaviour
{
    private ObjectPooler<CombatText> _pool;
    [SerializeField] private GameObject _combatTxtPrefab;
    [SerializeField] private int _initNum = 10;
    [SerializeField] private Vector3 _combatTextOffset = new Vector3(0, 50, 0);
    [SerializeField] private float _combatTextDuration = 3f;


    [Header("Canvas Reference")]
    [SerializeField] private Canvas _canvas;
    private RectTransform _canvasRectTransform;

    public static CombatTextManager Instance;
    private void Awake()
    {
        _pool = new ObjectPooler<CombatText>(_combatTxtPrefab, transform, _initNum);

        Instance = this;
        
        if (_canvas != null)
        {
            _canvasRectTransform = _canvas.GetComponent<RectTransform>();
        }
        else
        {

            _canvas = GetComponentInParent<Canvas>();
            if (_canvas != null)
            {
                _canvasRectTransform = _canvas.GetComponent<RectTransform>();
            }
            else
            {
                Debug.LogError("CombatTextManager không tìm thấy Canvas!", this);
            }
        }
    
        ObjectPoolManager.RegisterPool(this, _pool, isOverride: true);
    }

    private void Start()
    {
        // ObjectPoolManager.RegisterPool(this, _pool);
    }
    private void OnDestroy()
    {

        var ret = ObjectPoolManager.UnRegisterPool<CombatTextManager, CombatText>(this, _pool);
        Debug.LogWarning(ret);
    }

    public void GetCombatTextEffect(string content, Vector3 position, bool isOpposed = false, bool isCrit = false, bool isWorldPos = true)
    {
        Vector2 actualPos = position;
        if (isWorldPos)
        {
            Vector2 screenPoint = Camera.main.WorldToScreenPoint(position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvasRectTransform,
                screenPoint,
                (_canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : Camera.main,
                out Vector2 localPos);
            actualPos = localPos;
        }


        CombatText combatText = _pool.GetElem();

        // Take dam.
        if (float.TryParse(content, out var dam))
        {
            if (dam > 0)
            {
                content = "+" + content;
                combatText.SetColor(Color.green);
            }
            else if (dam < 0)
            {
                combatText.SetColor(Color.red);
            }
            else
            {
                combatText.SetColor(Color.white);
            }
            if (isCrit) content = "Crit " + content;
            if (isOpposed) content = "Counter " + content;
        }
        // Dodge.
        else
        {
            combatText.SetColor(Color.blue);
        }

        combatText.GetEffect(content, actualPos, _combatTextOffset, _combatTextDuration);
        combatText.gameObject.SetActive(true);
    }
}