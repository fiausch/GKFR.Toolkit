using System.Runtime.CompilerServices;
using Aube;
using UnityEngine;

public class PlayerConfig : MonoBehaviour
{
	public BonusCustom m_oHat;

	public KartCustom m_oKartCustom;

	public bool HasEasyChampionShipStar;

	public bool HasNormalChampionShipStar;

	public bool HasHardChampionShipStar;

	public bool HasTimeTrialStar;

	public bool HasEndStar;

	public int MultiplayerRankScore;

	private PlayerHandle m_playerHandle;

	private BasePlayerHandle.PlayerId m_playerId;

	[SerializeField]
	private int m_playerIndent;

	public ECharacter Character { get; set; }

	public ECharacter Kart { get; set; }

	public Color PlayerColor
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public PlayerHandle PlayerHandle => m_playerHandle;

	public BasePlayerHandle.PlayerId PlayerId => m_playerId;

	public int NbStars
	{
		get
		{
			int num = 0;
			if (HasEasyChampionShipStar)
			{
				num++;
			}
			if (HasNormalChampionShipStar)
			{
				num++;
			}
			if (HasHardChampionShipStar)
			{
				num++;
			}
			if (HasTimeTrialStar)
			{
				num++;
			}
			if (HasEndStar)
			{
				num++;
			}
			return num;
		}
	}

	public void Init()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		m_playerId = new BasePlayerHandle.PlayerId(m_playerIndent);
		m_playerHandle = new PlayerHandle(m_playerId);
		PlayerColor = Color.yellow;
	}

	public void InitMultiplayerRankScore(int rank, bool isSuccess)
	{
		if (isSuccess)
		{
			MultiplayerRankScore = rank;
			return;
		}
		MultiplayerRankScore = 0;
		Log.Warning("Couldn't reach leaderboard during startup");
	}
}
