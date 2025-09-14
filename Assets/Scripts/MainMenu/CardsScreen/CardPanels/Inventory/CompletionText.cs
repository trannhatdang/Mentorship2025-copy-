using UnityEngine;
using TMPro;
public class CompletionText : MonoBehaviour
{
	[SerializeField] InventoryView _inventory;
	private TMP_Text _completionText;

	void Start()
	{
		_completionText = GetComponent<TMP_Text>();
		_completionText.text = "Completion: " + _inventory.GetCompletion() + "%";

	}
}
