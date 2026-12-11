using UnityEngine;

public class QuadShadow : MonoBehaviour
{
	private bool m_bUpdated;

	public float m_fMaxDistProj = 10f;

	public LayerMask m_oLayerProj;

	private Transform m_pBoneAttach;

	public void Start()
	{
		m_pBoneAttach = ((Component)this).transform.parent;
	}

	public void Update()
	{
		m_bUpdated = false;
	}

	public void OnWillRenderObject()
	{
		if (!m_bUpdated)
		{
			ComputeQuadShadow();
		}
	}

	private void ComputeQuadShadow()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(m_pBoneAttach.position + Vector3.up, Vector3.down, ref val, m_fMaxDistProj, m_oLayerProj.value))
		{
			((Component)this).transform.position = val.point;
			Quaternion identity = Quaternion.identity;
			Vector3 val2 = Vector3.Cross(Vector3.Cross(m_pBoneAttach.up, val.normal), val.normal);
			identity.SetLookRotation(val.normal, -val2);
			((Component)this).transform.rotation = identity;
			((Component)this).transform.localScale = Vector3.one;
		}
		else
		{
			((Component)this).transform.localScale = Vector3.zero;
		}
		m_bUpdated = true;
	}
}
