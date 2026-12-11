using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class RcKinematicStatistics : MonoBehaviour
{
	public float fDebugScale = 0.05f;

	public int iStorageLimit = 1000;

	public bool Record;

	public bool Save;

	protected RcKinematicPhysic m_pComp;

	protected List<RcPhysStats> m_pRecord;

	protected float m_fCurTime;

	protected bool m_bRecording;

	protected static int s_iSaveIndex;

	public void Awake()
	{
		m_pComp = ((Component)this).gameObject.GetComponent<RcKinematicPhysic>();
	}

	public void Start()
	{
	}

	public void StartRecording()
	{
		m_bRecording = true;
		m_fCurTime = 0f;
		m_pRecord = new List<RcPhysStats>();
	}

	public void StopRecording()
	{
		m_bRecording = false;
	}

	public void FixedUpdate()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (m_bRecording && (Object)(object)m_pComp != (Object)null)
		{
			if (iStorageLimit > 0 && m_pRecord.Count >= iStorageLimit)
			{
				m_pRecord.RemoveAt(0);
			}
			float fixedDeltaTime = Time.fixedDeltaTime;
			RcPhysStats rcPhysStats = new RcPhysStats
			{
				fTime = m_fCurTime,
				vPos = m_pComp.GetVehicleBodyTransform().position,
				vOrient = m_pComp.GetVehicleBodyTransform().rotation,
				fWheelSpeed = m_pComp.GetWheelSpeed(),
				fWheelSpeedMs = m_pComp.GetVehicle().GetWheelSpeedMS()
			};
			float fTurningRadius = 0f;
			float steeringAngle = m_pComp.GetVehicle().GetSteeringAngle();
			if (Mathf.Abs(steeringAngle) > 0.0001f)
			{
				float num = Mathf.Tan(steeringAngle);
				fTurningRadius = -1f * m_pComp.GetFrontToRearWheelLength() / num;
			}
			rcPhysStats.fTurningRadius = fTurningRadius;
			m_fCurTime += fixedDeltaTime;
		}
	}

	public void Update()
	{
		if (m_pComp.GetVehicle().GetControlType() == RcVehicle.ControlType.Human)
		{
			if (Input.GetKeyDown((KeyCode)116))
			{
				if (Time.fixedDeltaTime < 0.01f)
				{
					Time.fixedDeltaTime = 1f / 60f;
				}
				else
				{
					Time.fixedDeltaTime = 1f / 120f;
				}
			}
			if (Input.GetKeyDown((KeyCode)121))
			{
				Record = !m_bRecording;
			}
			if (Input.GetKeyDown((KeyCode)117))
			{
				Save = true;
			}
		}
		if (Record != m_bRecording)
		{
			if (m_bRecording)
			{
				StopRecording();
			}
			else
			{
				StartRecording();
			}
		}
		if (Save)
		{
			Save = false;
			AutoSaveNew();
		}
	}

	public void AutoSaveNew()
	{
		string text;
		do
		{
			text = "CarPhysStats" + ++s_iSaveIndex + ".csv";
		}
		while (File.Exists(text));
		SaveAs(text);
	}

	public void SaveAs(string fileName)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		using StreamWriter streamWriter = new StreamWriter(fileName);
		streamWriter.Write("Time; PosX; PosY; PosZ; TrickMvY; Ground; Inertia; VX; VY; VZ; WheelSpeed; SteeringRadius");
		streamWriter.WriteLine();
		bool flag = true;
		RcPhysStats rcPhysStats = default;
		foreach (RcPhysStats item in m_pRecord)
		{
			float num = 1f / Time.fixedDeltaTime;
			if (flag)
			{
				rcPhysStats = item;
			}
			else
			{
				num = 1f / (item.fTime - rcPhysStats.fTime);
			}
			streamWriter.Write("{0}; {1}; {2}; {3}; {4}; {5}; {6}", new object[7]
			{
				item.fTime,
				item.vPos.x,
				item.vPos.y,
				item.vPos.z,
				item.vCombineMv.y,
				0,
				0
			});
			float num2 = (item.vPos.x - rcPhysStats.vPos.x) * num;
			float num3 = (item.vPos.y - rcPhysStats.vPos.y) * num;
			float num4 = (item.vPos.z - rcPhysStats.vPos.z) * num;
			streamWriter.Write("; {0}; {1}; {2}; {3}; {4}", new object[5] { num2, num3, num4, item.fWheelSpeedMs, item.fTurningRadius });
			for (int i = 0; i < item.Wheel.Length; i++)
			{
				RcWheelStats rcWheelStats = item.Wheel[i];
				RcWheelStats rcWheelStats2 = rcPhysStats.Wheel[i];
				streamWriter.Write("; {0}; {1}; {2}; {3}", new object[4] { rcWheelStats.fRestHeight, rcWheelStats.fGroundHeight, rcWheelStats.fCompression, rcWheelStats.fAnchorSpeed });
				streamWriter.Write("; {0}; {1}; {2}; {3}; {4}", new object[5]
				{
					rcWheelStats.vGroundNormal.x,
					rcWheelStats.vGroundNormal.y,
					rcWheelStats.vGroundNormal.z,
					rcWheelStats.iSurface,
					rcWheelStats.bOnGround ? 1 : 0
				});
				float num5 = (rcWheelStats.fRestHeight - rcWheelStats2.fRestHeight) * num;
				float num6 = (rcWheelStats.fGroundHeight - rcWheelStats2.fGroundHeight) * num;
				if (!rcWheelStats.bOnGround || !rcWheelStats2.bOnGround)
				{
					num6 = 0f;
				}
				streamWriter.Write("; {0}; {1}", num5, num6);
			}
			streamWriter.WriteLine();
			flag = false;
			rcPhysStats = item;
		}
	}
}
