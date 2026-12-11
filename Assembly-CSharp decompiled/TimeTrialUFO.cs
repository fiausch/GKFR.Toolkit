using UnityEngine;

public class TimeTrialUFO : MonoBehaviour
{
	private RcRace m_Race;

	private RcFastPath m_cPathToTake;

	private PathPosition m_PathPosition = PathPosition.UNDEFINED_POSITION;

	private PathPosition m_NextPathPosition = PathPosition.UNDEFINED_POSITION;

	private float FirstDistanceToPath;

	private float m_fCurrentSpeed;

	protected Vector3 m_Direction = Vector3.zero;

	public float UfoHeight = 3f;

	private bool _Active;

	private Transform m_pTransform;

	private int m_iTimeToBeatMs;

	private int m_iNbLap;

	private float m_fPathLength;

	private bool m_bFirstStartCross;

	private float m_fBaseSpeed;

	private float m_fCrossDistance;

	public float XOffset;

	public void Awake()
	{
		m_pTransform = ((Component)this).transform;
		((Component)this).GetComponent<Renderer>().enabled = false;
	}

	public void FixedUpdate()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		if (!_Active || m_cPathToTake == null)
		{
			return;
		}
		int num = (int)(Time.fixedDeltaTime * 1000f);
		float num2 = (float)num / 1000f;
		m_cPathToTake.UpdatePathPosition(ref m_PathPosition, m_pTransform.position, 3, 1, _2D: false, _loopSearch: true);
		m_NextPathPosition = m_PathPosition;
		if (FirstDistanceToPath == 0f)
		{
			FirstDistanceToPath = 5f + Mathf.Clamp(Mathf.Abs(m_cPathToTake.GetSignedDistToSegment2D(m_pTransform.position, m_PathPosition.index, Vector3.up)), 0f, 50f);
		}
		else if (FirstDistanceToPath > 5f && Mathf.Abs(m_cPathToTake.GetSignedDistToSegment2D(m_pTransform.position, m_PathPosition.index, Vector3.up)) < 1f)
		{
			FirstDistanceToPath = 5f;
		}
		float _distance = FirstDistanceToPath;
		Vector3 val = m_cPathToTake.MoveOnPath(ref m_NextPathPosition, ref _distance, _smooth: true) + Vector3.up * UfoHeight;
		Vector3 val2 = val - m_pTransform.position;
		m_Direction = val2.normalized;
		if (m_Direction != Vector3.zero)
		{
			Quaternion val3 = default;
			val3 = Quaternion.LookRotation(m_Direction);
			if (m_pTransform.rotation != val3)
			{
				m_pTransform.rotation = val3;
			}
			Transform pTransform = m_pTransform;
			pTransform.position += num2 * (m_Direction * m_fCurrentSpeed);
		}
		if (m_iNbLap < 0)
		{
			m_fCurrentSpeed = m_fBaseSpeed;
			return;
		}
		m_iTimeToBeatMs -= num;
		float distToEndOfPath = m_cPathToTake.GetDistToEndOfPath(m_NextPathPosition.index, m_NextPathPosition.ratio);
		int num3 = m_iNbLap;
		if (!m_bFirstStartCross && m_NextPathPosition.index == 0)
		{
			num3--;
		}
		distToEndOfPath += m_fPathLength * (float)num3 - m_fCrossDistance;
		if (distToEndOfPath > 1f && m_iTimeToBeatMs > 200)
		{
			m_fCurrentSpeed = distToEndOfPath / ((float)m_iTimeToBeatMs / 1000f);
		}
	}

	public void Place()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("Race");
		m_Race = null;
		if ((Object)(object)val != (Object)null)
		{
			m_Race = val.GetComponent<RcRace>();
		}
		GameObject val2 = GameObject.Find("Paths" + Singleton<GameConfigurator>.Instance.StartScene + "(Clone)");
		if ((Object)(object)val2 != (Object)null)
		{
			AIPathHandler component = val2.GetComponent<AIPathHandler>();
			if (Object.op_Implicit((Object)(object)component))
			{
				m_cPathToTake = component.GetFirstPath(E_PathType.GOOD);
			}
		}
		if (m_cPathToTake != null)
		{
			GameObject val3 = GameObject.Find("Start");
			if ((Object)(object)val3 != (Object)null)
			{
				Transform child = val3.transform.GetChild(val3.transform.childCount - 1);
				m_pTransform.position = child.position + Vector3.up * UfoHeight + child.right * XOffset;
			}
			m_cPathToTake.UpdatePathPosition(ref m_PathPosition, m_pTransform.position, 0, 0, _2D: false, _loopSearch: true);
			m_fPathLength = m_cPathToTake.GetTotalLength(_includeLoopSegment: true);
			float distToEndOfPath = m_cPathToTake.GetDistToEndOfPath(m_PathPosition.index, m_PathPosition.ratio);
			m_iNbLap = m_Race.GetRaceNbLap();
			distToEndOfPath += m_fPathLength * (float)m_iNbLap;
			string startScene = Singleton<GameConfigurator>.Instance.StartScene;
			TimeTrialConfig timeToBeatFromTrack = TimeTrialConfigsContainer.GetTimeToBeatFromTrack(LoadingManager.LevelToLoad);
			E_TimeTrialMedal medal = Singleton<GameSaveManager>.Instance.GetMedal(startScene, isChallenge: true);
			m_iTimeToBeatMs = 0;
			switch (medal)
			{
			case E_TimeTrialMedal.Platinium:
				Singleton<GameSaveManager>.Instance.GetTimeTrialRecord(startScene, ref m_iTimeToBeatMs);
				break;
			case E_TimeTrialMedal.Gold:
				m_iTimeToBeatMs = timeToBeatFromTrack.Platinium;
				break;
			case E_TimeTrialMedal.Silver:
				m_iTimeToBeatMs = timeToBeatFromTrack.Gold;
				break;
			case E_TimeTrialMedal.Bronze:
				m_iTimeToBeatMs = timeToBeatFromTrack.Silver;
				break;
			case E_TimeTrialMedal.None:
				m_iTimeToBeatMs = timeToBeatFromTrack.Bronze;
				break;
			default:
				m_iTimeToBeatMs = 1;
				break;
			}
			m_fCurrentSpeed = distToEndOfPath / ((float)m_iTimeToBeatMs / 1000f);
			m_fBaseSpeed = m_fCurrentSpeed;
			m_bFirstStartCross = false;
		}
		((Component)this).GetComponent<Renderer>().enabled = true;
	}

	public void Launch()
	{
		_Active = true;
	}

	public void CrossStartLine()
	{
		if (!m_bFirstStartCross)
		{
			m_bFirstStartCross = true;
		}
		_ = m_iNbLap;
		m_iNbLap--;
		m_fCrossDistance = m_cPathToTake.GetDistToEndOfPath(m_NextPathPosition.index, m_NextPathPosition.ratio);
		if (m_fCrossDistance > m_fPathLength * 0.5f)
		{
			m_fCrossDistance -= m_fPathLength;
		}
	}

	public TimeTrialUFO()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
