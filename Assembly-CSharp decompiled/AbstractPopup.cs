using UnityEngine;

public class AbstractPopup : MonoBehaviour
{
	protected MenuEntryPoint m_pMenuEntryPoint;

	public UILocalize Text;

	public virtual void Awake()
	{
		m_pMenuEntryPoint = GameObject.Find("MenuEntryPoint").GetComponent<MenuEntryPoint>();
		((Component)((Component)this).transform).gameObject.SetActive(false);
	}

	public virtual void Show(string _TextId)
	{
		if ((Object)(object)Text != (Object)null && _TextId != null)
		{
			Text.key = _TextId;
		}
		if ((Object)(object)((Component)this).gameObject != (Object)null)
		{
			((Component)this).gameObject.SetActive(true);
		}
	}

	public void Hide()
	{
		((Component)this).gameObject.SetActive(false);
	}

	public virtual void OnQuit()
	{
		m_pMenuEntryPoint.QuitPopup();
	}
}
