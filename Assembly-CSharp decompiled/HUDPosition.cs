using System;
using System.Collections.Generic;
using UnityEngine;

public class HUDPosition : MonoBehaviour
{
	public GameObject m_lap;

	public GameObject Position;

	public GameObject LapTime;

	public GameObject m_wrongWay;

	public UILabel Coins;

	public List<GameObject> PuzzleGO = new List<GameObject>();

	protected List<string> mSpriteNames = new List<string>();

	protected UISprite mPositionSprite;

	protected UILabel mLabelLap;

	protected UILabel mLabelLapTime;

	private int m_iCurrentIndex = -1;

	private int m_currentLap = -1;

	protected List<Animation> m_cPuzzlesAnimation = new List<Animation>();

	protected List<UITexturePattern> m_cPuzzlesSprites = new List<UITexturePattern>();

	public bool StopTimer;

	public float LastLapPitchGain = 0.1f;

	protected int m_RaceTimeMs;

	private int m_iLogPuzzle;

	public bool WrongWay
	{
		get
		{
			return m_wrongWay.activeSelf;
		}
		set
		{
			m_wrongWay.SetActive(value);
		}
	}

	public bool Lap
	{
		get
		{
			return m_lap.activeSelf;
		}
		set
		{
			m_lap.SetActive(value);
		}
	}

	public int LogPuzzle => m_iLogPuzzle;

	public Driver Driver { get; set; }

	public void OnDestroy()
	{
		RewardManager instance = Singleton<RewardManager>.Instance;
		instance.OnEarnCoins = (Action<int>)Delegate.Remove(instance.OnEarnCoins, new Action<int>(EarnCoins));
		if (Object.op_Implicit((Object)(object)Driver?.Kart))
		{
			Kart kart = Driver.Kart;
			kart.OnLapEnded = (Action<int, int>)Delegate.Remove(kart.OnLapEnded, new Action<int, int>(UpdateRaceLaps));
		}
	}

	private void EarnCoins(int pTotalCoins)
	{
		Coins.text = pTotalCoins.ToString();
	}

