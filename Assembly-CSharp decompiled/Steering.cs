using System;

[Serializable]
public class Steering
{
	public float m_MaxAngleSlowSpeed = 20f;

	public float m_MaxAngleHighSpeed = 5f;

	public float m_AngleHighSpeedKPH = 70f;

	public float m_MaxDriftAngle = 15f;

	protected float modifiedMaxAngleHighSpeed;

	protected float modifiedMaxAngleLowSpeed;

	protected float modifiedMaxDriftAngle;

	private float m_AngleHighSpeedKPHInv;

	public float ModifiedMaxAngleHighSpeed
	{
		get
		{
			return modifiedMaxAngleHighSpeed;
		}
		set
		{
			modifiedMaxAngleHighSpeed = value;
		}
	}

	public float ModifiedMaxAngleLowSpeed
	{
		get
		{
			return modifiedMaxAngleLowSpeed;
		}
		set
		{
			modifiedMaxAngleLowSpeed = value;
		}
	}

	public float ModifiedMaxDriftAngle
	{
		get
		{
			return modifiedMaxDriftAngle;
		}
		set
		{
			modifiedMaxDriftAngle = value;
		}
	}

	public float GetAngleHighSpeedKPHInv()
	{
		return m_AngleHighSpeedKPHInv;
	}

	public void SetAngleHighSpeedKPHInv(float v)
	{
		m_AngleHighSpeedKPHInv = v;
	}
}
