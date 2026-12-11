using UnityEngine;

public class Rotate : MonoBehaviour
{
	public float vitesse = 1f;

	public bool _x = true;

	public bool _y;

	public bool _z;

	public Transform m_oTransform;

	[SerializeField]
	private bool m_randomizeStart;

	public void Awake()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		m_oTransform = ((Component)this).gameObject.transform;
		if (m_randomizeStart)
		{
			Vector3 val = new Vector3(_x ? 1f : 0f, _y ? 1f : 0f, _z ? 1f : 0f);
			val *= Random.Range(0f, 360f);
			m_oTransform.localEulerAngles = val;
		}
	}

	public void Update()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(_x ? 1f : 0f, _y ? 1f : 0f, _z ? 1f : 0f);
		m_oTransform.Rotate(val * Time.deltaTime * vitesse);
	}
}
