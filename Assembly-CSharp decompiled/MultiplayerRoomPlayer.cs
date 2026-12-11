using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MultiplayerRoomPlayer : MonoBehaviour
{
	public string PlayerUniqueId = "";

	[SerializeField]
	private Image m_backgroundImage;

	[SerializeField]
	[FormerlySerializedAs("m_pseudoLabel")]
	private TextMeshProUGUI m_nicknameLabel;

	[SerializeField]
	private Image m_readyImage;

	[SerializeField]
	private Animator m_anim;

	[SerializeField]
	private Image m_playerRankIcon;

	private bool m_ready;

	private bool m_isTrackPresentation;

	private GkNetMgr.Player m_player;

	public GkNetMgr.Player Player
	{
		get
		{
			return m_player;
		}
		set
		{
			m_player = value;
			UpdateReady();
		}
	}

	public int Index { get; set; } = -1;

	public int RoomUserId { get; set; } = -1;

	public bool Ready
	{
		get
		{
			return m_ready;
		}
		set
		{
			m_ready = value;
			((Component)m_readyImage).gameObject.SetActive(m_ready);
		}
	}

	public void SetBackgroundColor(Color color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)m_backgroundImage).color = color;
	}

	public void SetNickname(string pseudo)
	{
		((TMP_Text)m_nicknameLabel).text = pseudo;
	}

	public void SetMultiplayerRankIconEnable(bool enable)
	{
		if (!enable)
		{
			((Component)m_playerRankIcon).gameObject.SetActive(false);
		}
		else if (GkLeaderboardManager.MultiplayerRankScore.GetRacesFinished(m_player.MultiplayerRankScore) >= 10)
		{
			((Component)m_playerRankIcon).gameObject.SetActive(true);
			m_playerRankIcon.sprite = UISprites.MultiplayerRank[GkLeaderboardManager.MultiplayerRankScore.GetAssociatedIconIndex(m_player.MultiplayerRankScore)];
		}
		else
		{
			((Component)m_playerRankIcon).gameObject.SetActive(false);
		}
	}

	public void ShowSelected(bool value)
	{
		m_anim.SetBool("Selected", value);
	}

	private void Start()
	{
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
	}

	private void OnDestroy()
	{
		GkNetMgr.Instance?.RegisterEventListener(OnNetworkEvent, register: false);
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		if (evt == GkNetMgr.Event.SYNCHRO_POINT_UPDATED)
		{
			UpdateReady();
		}
	}

	private void UpdateReady()
	{
		if (m_player == null)
		{
			Ready = false;
		}
		else if (!m_isTrackPresentation || m_player.SynchroPoint != GkNetMgr.SynchroPoint.NONE)
		{
			m_isTrackPresentation = false;
			if (m_player.SynchroPoint == GkNetMgr.SynchroPoint.REACHED_TRACK_PRESENTATION || m_player.SynchroPoint == GkNetMgr.SynchroPoint.READY_TO_INSTANTIATE_DRIVERS || m_player.SynchroPoint == GkNetMgr.SynchroPoint.BONUS_EFFECTS_LOADED)
			{
				Ready = true;
				m_isTrackPresentation = true;
			}
			else
			{
				Ready = m_player.SynchroPoint == GkNetMgr.SynchroPoint.READY_TO_GO;
			}
		}
	}
}
