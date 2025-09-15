using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class EnterExitActiveDeckViewManager : MonoBehaviour
{
	[SerializeField] VoidEventChannelSO _enterActiveDeckView;
	[SerializeField] VoidEventChannelSO _exitActiveDeckView;
	[SerializeField] RectTransform _activeDeckView;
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
		inputSystem = new InputSystem_Actions();
	}
	void Start()
	{
		_rect = new Rect(_activeDeckView.position.x - _activeDeckView.sizeDelta.x/2, 
					_activeDeckView.position.y - _activeDeckView.sizeDelta.y/2, 
					_activeDeckView.sizeDelta.x, 
					_activeDeckView.sizeDelta.y);
	}

	void Update() 
	{
		_mousePos = _mouseInput.ReadValue<Vector2>();
		//Debug.Log(_mousePos);


		if(_entered && !_rect.Contains(_mousePos))
		{
			_exitActiveDeckView.RaiseEvent();
			_entered = false;
			Debug.Log("exited");
		}
		else if(!_entered && _rect.Contains(_mousePos))
		{
			_enterActiveDeckView.RaiseEvent();
			_entered = true;
			Debug.Log("entered");
		}
	}
}
