using UnityEngine;
using UnityEngine.UI;

public class MasterDisplay : MonoBehaviour
{
	private GameObject m_textGameObject;

	private void Start()
	{
		Object.DontDestroyOnLoad((Object)(object)this);
		Text componentInChildren = ((Component)this).GetComponentInChildren<Text>();
		m_textGameObject = ((Component)componentInChildren).gameObject;
		componentInChildren.text = "MASTER";
		((Component)this).gameObject.SetActive(false);
	}

	private void UpdateText()
	{
		if ((Object)(object)m_textGameObject != (Object)null)
		{
			m_textGameObject.SetActive((Object)(object)GkNetMgr.Instance != (Object)null && GkNetMgr.Instance.IsMasterClient);
		}
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		UpdateText();
	}

	private void OnNetworkStateChange(GkNetMgr.ConnectionState state)
	{
		UpdateText();
	}
}
