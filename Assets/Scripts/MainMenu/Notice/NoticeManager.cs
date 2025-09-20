using System.Collections.Generic;
using UnityEngine;

public class NoticeManager : MonoBehaviour
{
	[SerializeField] StringEventChannelSO _noticeChannel;
	[SerializeField] NoticePanel noticePanelPrefab;
	private List<NoticePanel> _noticeList = new List<NoticePanel>();

	void OnEnable()
	{
		_noticeChannel.EventChannel += raiseNotice;
	}

	void OnDisable()
	{
		_noticeChannel.EventChannel -= raiseNotice;
	}
	void Start()
	{
		for(int i = 0; i < 10; ++i)
		{
			_noticeList.Add(Instantiate(noticePanelPrefab, transform));
			_noticeList[i].gameObject.SetActive(false);
		}
	}

	// Update is called once per frame
	void Update()
	{

	}

	void raiseNotice(string input)
	{

		transform.SetAsLastSibling();
		getNotice().RaiseNotice(input);
	}

	NoticePanel getNotice()
	{
		NoticePanel retval = null;
		for(int i = 0; i < 10; ++i)
		{
			if(!_noticeList[i].gameObject.activeInHierarchy)
			{
				retval = _noticeList[i];
			}
		}

		if(retval)
		{
			return retval;
		}
		else
		{
			_noticeList.Add(Instantiate(noticePanelPrefab, transform));
			_noticeList[_noticeList.Count-1].gameObject.SetActive(false);
			return _noticeList[_noticeList.Count-1];
		}
	}
}
