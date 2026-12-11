using System;
using System.Collections;
using AssetBundles;
using UnityEngine;

public class TimeTrialGameMode : InGameGameMode
{
	private GameObject UFO;

	private const string UFO_SETTINGS_BUNDLE_NAME = "settings";

	private const string TIMETRIAL_UFO_PREFAB_NAME = "TimeTrial_Ufo";

	public override void Dispose()
	{
		base.Dispose();
		ChanceDispatcher chanceDispatcher = _chanceDispatcher;
		chanceDispatcher.OnCreatePlayer = (Action<PlayerData>)Delegate.Remove(chanceDispatcher.OnCreatePlayer, new Action<PlayerData>(AddPlayerData));
	}

	public override void Awake()
	{
		base.Awake();
		ChanceDispatcher chanceDispatcher = _chanceDispatcher;
		chanceDispatcher.OnCreatePlayer = (Action<PlayerData>)Delegate.Combine(chanceDispatcher.OnCreatePlayer, new Action<PlayerData>(AddPlayerData));
	}

	public override void Start()
	{
		base.Start();
		Singleton<BonusMgr>.Instance.Reset();
	}

	public override void CreatePlayers()
	{
		if (DebugMgr.Instance != null && !DebugMgr.Instance.dbgData.RandomPlayer)
		{
			DebugMgr.Instance.LoadDefaultPlayer(0, this);
		}
		else
		{
			PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
			ECharacter character = playerConfig.Character;
			ECharacter kart = playerConfig.Kart;
			GameObject hatObject = PlayerGameEntities.GetHatObject(((Object)playerConfig.m_oHat).name);
			GameObject kartCustomObject = PlayerGameEntities.GetKartCustomObject(((Object)playerConfig.m_oKartCustom).name);
			int nbStars = playerConfig.NbStars;
			CreatePlayer(character, kart, ((Object)kartCustomObject).name, ((Object)hatObject).name, nbStars, 0, 0, lockk: true, isAI: false, E_AILevel.AVERAGE);
			_chanceDispatcher.AddPlayerData(character, kart, kartCustomObject, hatObject, nbStars, 0, playerConfig);
		}
		((MonoBehaviour)this).StartCoroutine(CreateUFO());
	}

	public static bool GetMedalBeaten(ref E_TimeTrialMedal _FromMedal, int record, out float _DiffTime)
	{
		_DiffTime = -1f;
		RcVehicleRaceStats raceStats = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart.RaceStats;
		TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(LoadingManager.LevelToLoad);
		int[] array = new int[5] { 0, timeToBeatFromTrack.Bronze, timeToBeatFromTrack.Silver, timeToBeatFromTrack.Gold, timeToBeatFromTrack.Platinium };
		E_TimeTrialMedal e_TimeTrialMedal = E_TimeTrialMedal.None;
		if (raceStats.GetRaceTime() < array[4])
		{
			e_TimeTrialMedal = E_TimeTrialMedal.Platinium;
		}
		else
		{
			for (int num = 4; num > (int)_FromMedal; num--)
			{
				if (raceStats.GetRaceTime() <= array[num])
				{
					e_TimeTrialMedal = (E_TimeTrialMedal)num;
					break;
				}
			}
		}
		if (e_TimeTrialMedal > _FromMedal)
		{
			_FromMedal = e_TimeTrialMedal;
			return true;
		}
		if (_FromMedal != E_TimeTrialMedal.Platinium)
		{
			_DiffTime = (float)(raceStats.GetRaceTime() - array[(int)(_FromMedal + 1)]) / 1000f;
		}
		else if (_FromMedal == E_TimeTrialMedal.Platinium)
		{
			_DiffTime = (float)(record - raceStats.GetRaceTime()) / 1000f;
		}
		return false;
	}

