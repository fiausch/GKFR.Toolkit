using UnityEngine;

namespace TFHC_ForceShield_Shader_Sample;

public class ForceShieldImpactDetection : MonoBehaviour
{
	private float hitTime;

	private Material mat;

	private void Start()
	{
		mat = ((Component)this).GetComponent<Renderer>().material;
	}

	private void Update()
	{
		if (hitTime > 0f)
		{
			hitTime -= Time.deltaTime * 1000f;
			if (hitTime < 0f)
			{
				hitTime = 0f;
			}
			mat.SetFloat("_HitTime", hitTime);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ContactPoint[] contacts = collision.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			ContactPoint val = contacts[i];
			mat.SetVector("_HitPosition", Vector4.op_Implicit(((Component)this).transform.InverseTransformPoint(val.point)));
			hitTime = 500f;
			mat.SetFloat("_HitTime", hitTime);
		}
	}
}