	public void Start()
	{
		Coins.text = "0";
		RewardManager instance = Singleton<RewardManager>.Instance;
		instance.OnEarnCoins = (Action<int>)Delegate.Combine(instance.OnEarnCoins, new Action<int>(EarnCoins));
		Kart kart = Driver.Kart;
		kart.OnLapEnded = (Action<int, int>)Delegate.Combine(kart.OnLapEnded, new Action<int, int>(UpdateRaceLaps));
		if ((Object)(object)mPositionSprite == (Object)null && (Object)(object)Position != (Object)null)
		{
			mPositionSprite = Position.GetComponent<UISprite>();
		}
		if ((Object)(object)mLabelLap == (Object)null && (Object)(object)m_lap != (Object)null)
		{
			mLabelLap = m_lap.GetComponent<UILabel>();
			if (Object.op_Implicit((Object)(object)mLabelLap))
			{
				mLabelLap.text = Localization.instance.Get("HUD_INGAME_LAP") + " : " + 0 + " / " + 3;
			}
		}
		if ((Object)(object)mLabelLapTime == (Object)null && (Object)(object)LapTime != (Object)null)
		{
			mLabelLapTime = LapTime.GetComponent<UILabel>();
		}
		mSpriteNames.Clear();
		if ((Object)(object)mPositionSprite != (Object)null && (Object)(object)mPositionSprite.atlas != (Object)null)
		{
			List<UIAtlas.Sprite> spriteList = mPositionSprite.atlas.spriteList;
			int i = 0;
			for (int count = spriteList.Count; i < count; i++)
			{
				UIAtlas.Sprite sprite = spriteList[i];
				if (string.IsNullOrEmpty("GK_HUD_Place") || sprite.name.StartsWith("GK_HUD_Place"))
				{
					mSpriteNames.Add(sprite.name);
				}
			}
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			((Component)mPositionSprite).gameObject.SetActive(false);
			((Component)((Component)Coins).gameObject.transform.parent).gameObject.SetActive(false);
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TUTORIAL)
		{
			foreach (GameObject item in PuzzleGO)
			{
				item.SetActive(false);
			}
			((Component)mLabelLap).gameObject.SetActive(false);
			((Component)((Component)Coins).gameObject.transform.parent).gameObject.SetActive(false);
			((Component)mLabelLapTime).gameObject.SetActive(false);
		}
		else
		{
			((Component)mLabelLapTime).gameObject.SetActive(false);
		}
		foreach (GameObject item2 in PuzzleGO)
		{
			Animation componentInChildren = item2.GetComponentInChildren<Animation>();
			m_cPuzzlesAnimation.Add(componentInChildren);
			UITexturePattern componentInChildren2 = item2.GetComponentInChildren<UITexturePattern>();
			m_cPuzzlesSprites.Add(componentInChildren2);
			if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
			{
				item2.SetActive(false);
			}
		}
		for (int j = 0; j < 3; j++)
		{
			string piece = Singleton<GameConfigurator>.Instance.StartScene + "_" + j;
			if (Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece))
			{
				TakePuzzlePiece(j);
			}
		}
	}

	public void Update()
	{
		DisplayRaceStats(Driver.Kart.RaceStats);
	}

	public void TakePuzzlePiece(int iIndex)
	{
		if (iIndex < 0 || iIndex >= PuzzleGO.Count)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < 2; i++)
		{
			if (i != iIndex)
			{
				string piece = Singleton<GameConfigurator>.Instance.StartScene + "_" + i;
				if (!Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece))
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			foreach (Animation item in m_cPuzzlesAnimation)
			{
				item.Play("Sprite_Turn");
			}
		}
		else if ((Object)(object)m_cPuzzlesAnimation[iIndex] != (Object)null)
		{
			m_cPuzzlesAnimation[iIndex].Play("Sprite_Turn");
		}
		if ((Object)(object)m_cPuzzlesSprites[iIndex] != (Object)null)
		{
			m_cPuzzlesSprites[iIndex].ChangeTexture(1);
			if (LogManager.Instance != null)
			{
				m_iLogPuzzle++;
			}
		}
	}

	public void StopTimerAt(int raceTime)
	{
		if (!StopTimer)
		{
			m_RaceTimeMs = raceTime;
			StopTimer = true;
		}
	}

	public void DisplayRaceStats(RcVehicleRaceStats stats)
	{
		int rank = stats.GetRank();
		int currentLapTime = stats.GetCurrentLapTime();
		if (!((Component)this).gameObject.activeSelf)
		{
			return;
		}
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			if (!StopTimer)
			{
				m_RaceTimeMs = stats.GetRaceTime();
			}
			TimeSpan tS = TimeSpan.FromMilliseconds((double)m_RaceTimeMs);
			if (!StopTimer && m_currentLap > 1 && TimeSpan.FromMilliseconds((double)currentLapTime).Seconds < 3)
			{
				tS = TimeSpan.FromMilliseconds((double)stats.GetLastLapTime());
			}
			mLabelLapTime.text = tS.FormatRaceTime();
		}
		else if (m_iCurrentIndex != rank && rank >= 0 && rank < mSpriteNames.Count)
		{
			mPositionSprite.spriteName = mSpriteNames[rank];
			mPositionSprite.MakePixelPerfect();
			m_iCurrentIndex = rank;
		}
	}

	public void UpdateRaceLaps(int currentLap, int nbTotalLaps)
	{
		m_currentLap = currentLap;
		if (Object.op_Implicit((Object)(object)mLabelLap))
		{
			mLabelLap.text = Localization.instance.Get("HUD_INGAME_LAP") + " : " + m_currentLap + " / " + nbTotalLaps;
		}
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager) && m_currentLap > 1)
		{
			if (m_currentLap < nbTotalLaps)
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.NewLap);
				return;
			}
			Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.LastLap);
			AudioSource mainMusic = Singleton<GameManager>.Instance.GameMode.MainMusic;
			mainMusic.pitch += LastLapPitchGain;
		}
	}
}
