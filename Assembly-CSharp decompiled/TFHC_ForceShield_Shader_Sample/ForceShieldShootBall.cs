using UnityEngine;

namespace TFHC_ForceShield_Shader_Sample;

public class ForceShieldShootBall : MonoBehaviour
{
	public Rigidbody bullet;

	public Transform origshoot;

	public float speed = 1000f;

	private float distance = 10f;

	private void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (Input.GetButtonDown("Fire1"))
		{
			Vector3 val = new Vector3(Input.mousePosition.x, Input.mousePosition.y, distance);
			val = Camera.main.ScreenToWorldPoint(val);
			Rigidbody val2 = Object.Instantiate<Rigidbody>(bullet, ((Component)this).transform.position, Quaternion.identity);
			((Component)val2).transform.LookAt(val);
			val2.AddForce(((Component)val2).transform.forward * speed);
		}
	}
}
