using UnityEngine;

public class StatsModifiers : MonoBehaviour
{
	public float m_deltaMaxTorque;

	public float m_deltaMaxSpeed;

	public float m_deltaMaxAngleSlowSpeed;

	public float m_deltaMaxAngleHighSpeed;

	public float m_deltaMaxDriftAngle;

	public float m_deltaLateralCmdGain;

	private PlayerCustom m_playerCustom;

	private Driver m_driver;

	public PlayerCustom PlayerCustom
	{
		get
		{
			return m_playerCustom;
		}
		set
		{
			m_playerCustom = value;
		}
	}

	public Driver Driver
	{
		get
		{
			return m_driver;
		}
		set
		{
			m_driver = value;
		}
	}
}
