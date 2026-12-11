using UnityEngine;

public class NamePlate : MonoBehaviour
{
	public Vector3 m_vOffset = Vector3.up * 2f;

	public Transform m_oTargetTransform;

	private float m_fDisplayDistance = 20f;

	private float m_fSquaredDisplayDistance;

	private Camera m_oMainCam;

	private Transform m_oThisTransform;

	private Transform m_oCamTransform;

	public void Start()
	{
		m_oThisTransform = ((Component)this).transform;
		m_oMainCam = Camera.main;
		m_oCamTransform = ((Component)m_oMainCam).transform;
		m_fSquaredDisplayDistance = m_fDisplayDistance * m_fDisplayDistance;
	}

	public void setTarget(Transform T)
	{
		m_oTargetTransform = T;
	}

	public void setDisplayDistance(float D)
	{
		m_fDisplayDistance = D;
		m_fSquaredDisplayDistance = m_fDisplayDistance * m_fDisplayDistance;
	}

	public void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = m_oCamTransform.position - m_oTargetTransform.position;
		if (val.sqrMagnitude < m_fSquaredDisplayDistance)
		{
			Vector3 val2 = m_oMainCam.WorldToViewportPoint(m_oTargetTransform.position + m_vOffset);
			if (val2.z > 0f)
			{
				m_oThisTransform.position = val2;
			}
		}
	}

	public NamePlate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
	}
}
