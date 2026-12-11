using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayersNames : MonoBehaviour
{
	private class PlayerNameItem
	{
		public int localId;

		public float distance;

		public PlayerNameItem(int localId)
		{
			this.localId = localId;
			distance = 0f;
		}
	}

	private const int CHARACTER_LIMIT = 16;

	private static readonly Vector3 KART_OFFSET = new Vector3(0f, 0.95f, 0f);

	private Driver m_localDriver;

	private RectTransform m_canvasTransform;

	private List<CanvasGroup> m_playerNamesCanvasGroups = new List<CanvasGroup>();

	private List<PlayerNameItem> m_playerNameItems = new List<PlayerNameItem>();

	private List<PlayerNameItem> m_orderedPlayerNameItems = new List<PlayerNameItem>();

	[SerializeField]
	private List<TextMeshProUGUI> m_playersName = new List<TextMeshProUGUI>();

	[SerializeField]
	private float m_maxDistanceToShowNames = 110f;

	[SerializeField]
	private float m_minDistanceToFadeNames = 55f;

	[SerializeField]
	private float m_maxFontSize = 32f;

	[SerializeField]
	private float m_minFontSize = 20f;

	public static string GetDriverNameSplitScreen(Driver driver, PlayerData data)
	{
		if (driver.LocalHumanId > 0)
		{
			return Localization.instance.Get("HUD_PLAYERSNAMES") + " " + (driver.LocalHumanId + 1);
		}
		return data.Pseudo;
	}

	public void Init(int playerId)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		m_canvasTransform = ((Component)((Component)this).GetComponentInParent<CanvasScaler>()).GetComponent<RectTransform>();
		m_localDriver = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(playerId);
		for (int i = 0; i < m_playersName.Count; i++)
		{
			((Component)m_playersName[i]).gameObject.SetActive(false);
			((TMP_Text)m_playersName[i]).text = "";
			((Graphic)m_playersName[i]).color = Color.white;
		}
		if (Singleton<GameConfigurator>.Instance.IsNetworkGame)
		{
			InitNetwork();
		}
		else if (Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1)
		{
			InitSplitScreen();
		}
	}

	private void Awake()
	{
		for (int i = 0; i < m_playersName.Count; i++)
		{
			m_playerNamesCanvasGroups.Add(((Component)m_playersName[i]).GetComponent<CanvasGroup>());
			PlayerNameItem item = new PlayerNameItem(i);
			m_playerNameItems.Add(item);
			m_orderedPlayerNameItems.Add(item);
		}
	}

	private void InitNetwork()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			PlayerData playerData = Singleton<GameConfigurator>.Instance.PlayerDataList[value.Id];
			((TMP_Text)m_playersName[value.LocalId]).text = LimitNicknameLength(playerData.Pseudo);
			((Graphic)m_playersName[value.LocalId]).color = playerData.Color;
		}
	}

	private void InitSplitScreen()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Driver localHumanDriver = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i);
			PlayerData playerData = Singleton<GameConfigurator>.Instance.PlayerDataList[localHumanDriver.Id];
			((TMP_Text)m_playersName[localHumanDriver.LocalId]).text = LimitNicknameLength(GetDriverNameSplitScreen(localHumanDriver, playerData));
			((Graphic)m_playersName[localHumanDriver.Id]).color = playerData.Color;
		}
	}

	private void LateUpdate()
	{
		if (Singleton<GameConfigurator>.Instance.IsNetworkGame)
		{
			UpdateNamesConnected();
		}
		else
		{
			UpdateNamesDisconnected();
		}
		m_orderedPlayerNameItems.Sort(ComparePlayerDistances);
		for (int i = 0; i < m_orderedPlayerNameItems.Count; i++)
		{
			((TMP_Text)m_playersName[m_orderedPlayerNameItems[i].localId]).transform.SetSiblingIndex(i);
		}
	}

	private void UpdateNamesConnected()
	{
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			if (value.IsHuman && value.IsRemote)
			{
				UpdateDriverNameDisplay(value);
			}
			else
			{
				Hide(((Component)m_playersName[value.LocalId]).gameObject);
			}
		}
	}

	private void UpdateNamesDisconnected()
	{
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1 || (Object)(object)Singleton<GameManager>.Instance.GameMode == (Object)null)
		{
			return;
		}
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Driver localHumanDriver = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(i);
			if (localHumanDriver.Id != m_localDriver.Id)
			{
				UpdateDriverNameDisplay(localHumanDriver);
			}
		}
	}

	private void UpdateDriverNameDisplay(Driver driverToDisplay)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldNameBeDisplayed(driverToDisplay, out var namePosition, out var distance))
		{
			Show(((Component)m_playersName[driverToDisplay.LocalId]).gameObject);
			ApplyDistanceScaling(distance, driverToDisplay.LocalId);
			((Component)m_playersName[driverToDisplay.LocalId]).GetComponent<RectTransform>().anchoredPosition = new Vector2(namePosition.x * m_canvasTransform.sizeDelta.x, namePosition.y * m_canvasTransform.sizeDelta.y);
		}
		else
		{
			Hide(((Component)m_playersName[driverToDisplay.LocalId]).gameObject);
		}
	}

	private bool ShouldNameBeDisplayed(Driver driverToDisplay, out Vector3 namePosition, out float distance)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		distance = Vector3.Distance(((Component)m_localDriver.Kart.AttachedCamera).transform.position, ((Component)driverToDisplay).transform.position);
		if (distance < m_maxDistanceToShowNames)
		{
			namePosition = m_localDriver.Kart.AttachedCamera.WorldToViewportPoint(((Component)driverToDisplay).transform.position + KART_OFFSET);
			return namePosition.z > 0f;
		}
		namePosition = Vector3.zero;
		return false;
	}

	private void ApplyDistanceScaling(float dist, int localHumanid)
	{
		float num = Mathf.Clamp01(dist / m_maxDistanceToShowNames);
		((TMP_Text)m_playersName[localHumanid]).fontSize = Mathf.Lerp(m_minFontSize, m_maxFontSize, 1f - num);
		num = Mathf.Clamp01((dist - m_minDistanceToFadeNames) / (m_maxDistanceToShowNames - m_minDistanceToFadeNames));
		m_playerNamesCanvasGroups[localHumanid].alpha = 1f - num;
		m_playerNameItems[localHumanid].distance = dist;
	}

	private int ComparePlayerDistances(PlayerNameItem p1, PlayerNameItem p2)
	{
		return p2.distance.CompareTo(p1.distance);
	}

	private string LimitNicknameLength(string nickname)
	{
		if (nickname.Length <= 16)
		{
			return nickname;
		}
		return nickname.Substring(0, 16);
	}

	private void Show(GameObject obj)
	{
		if (!obj.activeSelf)
		{
			obj.SetActive(true);
		}
	}

	private void Hide(GameObject obj)
	{
		if (obj.activeSelf)
		{
			obj.SetActive(false);
		}
	}

	static PlayersNames()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	}
}
