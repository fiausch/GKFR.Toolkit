using System.Collections;
using Aube;
using TMPro;
using UnityEngine;

public class MenuHDPlayerRaceHUD : AbstractMenuHD
{
	private HUDCountdownHD m_hudCountdown;

	private HUDBonusHD m_hudBonus;

	private HUDPositionHD m_hudPosition;

	private HUDLapCounterHD m_hudLapCounter;

	private HUDFadeHD m_hudFade;

	private bool m_bFinishLineCrossed;

	private HUDRadarHD m_hudRadar;

	[SerializeField]
	private PlayersNames m_playersNames;

	[SerializeField]
	private TimerDisplay m_timerDisplay;

	[SerializeField]
	private GameObject m_rootMessageInfo;

	[SerializeField]
	private TextMeshProUGUI m_messageInfoText;

	[SerializeField]
	private float m_durationNotification = 3f;

	[SerializeField]
	private HUDNapAttackFadeHD m_napAttack;

	public Driver Driver { get; set; }

	public HUDLapCounterHD HUDFinish => m_hudLapCounter;

	public HUDCountdownHD Countdown => m_hudCountdown;

	public HUDFadeHD HUDFade => m_hudFade;

	public HUDBonusHD Bonus => m_hudBonus;

	public HUDNapAttackFadeHD NapAttack => m_napAttack;

	public HUDRadarHD Radar => m_hudRadar;

	public HUDPositionHD Position => m_hudPosition;

	public bool FinishLineCrossed => m_bFinishLineCrossed;

	protected override bool RegisterNetworkEvents { get; }

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		m_hudCountdown = null;
		m_hudBonus = null;
		m_hudPosition = null;
		m_hudFade = null;
		m_hudLapCounter = null;
		m_hudRadar = null;
		m_hudCountdown = ((Component)this).GetComponentInChildren<HUDCountdownHD>();
		m_hudBonus = ((Component)this).GetComponentInChildren<HUDBonusHD>();
		m_hudPosition = ((Component)this).GetComponentInChildren<HUDPositionHD>();
		m_hudLapCounter = ((Component)this).GetComponentInChildren<HUDLapCounterHD>();
		m_hudRadar = ((Component)this).GetComponentInChildren<HUDRadarHD>();
		m_hudFade = ((Component)this).GetComponentInChildren<HUDFadeHD>();
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		HUDFinish.Enter();
		m_hudRadar.Enter();
		m_playersNames.Init(PlayerId);
		m_hudPosition.Enter();
		m_timerDisplay.StopNetworkDisplay();
		m_hudBonus.InitColor(Driver);
		if (GkNetMgr.Instance.IsConnected)
		{
			m_timerDisplay.StartNetworkDisplay();
			GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayerLeft, register: true);
		}
	}

	public override void Exit()
	{
		base.Exit();
		GkNetMgr.Instance.RegisterRoomPlayersListener(OnRoomPlayerLeft, register: false);
		m_hudRadar.Exit();
		m_hudPosition.Exit();
		m_timerDisplay.StopNetworkDisplay();
	}

	public void EnterTrackPresentation()
	{
	}

	public void OnRoomPlayerLeft(int disconnectedDriverId, bool enteredRoom)
	{
		if (enteredRoom)
		{
			Log.Error("A new player entered the room during a race. This shouldn't be possible. Ignoring.");
			return;
		}
		m_rootMessageInfo.SetActive(true);
		((TMP_Text)m_messageInfoText).text = Singleton<GameConfigurator>.Instance.PlayerDataList[disconnectedDriverId].Pseudo + " " + Localization.instance.Get("NOTIF_ONLINE_PLAYER_LEFT");
		((MonoBehaviour)this).StartCoroutine("FadeOutNotification");
	}

	private void OnDisable()
	{
		m_rootMessageInfo.SetActive(false);
	}

	public IEnumerator FadeOutNotification()
	{
		yield return (object)new WaitForSeconds(m_durationNotification);
		Animator component = m_rootMessageInfo.GetComponent<Animator>();
		component.SetTrigger("MessageInfo_out");
		yield return (object)new WaitForSeconds(((component.GetCurrentAnimatorClipInfo(0).Length != 0) ? component.GetCurrentAnimatorClipInfo(0)[0].clip.length : 1f) + 0.5f);
		m_rootMessageInfo.SetActive(false);
	}

	public void EnterFinishRace()
	{
		m_bFinishLineCrossed = true;
		m_hudPosition.EndRace();
		HideRaceHud();
		m_hudLapCounter.FillRank(Driver.Kart.RaceStats.GetRank());
		m_hudLapCounter.Show();
	}

	public void ExitFinishRace()
	{
		((Component)m_hudLapCounter).gameObject.SetActive(false);
	}

	public void StartRace()
	{
		bool flag = Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TIME_TRIAL && Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL;
		if (flag)
		{
			m_hudRadar.StartRace(Driver);
		}
		m_hudCountdown.StartRace(Driver);
		if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL)
		{
			m_hudPosition.Driver = Driver;
			m_hudPosition.StartRace();
			m_hudLapCounter.Driver = Driver;
			((Component)m_hudPosition).gameObject.SetActive(true);
			((Component)m_hudLapCounter).gameObject.SetActive(true);
		}
		((Component)m_hudBonus).gameObject.SetActive(flag);
		m_hudBonus.ResetSlots();
		((Component)m_hudRadar).gameObject.SetActive(flag);
		if (Singleton<GameConfigurator>.Instance.GameModeType != E_GameModeType.TUTORIAL)
		{
			((Component)m_hudCountdown).gameObject.SetActive(true);
		}
	}

	public void ShowEndTutorialHUD()
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL && ((TutorialGameMode)Singleton<GameManager>.Instance.GameMode).TutorialState == ETutorialState.End)
		{
			m_hudRadar.StartRace(Driver);
			((Component)m_hudRadar).gameObject.SetActive(true);
			((Component)m_hudPosition).gameObject.SetActive(true);
			((Component)m_hudLapCounter).gameObject.SetActive(true);
		}
	}

	public void EndRace()
	{
		m_hudRadar.EndRace();
		((Component)m_hudRadar).gameObject.SetActive(false);
	}

	public void ShowFailedChallenge()
	{
		((Component)m_hudPosition).gameObject.SetActive(false);
		((Component)m_hudBonus).gameObject.SetActive(false);
		((Component)m_hudRadar).gameObject.SetActive(false);
	}

	public void HideRaceHud()
	{
		((Component)m_hudRadar).gameObject.SetActive(false);
		((Component)m_hudBonus).gameObject.SetActive(false);
	}

	public void SplitscreenEndRaceTimer(float seconds)
	{
		m_timerDisplay.UpdateCustomTimer(seconds);
	}

	private void MoveToLayer(Transform root, int layer)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		((Component)root).gameObject.layer = layer;
		foreach (Transform item in root)
		{
			Transform root2 = item;
			MoveToLayer(root2, layer);
		}
	}

	private void OnDestroy()
	{
	}
}
