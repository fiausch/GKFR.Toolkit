using UnityEngine;

public class HUDCountdownNumber : MonoBehaviour
{
	[SerializeField]
	private HUDCountdownHD m_countdownHUD;

	public void OnFinishAnimation()
	{
		m_countdownHUD.OnFinishNumberAnimation();
	}
}
