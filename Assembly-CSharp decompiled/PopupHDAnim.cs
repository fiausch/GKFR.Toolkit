using UnityEngine;

public class PopupHDAnim : MonoBehaviour
{
	[SerializeField]
	private PopupHD m_popup;

	[SerializeField]
	private Animator m_anim;

	public void PlayOutAnim()
	{
		m_anim.SetTrigger("Popup_out");
	}

	public void OnFinishInAnim()
	{
		m_popup.OnFinishInAnim();
	}

	public void OnFinishOutAnim()
	{
		m_popup.OnFinishOutAnim();
	}
}
