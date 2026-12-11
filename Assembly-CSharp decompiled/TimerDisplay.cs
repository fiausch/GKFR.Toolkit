using System.Collections;
using UnityEngine;

public class TimerDisplay : MonoBehaviour
{
	private const float START_DISPLAY_TIMER = 15f;

	private const float MONOSPACE_SIZE = 0.55f;

	[SerializeField]
	private InfoBox m_infoBox;

	private Coroutine m_networkTimerCo;

	public void StartNetworkDisplay()
	{
		if (m_networkTimerCo != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_networkTimerCo);
		}
		m_networkTimerCo = ((MonoBehaviour)this).StartCoroutine(NetworkTimer());
	}

	public void StopNetworkDisplay()
	{
		if (m_networkTimerCo != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_networkTimerCo);
			m_networkTimerCo = null;
		}
		m_infoBox.SetText("");
	}

	public void UpdateCustomTimer(float seconds)
	{
		string text = seconds.ToString("0");
		if (text != "0")
		{
			m_infoBox.SetMonospaceText(text, 0.55f);
		}
		else
		{
			m_infoBox.SetText("");
		}
	}

	private IEnumerator NetworkTimer()
	{
		m_infoBox.SetText("");
		while (true)
		{
			yield return null;
			if (GkNetMgr.Instance.Timer <= 15f)
			{
				UpdateCustomTimer(GkNetMgr.Instance.Timer);
			}
		}
	}
}
