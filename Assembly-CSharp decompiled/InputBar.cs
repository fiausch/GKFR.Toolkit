using UnityEngine;

public class InputBar : MonoBehaviour
{
	[SerializeField]
	private GameObject[] m_hideWhenOfflineOrInGame;

	public void SetOfflineElemenentsState(bool value)
	{
		GameObject[] hideWhenOfflineOrInGame = m_hideWhenOfflineOrInGame;
		for (int i = 0; i < hideWhenOfflineOrInGame.Length; i++)
		{
			hideWhenOfflineOrInGame[i].SetActive(value);
		}
	}

	private void OnEnable()
	{
		GameObject[] hideWhenOfflineOrInGame = m_hideWhenOfflineOrInGame;
		for (int i = 0; i < hideWhenOfflineOrInGame.Length; i++)
		{
			hideWhenOfflineOrInGame[i].SetActive(GkNetMgr.Instance.IsConnected && !(Singleton<GameManager>.Instance.GameMode is InGameGameMode));
		}
	}
}
