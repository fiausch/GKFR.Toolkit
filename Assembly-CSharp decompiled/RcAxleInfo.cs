using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class RcAxleInfo
{
	public bool m_HasMotor;

	public bool m_HasSteering;

	public bool m_HasHandBrake;

	[Range(0f, 4000f)]
	public float antiRollBar;

	private RcWheel m_LeftWheel;

	private RcWheel m_RightWheel;

	public Vector3 WorldPosition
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

	public void SetLeftWheel(RcWheel wheel)
	{
		m_LeftWheel = wheel;
	}

	public RcWheel GetLeftWheel()
	{
		return m_LeftWheel;
	}

	public void SetRightWheel(RcWheel wheel)
	{
		m_RightWheel = wheel;
	}

	public RcWheel GetRightWheel()
	{
		return m_RightWheel;
	}

	public bool isGrounded()
	{
		if (m_LeftWheel.isGrounded())
		{
			return m_RightWheel.isGrounded();
		}
		return false;
	}

	public bool IsInFront()
	{
		if ((Object)(object)GetLeftWheel() != (Object)null)
		{
			return GetLeftWheel().IsInFront();
		}
		if ((Object)(object)GetRightWheel() != (Object)null)
		{
			return GetRightWheel().IsInFront();
		}
		return false;
	}
}
