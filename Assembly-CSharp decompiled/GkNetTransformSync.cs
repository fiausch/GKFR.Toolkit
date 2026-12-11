using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aube;
using Photon.Pun;
using UnityEngine;

public class GkNetTransformSync : MonoBehaviour, IPunObservable, IGkNetRpc
{
	public enum ComponentToSynchronize
	{
		TRANSFORM,
		RIGIDBODY
	}

	private struct State(double timestamp, Vector3 position, Vector3 velocity, Quaternion rotation)
	{
		public double Timestamp = timestamp;

		public Vector3 Position = position;

		public Vector3 Velocity = velocity;

		public Quaternion Rotation = rotation;

		public override string ToString()
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			return string.Format("Time: {0}, Pos: {1}, Velocity: {2}, Rot: {3}", new object[4] { Timestamp, Position, Velocity, Rotation });
		}
	}

	private const float MAX_EXTRAPOLATION_DELAY = 0.5f;

	private const int MAX_STORED_STATES = 10;

	private const float DELAY_BETWEEN_SYNCHRO_MESSAGES = 0.1f;

	private List<State> m_states = new List<State>();

	private Transform m_transform;

	private Rigidbody m_rigidBody;

	private Vector3 m_previousPosition = Vector3.negativeInfinity;

	private Vector3 m_velocity = Vector3.zero;

	private ComponentToSynchronize m_componentToSynchronize;

	private float m_lastSendTime;

	private static int m_sceneryLayerMask;

	public void SetComponentToSynchronize(ComponentToSynchronize component)
	{
		m_componentToSynchronize = component;
	}

	public void ForceTeleport()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		m_states.Clear();
		m_previousPosition = Vector3.negativeInfinity;
		m_velocity = Vector3.zero;
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!((Behaviour)this).enabled)
		{
			return;
		}
		if (stream.IsWriting)
		{
			if (m_componentToSynchronize == ComponentToSynchronize.RIGIDBODY)
			{
				stream.SendNext((object)m_rigidBody.position);
				stream.SendNext((object)m_rigidBody.velocity);
				stream.SendNext((object)m_rigidBody.rotation);
			}
			else
			{
				UpdatePreviousPositionAndVelocityFromTransform();
				stream.SendNext((object)m_transform.position);
				stream.SendNext((object)m_velocity);
				stream.SendNext((object)m_transform.rotation);
			}
		}
		else
		{
			Vector3 position = (Vector3)stream.ReceiveNext();
			Vector3 velocity = (Vector3)stream.ReceiveNext();
			Quaternion rotation = (Quaternion)stream.ReceiveNext();
			AddState(new State(info.SentServerTime, position, velocity, rotation));
		}
	}

	public bool OnRpc(byte rpcId, object[] p)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("RPCSynchro"))
		{
			RPCSynchro((double)p[0], (Vector3)p[1], (Vector3)p[2], (Quaternion)p[3]);
			return true;
		}
		return false;
	}

	public void RegisterPositionUpdateOnce(Action callback)
	{
	}

	private void Awake()
	{
		m_transform = ((Component)this).transform;
		m_rigidBody = ((Component)this).GetComponent<Rigidbody>();
		m_sceneryLayerMask = LayerMask.GetMask(new string[8] { "ColMainTarmac", "ColMainDirt", "ColGrass", "ColWall", "ColMud", "ColDirt", "ColSnow", "ColWood" });
	}

	private void OnEnable()
	{
		ForceTeleport();
	}

	private void FixedUpdate()
	{
		if (!GkNetMgr.Instance.IsDisconnected)
		{
			switch (GkNetMgr.Instance.Network)
			{
			case GkNetMgr.NetworkType.NINTENDO_SWITCH_LOCAL_WIRELESS:
				FixedUpdatePia();
				break;
			case GkNetMgr.NetworkType.PHOTON_CLOUD:
				FixedUpdatePhoton();
				break;
			}
		}
	}

	private void FixedUpdatePhoton()
	{
		MoveRemoteObject();
	}

	private void FixedUpdatePia()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			if (Time.fixedUnscaledTime - m_lastSendTime >= 0.1f)
			{
				m_lastSendTime = Time.fixedUnscaledTime;
				if (m_componentToSynchronize == ComponentToSynchronize.RIGIDBODY)
				{
					GkNetMgr.Instance.RpcLessImportant((MonoBehaviour)(object)this, "RPCSynchro", (RpcTarget)1, 1, GkNetMgr.Instance.GetNetworkTime(), m_rigidBody.position, m_rigidBody.velocity, m_rigidBody.rotation);
				}
				else
				{
					UpdatePreviousPositionAndVelocityFromTransform();
					GkNetMgr.Instance.RpcLessImportant((MonoBehaviour)(object)this, "RPCSynchro", (RpcTarget)1, 1, GkNetMgr.Instance.GetNetworkTime(), m_transform.position, m_velocity, m_transform.rotation);
				}
			}
		}
		else
		{
			MoveRemoteObject();
		}
	}

	[PunRPC]
	private void RPCSynchro(double time, Vector3 position, Vector3 velocity, Quaternion rotation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		AddState(new State(time, position, velocity, rotation));
	}

	private void MoveRemoteObject()
	{
		if (!GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject) && m_states.Count != 0)
		{
			double interpolationTime = GkNetMgr.Instance.GetNetworkTime() - (double)GkNetMgr.Instance.BackInTimeDelay;
			MoveTowardsFuturePosition(interpolationTime);
		}
	}

	private void MoveTowardsFuturePosition(double interpolationTime)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		float value = GamePreferences.NetNewSyncExtrapolationTime.Value;
		double time = interpolationTime + (double)value;
		State state = ComputeState(time);
		float num = Time.fixedDeltaTime / value;
		Vector3 val = Vector3.Lerp(m_transform.position, state.Position, num);
		Quaternion val2 = Quaternion.Slerp(m_transform.rotation, state.Rotation, num);
		_ = val2.w;
		_ = float.NaN;
		Vector3 velocity = Vector3.Lerp(m_velocity, state.Velocity, num);
		if ((Object)(object)m_rigidBody != (Object)null)
		{
			Vector3 val3 = val - m_transform.position;
			RaycastHit val4 = default;
			if (m_rigidBody.SweepTest(val3, ref val4, val3.magnitude, (QueryTriggerInteraction)1) && ((1 << ((Component)val4.collider).gameObject.layer) & m_sceneryLayerMask) != 0)
			{
				Vector3 normal = val4.normal;
				float num2 = 0f - Vector3.Dot(val3, normal);
				val += normal * num2;
			}
		}
		SetCoordinates(val, val2, velocity);
		m_velocity = velocity;
	}

	private State ComputeState(double time)
	{
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		State result = m_states[0];
		for (int i = 0; i < m_states.Count; i++)
		{
			if (!(m_states[i].Timestamp <= time) && i != m_states.Count - 1)
			{
				continue;
			}
			State state = m_states[i];
			if (i == 0)
			{
				float num = (float)(time - state.Timestamp);
				if (num > 0.5f)
				{
					num = 0.5f;
				}
				result.Position = state.Position + state.Velocity * num;
				result.Velocity = state.Velocity;
				result.Timestamp = time;
				if (m_states.Count > 1)
				{
					State state2 = m_states[1];
					float num2 = (float)(state.Timestamp - state2.Timestamp);
					float num3 = (num + num2) / num2;
					result.Rotation = Quaternion.SlerpUnclamped(state2.Rotation, state.Rotation, num3);
					if (result.Rotation.w != float.NaN)
					{
					}
				}
				else
				{
					result.Rotation = state.Rotation;
					if (result.Rotation.w != float.NaN)
					{
					}
				}
			}
			else
			{
				State state3 = m_states[i - 1];
				float num4 = (float)((time - state.Timestamp) / (state3.Timestamp - state.Timestamp));
				result.Position = Vector3.Lerp(state.Position, state3.Position, num4);
				result.Rotation = Quaternion.Slerp(state.Rotation, state3.Rotation, num4);
				result.Velocity = Vector3.Lerp(state.Velocity, state3.Velocity, num4);
				result.Timestamp = time;
				if (result.Rotation.w != float.NaN)
				{
				}
			}
			break;
		}
		_ = result.Rotation.w;
		_ = float.NaN;
		return result;
	}

	private void SetCoordinates(Vector3 position, Quaternion rotation, Vector3 velocity)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (m_componentToSynchronize == ComponentToSynchronize.RIGIDBODY)
		{
			m_rigidBody.position = position;
			m_rigidBody.rotation = rotation;
			m_rigidBody.velocity = velocity;
		}
		else
		{
			m_transform.position = position;
			m_transform.rotation = rotation;
		}
	}

	private void UpdatePreviousPositionAndVelocityFromTransform()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = m_transform.position;
		if (m_previousPosition.x == float.NegativeInfinity)
		{
			m_velocity = Vector3.zero;
			m_previousPosition = position;
		}
		else
		{
			m_velocity = position - m_previousPosition;
			m_previousPosition = position;
		}
	}

	private void AddState(State state)
	{
		if (m_states.Count == 10)
		{
			m_states.RemoveAt(9);
		}
		if (m_states.Count == 0)
		{
			m_states.Add(state);
			return;
		}
		for (int i = 0; i < m_states.Count; i++)
		{
			if (state.Timestamp > m_states[i].Timestamp)
			{
				m_states.Insert(i, state);
				break;
			}
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	private void Log(string msg)
	{
		Aube.Log.Error(((object)((Component)this).gameObject).ToString() + ": " + msg, LogTag.NetTransformSync);
	}

	public GkNetTransformSync()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
