using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MovementRecorder
{
	private class FrameMoveData
	{
		public Vector3 position;

		public Vector3 move;

		public float speed;

		public float deltaTime;

		public FrameMoveData(Vector3 position, Vector3 move, float speed, float deltaTime)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			this.position = position;
			this.move = move;
			this.speed = speed;
			this.deltaTime = deltaTime;
		}
	}

	private Transform m_target;

	private float m_recordDuration;

	private Vector3 m_lastPosition;

	private Queue<FrameMoveData> m_lastFramesData = new Queue<FrameMoveData>();

	private float m_lastFramesDuration;

	private FrameMoveData m_frameData = new FrameMoveData(new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 0f), 0f, 0f);

	public Vector3 CurrentDirection
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float CurrentSpeed { get; private set; }

	public float CurrentAngle { get; private set; }

	public float VerticalSpeed { get; private set; }

	public MovementRecorder(Transform target, float recordDuration)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		m_target = target;
		m_recordDuration = recordDuration;
		m_lastPosition = m_target.position;
		InitQueue();
	}

	public void Reset()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		m_lastPosition = m_target.position;
		m_lastFramesData.Clear();
		m_lastFramesDuration = 0f;
		InitQueue();
	}

	private void InitQueue()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		float fixedDeltaTime = Time.fixedDeltaTime;
		int num = (int)(m_recordDuration / fixedDeltaTime);
		FrameMoveData item = new FrameMoveData(m_target.position, Vector3.zero, 0f, fixedDeltaTime);
		for (int i = 0; i < num; i++)
		{
			m_lastFramesData.Enqueue(item);
			m_lastFramesDuration += fixedDeltaTime;
		}
	}

	public void Update(float recordDuration)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)m_target == (Object)null))
		{
			m_recordDuration = recordDuration;
			Vector3 move = m_target.position - m_lastPosition;
			m_lastPosition = m_target.position;
			m_frameData.position = m_target.position;
			m_frameData.move = move;
			m_frameData.speed = move.magnitude;
			m_frameData.deltaTime = Time.deltaTime;
			UpdateQueue(m_frameData);
			UpdateAverages(m_recordDuration);
		}
	}

	private void UpdateQueue(FrameMoveData newFrameData)
	{
		float deltaTime = newFrameData.deltaTime;
		m_lastFramesData.Enqueue(newFrameData);
		m_lastFramesDuration += deltaTime;
		FrameMoveData frameMoveData = m_lastFramesData.Peek();
		while (m_lastFramesDuration > m_recordDuration && m_lastFramesData.Count > 0)
		{
			m_lastFramesDuration -= frameMoveData.deltaTime;
			m_lastFramesData.Dequeue();
			frameMoveData = m_lastFramesData.Peek();
		}
	}

	private void UpdateAverages(float lastXseconds)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		FrameMoveData frameMoveData = m_lastFramesData.Peek();
		foreach (FrameMoveData lastFramesDatum in m_lastFramesData)
		{
			float num4 = lastFramesDatum.speed / lastFramesDatum.deltaTime;
			val += lastFramesDatum.move / lastFramesDatum.deltaTime;
			num += num4;
			num2 += Vector3.SignedAngle(frameMoveData.move, lastFramesDatum.move, Vector3.up) * num4;
			num3 += lastFramesDatum.move.y;
			frameMoveData = lastFramesDatum;
		}
		CurrentSpeed = num / (float)m_lastFramesData.Count;
		Vector3 val2 = val / (float)m_lastFramesData.Count;
		CurrentDirection = val2.normalized;
		CurrentAngle = num2 / (float)m_lastFramesData.Count;
		VerticalSpeed = num3 / (float)m_lastFramesData.Count;
	}
}
