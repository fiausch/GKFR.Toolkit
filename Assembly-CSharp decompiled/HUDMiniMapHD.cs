using System;
using System.Collections.Generic;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HUDMiniMapHD : MonoBehaviour
{
	private struct VehicleData(int vehicleIndex, RcVehicleRaceStats stats, int localHumanId, bool isHuman)
	{
		public int vehicleIndex = vehicleIndex;

		public RcVehicleRaceStats stats = stats;

		public int localHumanId = localHumanId;

		public bool isHuman = isHuman;
	}

	private class PlayerRaceProgress
	{
		private float m_lastLapProgress;

		private bool m_disableStartDisplay;

		public bool StartDisplay { get; set; } = true;

		public int LapNumber { get; set; }

		public float MiniMapPos { get; set; }

		public Aube.Math.SmoothDamp SmoothDampPos { get; } = new Aube.Math.SmoothDamp(0.1f);

		public void UpdateStartDisplay(float newLapProgress)
		{
			if (m_disableStartDisplay)
			{
				return;
			}
			if (Mathf.Abs(m_lastLapProgress - newLapProgress) > 0.5f)
			{
				if (newLapProgress < m_lastLapProgress)
				{
					LapNumber++;
				}
				else
				{
					LapNumber = Mathf.Max(LapNumber - 1, 0);
				}
			}
			bool flag = newLapProgress < 0.92f && LapNumber == 0;
			m_disableStartDisplay |= flag;
			StartDisplay = LapNumber == 0 && !m_disableStartDisplay;
			m_lastLapProgress = newLapProgress;
		}
	}

	private const float MAX_PROGRESS_BACKWARD = 0.92f;

	private const int HUMAN_RENDER_PRIORITY = 20;

	private const int NET_RENDER_PRIORITY = 10;

	[Header("Mini Map objects")]
	[SerializeField]
	private GameObject m_miniMap;

	[SerializeField]
	private GameObject m_minimapPlayerContainer;

	[SerializeField]
	private GameObject m_rootSingle;

	[SerializeField]
	private GameObject m_rootSplit;

	[SerializeField]
	private RectTransform m_miniMapStart;

	[SerializeField]
	private RectTransform m_miniMapEnd;

	[SerializeField]
	private GameObject m_inputInfo;

	[Header("Players prefabs")]
	[SerializeField]
	private GameObject m_playerLeftPrefab;

	[SerializeField]
	private GameObject m_playerRightPrefab;

	[Header("Winners")]
	[SerializeField]
	private GameObject m_winnersContainer;

	[SerializeField]
	private Image[] m_winnersCharacters = new Image[3];

	[SerializeField]
	private TextMeshProUGUI[] m_winnersRankLabels = new TextMeshProUGUI[3];

	private MiniMapPlayer[] m_players = new MiniMapPlayer[8];

	private List<VehicleData> m_vehicles;

	private bool m_hasRaceStarted;

	private RcMultiPath m_idealPath;

	private float m_raceLength;

	private int m_updateRate = 1;

	private int m_update;

	private List<MiniMapPlayer> m_sortedPlayers;

	private PlayerRaceProgress[] m_playersProgress = new PlayerRaceProgress[8];

	private bool m_showNickname;

	public void RemovePlayer(Kart kart)
	{
		m_players[kart.Driver.LocalId].Hide();
	}

	public void Hide()
	{
		((Component)this).gameObject.SetActive(false);
		if (GkNetMgr.Instance.IsConnected)
		{
			GkInputModule instance = GkInputModule.Instance;
			instance.TertiaryAction = (GkInputModule.ActionEvent)Delegate.Remove(instance.TertiaryAction, new GkInputModule.ActionEvent(OnSecondaryAction));
		}
	}

	public void UpdateLocalization()
	{
		((TMP_Text)m_winnersRankLabels[0]).text = Localization.instance.Get("HUD_MINI_MAP_RANK_FIRST");
		((TMP_Text)m_winnersRankLabels[1]).text = Localization.instance.Get("HUD_MINI_MAP_RANK_SECOND");
		((TMP_Text)m_winnersRankLabels[2]).text = Localization.instance.Get("HUD_MINI_MAP_RANK_THIRD");
	}

	public void StartRace()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL;
		((Component)this).gameObject.SetActive(!flag);
		if (flag)
		{
			return;
		}
		ResetMiniMap();
		UpdateLocalization();
		m_idealPath = RcMultiPath.GetIdealPath();
		m_raceLength = m_idealPath.TotalLength;
		m_vehicles = new List<VehicleData>();
		bool flag2 = Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1;
		bool flag3 = true;
		bool flag4 = false;
		if (flag2)
		{
			flag3 = false;
			flag4 = true;
			m_miniMap.transform.SetParent(m_rootSplit.transform);
		}
		else
		{
			m_miniMap.transform.SetParent(m_rootSingle.transform);
		}
		m_miniMap.transform.localPosition = Vector3.zero;
		m_showNickname = false;
		if (GkNetMgr.Instance.IsConnected)
		{
			m_inputInfo.SetActive(true);
		}
		else
		{
			m_inputInfo.SetActive(false);
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			int localId = value.LocalId;
			kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart.OnRaceEnded, new Action<RcVehicle>(OnVehicleRaceEnded));
			ECharacter owner = ((Component)value).GetComponentInChildren<CharacterCarac>().Owner;
			m_vehicles.Add(new VehicleData(localId, value.Kart.RaceStats, value.LocalHumanId, value.IsHuman));
			bool flag5;
			if (value.IsHuman)
			{
				if (GkNetMgr.Instance.IsConnected)
				{
					flag5 = false;
				}
				else
				{
					flag5 = flag4;
					flag4 = !flag4;
				}
			}
			else
			{
				flag5 = flag3;
				flag3 = !flag3;
			}
			GameObject val = (flag5 ? m_playerLeftPrefab : m_playerRightPrefab);
			m_players[localId] = Object.Instantiate<GameObject>(val, m_minimapPlayerContainer.transform).GetComponent<MiniMapPlayer>();
			m_players[localId].CharacterFace.sprite = UISprites.CharactersFaces[(int)owner];
			InitHumanPlayerHighlight(value);
			if (kart.GetControlType() == RcVehicle.ControlType.Human)
			{
				m_players[localId].RenderPriority = 20;
			}
		}
		m_sortedPlayers = new List<MiniMapPlayer>(m_players);
		for (int i = 0; i < m_playersProgress.Length; i++)
		{
			m_playersProgress[i] = new PlayerRaceProgress();
		}
		m_hasRaceStarted = true;
	}

	private void Start()
	{
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(OnPlayerTouched));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(SpinBonusEffect.OnLaunch, new Action<Driver>(OnPlayerTouched));
		GkInputModule instance = GkInputModule.Instance;
		instance.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Combine(instance.SecondaryAction, new GkInputModule.ActionEvent(OnSecondaryAction));
	}

	private void OnDestroy()
	{
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(OnPlayerTouched));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(SpinBonusEffect.OnLaunch, new Action<Driver>(OnPlayerTouched));
		GkInputModule instance = GkInputModule.Instance;
		instance.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Remove(instance.SecondaryAction, new GkInputModule.ActionEvent(OnSecondaryAction));
	}

	private void Update()
	{
		if (!m_hasRaceStarted || ++m_update % m_updateRate != 0 || (Object)(object)m_players[0] == (Object)null || (Object)(object)m_vehicles[0].stats == (Object)null)
		{
			return;
		}
		for (int i = 0; i < m_vehicles.Count; i++)
		{
			VehicleData vehicleData = m_vehicles[i];
			MiniMapPlayer miniMapPlayer = m_players[i];
			RcVehicleRaceStats stats = vehicleData.stats;
			int num = stats.GetRank() + 1;
			if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
			{
				UpdatePlayerRankSinglePlayer(miniMapPlayer, num);
			}
			else
			{
				UpdatePlayerRankSplitScreen(miniMapPlayer, vehicleData, num);
			}
			float miniMapPosition = GetMiniMapPosition(stats, m_playersProgress[i]);
			m_players[i].ChangeMiniMapPosition(miniMapPosition);
			RcVehicle.ControlType eControlType = stats.GetVehicle().m_eControlType;
			int num2 = -num;
			switch (eControlType)
			{
			case RcVehicle.ControlType.Human:
				num2 += 20;
				break;
			case RcVehicle.ControlType.Net:
				num2 += 10;
				break;
			}
			if (Singleton<GameManager>.Instance.GameMode.Drivers[stats.GetVehicle().GetVehicleId()].IsHuman && GkNetMgr.Instance.IsConnected && m_showNickname)
			{
				AddPlayerName(miniMapPlayer, GkNetMgr.Instance.Players[stats.GetVehicle().GetVehicleId()].NickName);
			}
			else
			{
				AddPlayerName(miniMapPlayer, "");
			}
			miniMapPlayer.RenderPriority = num2;
		}
		m_sortedPlayers.Sort(ComparePlayersRenderPriority);
		for (int j = 0; j < m_sortedPlayers.Count; j++)
		{
			((Component)m_sortedPlayers[j]).transform.SetSiblingIndex(j + 1);
		}
	}

	public void OnSecondaryAction(int playerId, BaseEventData eventData)
	{
		if (GkNetMgr.Instance.IsConnected)
		{
			m_showNickname = !m_showNickname;
		}
	}

	private void InitHumanPlayerHighlight(Driver driver)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int localId = driver.LocalId;
		if (driver.Kart.GetControlType() == RcVehicle.ControlType.Human)
		{
			((Behaviour)m_players[localId].HighlightHumanPlayer).enabled = true;
			Color val = ((Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1) ? UIColors.Players[driver.LocalHumanId] : Color.black);
			val = new Color(val.r, val.g, val.b, ((Graphic)m_players[localId].HighlightHumanPlayer).color.a);
			((Graphic)m_players[localId].HighlightHumanPlayer).color = val;
		}
		else
		{
			((Behaviour)m_players[localId].HighlightHumanPlayer).enabled = false;
		}
	}

	private void UpdatePlayerRankSinglePlayer(MiniMapPlayer player, int rank)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)player.RankLabel).text = rank.ToString();
		switch (rank)
		{
		case 1:
			((Graphic)player.RankLabel).color = UIColors.Gold;
			((Graphic)player.CursorColor).color = UIColors.Gold;
			break;
		case 2:
			((Graphic)player.RankLabel).color = UIColors.Silver;
			((Graphic)player.CursorColor).color = UIColors.Silver;
			break;
		case 3:
			((Graphic)player.RankLabel).color = UIColors.Bronze;
			((Graphic)player.CursorColor).color = UIColors.Bronze;
			break;
		default:
			((Graphic)player.RankLabel).color = UIColors.OtherRankDark;
			((Graphic)player.CursorColor).color = UIColors.OtherRankLight;
			break;
		}
	}

	private void UpdatePlayerRankSplitScreen(MiniMapPlayer player, VehicleData vehicleData, int rank)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		((TMP_Text)player.RankLabel).text = rank.ToString();
		switch (rank)
		{
		case 1:
			((Graphic)player.RankLabel).color = UIColors.Gold;
			break;
		case 2:
			((Graphic)player.RankLabel).color = UIColors.Silver;
			break;
		case 3:
			((Graphic)player.RankLabel).color = UIColors.Bronze;
			break;
		default:
			((Graphic)player.RankLabel).color = UIColors.OtherRankDark;
			break;
		}
		if (vehicleData.isHuman)
		{
			((Graphic)player.CursorColor).color = UIColors.GetPlayerColor(vehicleData.localHumanId);
		}
		else
		{
			((Graphic)player.CursorColor).color = UIColors.OtherRankLight;
		}
	}

	public void AddPlayerName(MiniMapPlayer player, string playerName)
	{
		((TMP_Text)player.NameLabel).text = playerName;
	}

	private void OnVehicleRaceEnded(RcVehicle vehicle)
	{
		Kart kart = vehicle as Kart;
		if (!((Object)(object)kart == (Object)null))
		{
			int localId = kart.Driver.LocalId;
			m_players[localId].OnFinishRace();
			int rank = m_vehicles[localId].stats.GetRank();
			if (rank == 0)
			{
				m_winnersContainer.SetActive(true);
			}
			if (rank < 3)
			{
				((Component)((Component)m_winnersCharacters[rank]).transform.parent).gameObject.SetActive(true);
				m_winnersCharacters[rank].sprite = m_players[localId].CharacterFace.sprite;
			}
		}
	}

	private void ResetMiniMap()
	{
		m_winnersContainer.SetActive(false);
		for (int i = 0; i < m_winnersCharacters.Length; i++)
		{
			((Component)((Component)m_winnersCharacters[i]).transform.parent).gameObject.SetActive(false);
		}
		for (int j = 0; j < m_players.Length; j++)
		{
			if ((Object)(object)m_players[j] != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)m_players[j]).gameObject);
			}
		}
	}

	private int ComparePlayersRenderPriority(MiniMapPlayer p1, MiniMapPlayer p2)
	{
		return p1.RenderPriority.CompareTo(p2.RenderPriority);
	}

	private float GetMiniMapPosition(RcVehicleRaceStats vehicleStats, PlayerRaceProgress playerProgress)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Clamp01((m_raceLength - vehicleStats.GetDistToEndLine()) / m_raceLength);
		float num2 = Mathf.Lerp(((Transform)m_miniMapStart).position.y, ((Transform)m_miniMapEnd).position.y, num);
		playerProgress.UpdateStartDisplay(num);
		if (playerProgress.StartDisplay)
		{
			num2 -= ((Transform)m_miniMapEnd).position.y - ((Transform)m_miniMapStart).position.y;
		}
		return playerProgress.MiniMapPos = playerProgress.SmoothDampPos.Compute(playerProgress.MiniMapPos, num2, Time.deltaTime);
	}

	private void OnPlayerTouched(Driver driver)
	{
		m_players[driver.LocalId].PlayTouchedAnim();
	}
}
