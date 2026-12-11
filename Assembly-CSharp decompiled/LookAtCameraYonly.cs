using UnityEngine;

public class LookAtCameraYonly : MonoBehaviour
{
	private void OnWillRenderObject()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Quaternion val = new Quaternion(0f, 1f, 0f, 0f);
		((Component)this).transform.rotation = ((Component)Camera.current).transform.rotation * val;
	}
}
