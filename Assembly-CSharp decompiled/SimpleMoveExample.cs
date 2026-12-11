using UnityEngine;

public class SimpleMoveExample : MonoBehaviour
{
	private Vector3 m_previous;

	private Vector3 m_target;

	private Vector3 m_originalPosition;

	public Vector3 BoundingVolume = new Vector3(3f, 1f, 3f);

	public float Speed = 10f;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		m_originalPosition = ((Component)this).transform.position;
		m_previous = ((Component)this).transform.position;
		m_target = ((Component)this).transform.position;
	}

	private void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = Vector3.Slerp(m_previous, m_target, Time.deltaTime * Speed);
		m_previous = ((Component)this).transform.position;
		if (Vector3.Distance(m_target, ((Component)this).transform.position) < 0.1f)
		{
			m_target = ((Component)this).transform.position + Random.onUnitSphere * Random.Range(0.7f, 4f);
			m_target.Set(Mathf.Clamp(m_target.x, m_originalPosition.x - BoundingVolume.x, m_originalPosition.x + BoundingVolume.x), Mathf.Clamp(m_target.y, m_originalPosition.y - BoundingVolume.y, m_originalPosition.y + BoundingVolume.y), Mathf.Clamp(m_target.z, m_originalPosition.z - BoundingVolume.z, m_originalPosition.z + BoundingVolume.z));
		}
	}

	public SimpleMoveExample()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
	}
}
