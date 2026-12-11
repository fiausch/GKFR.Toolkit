using System;
using Steamworks;

namespace Aube;

public class AchievementManagerSteam : AchievementManager
{
	private bool m_IsInitialized;

	private bool m_bStatsValid;

	private bool m_bRequestedStats;

	private bool m_bStoreStats;

	protected Callback<UserStatsReceived_t> m_UserStatsReceived;

	public override void ReportProgresse(string achievementId, float progress, BasePlayerHandle.PlayerId ident)
	{
		throw new NotImplementedException();
	}

	public override void UnlockAchievement(string achievementId, BasePlayerHandle.PlayerId ident)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!m_bStatsValid)
		{
			Log.Error("Steam stats not initialized. Can't push achievement.");
		}
		if (SteamUtils.GetAppID().m_AppId == 480)
		{
			SteamUserStats.SetAchievement("ACH_WIN_ONE_GAME");
		}
		else
		{
			SteamUserStats.SetAchievement(achievementId);
		}
		m_bStoreStats = true;
	}

	public void ResetAchievement(string achievementId)
	{
		if (!m_bStatsValid)
		{
			Log.Error("Steam stats not initialized. Can't reset achievement.");
		}
		SteamUserStats.ClearAchievement(achievementId);
		m_bStoreStats = true;
	}

	public override void Init()
	{
	}

	protected AchievementManagerSteam()
	{
		m_IsInitialized = false;
		m_bStatsValid = false;
		m_bRequestedStats = false;
	}

	private void Update()
	{
		if (SteamManager.Initialized)
		{
			if (!m_IsInitialized)
			{
				m_IsInitialized = true;
				m_UserStatsReceived = Callback<UserStatsReceived_t>.Create((DispatchDelegate<UserStatsReceived_t>)OnUserStatsReceived);
				m_bStatsValid = false;
				m_bRequestedStats = false;
				m_bStoreStats = false;
			}
			if (!m_bRequestedStats)
			{
				m_bRequestedStats = SteamUserStats.RequestCurrentStats();
			}
			if (m_bStoreStats)
			{
				SteamUserStats.StoreStats();
				m_bStoreStats = false;
			}
		}
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between I4 and Unknown
		if ((ulong)new CGameID(SteamUtils.GetAppID()) == pCallback.m_nGameID && 1 == (int)pCallback.m_eResult)
		{
			m_bStatsValid = true;
		}
	}
}
