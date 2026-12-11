using UnityEngine;

public class TrackModeButton : MonoBehaviour
{
	public GameObject PanelToHide;

	public GameObject PanelToShow;

	private void OnClick()
	{
		if ((Object)(object)PanelToHide != (Object)null)
		{
			PanelToHide.SetActive(false);
		}
		if ((Object)(object)PanelToShow != (Object)null)
		{
			PanelToShow.SetActive(true);
		}
	}
}
