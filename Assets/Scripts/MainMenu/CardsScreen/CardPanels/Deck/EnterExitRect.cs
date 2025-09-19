using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class EnterExitRect : MonoBehaviour
{
	[SerializeField] VoidEventChannelSO _enterActiveDeckView;
	[SerializeField] VoidEventChannelSO _exitActiveDeckView;
	[SerializeField] RectTransform _rectTransform;
	private Rect _rect;
	private Vector2 _mousePos;
	private InputSystem_Actions inputSystem;
	private InputAction _mouseInput;

	private bool _entered = false;

	void OnEnable()
	{
		_mouseInput = inputSystem.UI.Point;
		_mouseInput.Enable();
	}

	void OnDisable()
	{
		_mouseInput.Disable();
	}

	void Awake()
	{
		_rectTransform = (this.transform as RectTransform);
		inputSystem = new InputSystem_Actions();
	}
	void Start()
	{
		//Debug.Log((_rectTransform.position));
		_rect = new Rect(_rectTransform.position.x, 
					_rectTransform.position.y, 
					_rectTransform.sizeDelta.x, 
					_rectTransform.sizeDelta.y);
		//Debug.Log(_rectTransform.position);
		//Debug.Log((Vector2)_rectTransform.position + _activeDeckView.sizeDelta);

		Debug.Log(_rect);
	}

	void Update() 
	{
		_mousePos = _mouseInput.ReadValue<Vector2>();
		//Debug.Log(_mousePos);
		//
		bool mouseEnteredRectTransformThisFrame = RectTransformUtility.RectangleContainsScreenPoint(_rectTransform, _mousePos);


		if(!_entered && mouseEnteredRectTransformThisFrame)
		{
			_enterActiveDeckView.RaiseEvent();
			_entered = true;
			//Debug.Log("entered");
		}
		else if(_entered && !mouseEnteredRectTransformThisFrame)
		{
			_exitActiveDeckView.RaiseEvent();
			_entered = false;
			//Debug.Log("exited");
		}
	}

	void OnGUI()
	{
		/*EditorGUI.DrawRect(new Rect(_rectTransform.position.x, 
					_rectTransform.position.y, 
					_rectTransform.sizeDelta.x, 
					_rectTransform.sizeDelta.y), Color.green);*/
	}
}
