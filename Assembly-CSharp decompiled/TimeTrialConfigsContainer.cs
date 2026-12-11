using System;
using Aube;
using UnityEngine;

public class TimeTrialConfigsContainer : Aube.Singleton<TimeTrialConfigsContainer>
{
	[Serializable]
	public class TimeTrialDatas : EnumArray<TrackId, TimeTrialConfig>
	{
	}

	[SerializeField]
	private TimeTrialDatas m_timeTrialConfigs;

	public static TimeTrialDatas TimeTrialDatasContainer => Aube.Singleton<TimeTrialConfigsContainer>.Instance.m_timeTrialConfigs;

	public static TimeTrialConfig GetTimeToBeatFromTrack(string level)
	{
		int num = (int)GameConfigurator.ToTrackEnum(level);
		if (num < Aube.Singleton<TimeTrialConfigsContainer>.Instance.m_timeTrialConfigs.Length)
		{
			return Aube.Singleton<TimeTrialConfigsContainer>.Instance.m_timeTrialConfigs[num];
		}
		return null;
	}
}
