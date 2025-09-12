using System.Collections.Generic;
using UnityEngine;

public class PassiveListUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Dictionary<string, PassiveUI> _passives = new Dictionary<string, PassiveUI>();
    [SerializeField] PassiveEventChannelSO _passiveEventChannel;

    [SerializeField] List<PassiveUI> list;

    void Start()
    {
	Transform[] biglist = GetComponentsInChildren<Transform>(true);

	foreach(Transform child in biglist)
	{
		if(child.parent == this.transform)
		{
			list.Add(child.gameObject.GetComponent<PassiveUI>());
		}
	}

	foreach(var child in list)
	{
		_passives[child.PassiveName] = child;
	}
    }

    void OnEnable()
    {
	    _passiveEventChannel.EventChannel += SetPassive;
    }
    void OnDisable()
    {
	    _passiveEventChannel.EventChannel -= SetPassive;
    }

    public void SetPassive(string name, bool val, int counter = 0)
    {
	    if(name == "all")
	    {
		foreach(var child in list)
		{
			child.SetActive(val, counter);
		}
		return;
	    }
	    else if(_passives.TryGetValue(name, out PassiveUI value))
	    {
		value.SetActive(val, counter);
		return;
	    }
	    Debug.Log("no such passive");
    }
}
