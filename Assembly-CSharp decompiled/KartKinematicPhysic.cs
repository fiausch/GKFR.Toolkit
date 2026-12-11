using UnityEngine;

public class KartKinematicPhysic : RcKinematicPhysic
{
	private KartCarac kartCarac;

	private CharacterCarac characterCarac;

	public override void Init()
	{
		base.Init();
		characterCarac = ((Component)statsModifiers.Driver).GetComponentInChildren<CharacterCarac>();
		kartCarac = ((Component)statsModifiers.Driver).GetComponentInChildren<KartCarac>();
		UpdateStats();
	}

	public new void FixedUpdate()
	{
		base.FixedUpdate();
	}

	private void UpdateStats()
	{
		GkUtils.ComputedStatsModifiers computedStatsModifiers = GkUtils.ComputeStatsModifiers(kartCarac, characterCarac, statsModifiers.PlayerCustom.KartCustom, statsModifiers.PlayerCustom.BonusCustom);
		modifiedTorque = 2f * statsModifiers.m_deltaMaxTorque * computedStatsModifiers.Acceleration + m_MaxMotorTorque[(int)Difficulty];
		modifiedSpeed = 2f * statsModifiers.m_deltaMaxSpeed * computedStatsModifiers.TopSpeed + m_Speeds[(int)Difficulty].m_MaxSpeedKPH;
		m_Steering.ModifiedMaxAngleHighSpeed = 2f * statsModifiers.m_deltaMaxAngleHighSpeed * computedStatsModifiers.Handling + m_Steering.m_MaxAngleHighSpeed;
		m_Steering.ModifiedMaxAngleLowSpeed = 2f * statsModifiers.m_deltaMaxAngleSlowSpeed * computedStatsModifiers.Handling + m_Steering.m_MaxAngleSlowSpeed;
		m_Steering.ModifiedMaxDriftAngle = 2f * statsModifiers.m_deltaMaxDriftAngle * computedStatsModifiers.Handling + m_Steering.m_MaxDriftAngle;
		m_Aerial.ModifiedLateralCmdGain = 2f * statsModifiers.m_deltaLateralCmdGain * computedStatsModifiers.Handling + m_Aerial.m_LateralCmdGain;
	}
}
