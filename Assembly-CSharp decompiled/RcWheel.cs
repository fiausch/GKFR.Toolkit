using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class RcWheel : MonoBehaviour
{
	public WheelCollider Collider { get; set; }

	public Transform Mesh { get; set; }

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

	public Quaternion WorldRotation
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

	public int GroundSurface { get; set; }

	public Vector3 GroundNormal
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

	public float HandBrake { get; set; }

	public void UpdateWorldPose()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = default;
		Quaternion val2 = default;
		Collider.GetWorldPose(ref val, ref val2);
		WorldPosition = val;
		Mesh.position = val;
		WorldRotation = val2;
		Mesh.rotation = val2;
	}

	public bool isGrounded()
	{
		return Collider.isGrounded;
	}

	public void Reset()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		((Collider)Collider).attachedRigidbody.angularVelocity = Vector3.zero;
	}

	public Vector3 GetWorldPos()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)((Collider)Collider).attachedRigidbody).transform.position;
	}

	public Vector3 GetLocalPos()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)Collider).transform.localPosition;
	}

	public float GetRpm()
	{
		return Collider.rpm;
	}

	public float GetRadius()
	{
		return Collider.radius;
	}

	public void SetAngularVelocityRad(float omega)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 angularVelocity = new Vector3(omega, 0f, 0f);
		((Collider)Collider).attachedRigidbody.angularVelocity = angularVelocity;
	}

	public void SetLinearVelocity(float speed_ms)
	{
		float angularVelocityRad = speed_ms / (GetRadius() * 2f * (float)Math.PI);
		SetAngularVelocityRad(angularVelocityRad);
	}

	public float GetLinearVelocity()
	{
		return (float)Math.PI * 2f * GetRadius() * GetRpm() / 60f;
	}

	public bool IsOnLeft()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetLocalPos().x < 0f;
	}

	public bool IsOnRight()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetLocalPos().x > 0f;
	}

	public bool IsInFront()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetLocalPos().z > 0f;
	}

	public void SetWheelsLayer(int layer)
	{
		((Component)Collider).gameObject.layer = layer;
	}
}
