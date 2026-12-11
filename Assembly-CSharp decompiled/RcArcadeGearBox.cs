using System.Collections.Generic;
using Aube;
using UnityEngine;

public class RcArcadeGearBox : RcGearBox
{
	public List<float> m_vAcceleration;

	public List<float> m_vSpeed;

	private int m_iGear;

	public float m_fReverseMaxSpeedKph;

	protected RcVehicle m_pVehicle;

	private RcVehiclePhysic m_vehiclePhysic;

	public RcArcadeGearBox()
	{
		m_vAcceleration = new List<float>();
		m_vSpeed = new List<float>();
		m_iGear = 0;
		m_fReverseMaxSpeedKph = 0f;
	}

	public override float GetBackwardMaxSpeed()
	{
		return RcUtils.KphToMs(0f - m_fReverseMaxSpeedKph);
	}

	public override int GetCurrentGear()
	{
		return m_iGear;
	}

	public virtual void Awake()
	{
		m_pVehicle = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVehicle>();
		m_vehiclePhysic = ((Component)this).GetComponent<RcVehiclePhysic>();
	}

	public override float ComputeAcceleration(float _speedMS)
	{
		if (_speedMS < 0f)
		{
			return 0f;
		}
		int i;
		for (i = 0; i < m_vSpeed.Count && _speedMS >= RcUtils.KphToMs(GetSpeed(i)); i++)
		{
		}
		m_iGear = i;
		if (i == m_vSpeed.Count)
		{
			m_iGear--;
		}
		if (i != 0)
		{
			i--;
		}
		if (i < 0 || i >= m_vSpeed.Count)
		{
			return 0f;
		}
		for (i = 0; i < m_vSpeed.Count && _speedMS >= GetSpeed(i); i++)
		{
		}
		i--;
		if (i < 0 || i >= m_vSpeed.Count)
		{
			return 0f;
		}
		if (m_vAcceleration.Count == m_vSpeed.Count && i < m_vSpeed.Count - 1)
		{
			float speed = GetSpeed(i + 1);
			if (speed < GetSpeed(i))
			{
				Log.Warning("speed values must be crescent");
				m_vSpeed[i + 1] = GetSpeed(i) + 0.01f;
				return 0f;
			}
			float num = RcUtils.KphToMs(speed - GetSpeed(i));
			float acceleration = GetAcceleration(i + 1);
			if (acceleration < GetAcceleration(i))
			{
				Log.Warning("acceleration values must be crescent");
				m_vAcceleration[i + 1] = GetAcceleration(i) + 0.01f;
				return 0f;
			}
			return num / (acceleration - GetAcceleration(i));
		}
		return 0f;
	}

	public override float GetMaxSpeed()
	{
		if (m_vSpeed.Count > 0)
		{
			return RcUtils.KphToMs(GetSpeed(m_vSpeed.Count - 1));
		}
		return 0f;
	}

	public override float ComputeNormalizedRpm(float speedMs)
	{
		return speedMs / RcUtils.KphToMs(m_vehiclePhysic.m_Speeds[(int)m_vehiclePhysic.Difficulty].m_MaxSpeedKPH);
	}

	public virtual float GetSpeed(int _Index)
	{
		return m_vSpeed[_Index];
	}

	public virtual float GetAcceleration(int _Index)
	{
		return m_vAcceleration[_Index];
	}
}
