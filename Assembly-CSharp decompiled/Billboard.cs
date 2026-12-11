using UnityEngine;

public class Billboard : MonoBehaviour
{
	public Camera m_Camera;

	private Transform m_pTransform;

	private Transform m_pCamTransform;

	public void Start()
	{
		if ((Object)(object)m_Camera == (Object)null)
		{
			SetCamera(GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>());
		}
		m_pTransform = ((Component)this).transform;
	}

	public void SetCamera(Camera C)
	{
		m_Camera = C;
		m_pCamTransform = ((Component)C).transform;
	}

	public void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		m_pTransform.LookAt(m_pTransform.position - m_pCamTransform.rotation * Vector3.back, m_pCamTransform.rotation * Vector3.up);
	}
}