	public static bool BeatTime(E_TimeTrialMedal _Medal)
	{
		TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(LoadingManager.LevelToLoad);
		int[] array = new int[5] { 0, timeToBeatFromTrack.Bronze, timeToBeatFromTrack.Silver, timeToBeatFromTrack.Gold, timeToBeatFromTrack.Platinium };
		RcVehicleRaceStats raceStats = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0).Kart.RaceStats;
		if (_Medal == E_TimeTrialMedal.Platinium)
		{
			string startScene = Singleton<GameConfigurator>.Instance.StartScene;
			int time = 0;
			Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref time);
			return raceStats.GetRaceTime() < time;
		}
		return raceStats.GetRaceTime() < array[(int)_Medal];
	}

	public override void SetGameState(E_GameState newState)
	{
		base.SetGameState(newState);
		if (newState == E_GameState.Race)
		{
			UFO.GetComponent<TimeTrialUFO>().Launch();
		}
	}

	protected override void OnLocalHumanDriverRaceEnded(RcVehicle pVehicle)
	{
		base.OnLocalHumanDriverRaceEnded(pVehicle);
		Kart kart = (Kart)pVehicle;
		string startScene = Singleton<GameConfigurator>.Instance.StartScene;
		RcVehicleRaceStats raceStats = kart.RaceStats;
		PlayerData playerData = Singleton<GameConfigurator>.Instance.PlayerDataList[0];
		E_TimeTrialMedal _FromMedal = Singleton<GameSaveManager>.Instance.GetMedal(startScene, isChallenge: false);
		kart.RaceStats.SetRank(1);
		bool flag = false;
		int time = 0;
		Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref time);
		bool medalBeaten = GetMedalBeaten(ref _FromMedal, time, out var _DiffTime);
		Singleton<RewardManager>.Instance.EarnReward(startScene, 1, _FromMedal, _DiffTime);
		if (medalBeaten)
		{
			flag = true;
			Singleton<GameSaveManager>.Instance.SetMedal(startScene, _FromMedal, save: false, checkTimeTrialStar: true);
			kart.KartSound.PlayVoice(KartSound.EVoices.Selection);
		}
		bool flag2 = raceStats.GetRaceTime() < time || time < 0;
		if (flag2)
		{
			flag = true;
			int raceTime = raceStats.GetRaceTime();
			Singleton<GameSaveManager>.Instance.SetTimeTrial(startScene, raceTime, playerData.Character, playerData.Kart, playerData.Custom, playerData.Hat, save: false);
			kart.KartSound.PlayVoice(KartSound.EVoices.Selection);
			kart.RaceStats.SetRank(0);
			HUDInGameHD.TimeTrialResults.SetNewRecord();
			uint encodedCombination = GkUtils.EncodeCombination(Singleton<GameConfigurator>.Instance.GetPlayerConfig());
			GkLeaderboardManager.AddScore(Singleton<GameConfigurator>.Instance.ChampionShipData.Index, Singleton<GameConfigurator>.Instance.CurrentTrackIndex, raceTime, encodedCombination);
		}
		if (Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.SoundManager))
		{
			if (medalBeaten || ((_FromMedal == E_TimeTrialMedal.Platinium) & flag2))
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.FinishGood);
			}
			else
			{
				Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.FinishBad);
			}
		}
		int time2 = 0;
		Singleton<GameSaveManager>.Instance.GetTimeTrialBestTime(startScene, ref time2);
		if (raceStats.GetBestLapTime() < time2 || time2 < 0)
		{
			flag = true;
			Singleton<GameSaveManager>.Instance.SetTimeTrialBestTime(startScene, raceStats.GetBestLapTime());
		}
		if (flag)
		{
			Singleton<GameSaveManager>.Instance.Save();
		}
		Singleton<RewardManager>.Instance.CanUnlockPuzzlePieces(pCanUnlock: true);
	}

	public override void ComputeVehiclesPositionsOnStartLineBasedOnRank()
	{
		GameObject val = GameObject.Find("Start");
		if ((Object)(object)val != (Object)null)
		{
			Transform value = RaycastStartPos(val.transform.GetChild(val.transform.childCount - 1));
			StartPositions[0] = value;
		}
		UFO.GetComponent<TimeTrialUFO>().Place();
	}

	private Transform RaycastStartPos(Transform t)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(t.position + new Vector3(0f, 5f, 0f), -t.up, ref val))
		{
			Debug.DrawRay(t.position + new Vector3(0f, 5f, 0f), -t.up, Color.blue, 500f);
			Debug.DrawRay(val.point, val.normal, Color.red, 500f);
			t.rotation = Quaternion.FromToRotation(t.up, val.normal) * t.rotation;
			((Component)t).transform.position = val.point;
		}
		return t;
	}

	private IEnumerator CreateUFO()
	{
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync("settings", "TimeTrial_Ufo", typeof(GameObject));
		yield return request;
		if (request != null)
		{
			UFO = Object.Instantiate<GameObject>(request.GetAsset<GameObject>());
		}
	}
}
