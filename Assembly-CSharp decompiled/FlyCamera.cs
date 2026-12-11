using UnityEngine;

public class FlyCamera : MonoBehaviour
{
	private Vector3 _angles;

	public float speed = 1f;

	public float fastSpeed = 2f;

	public float mouseSpeed = 4f;

	private void OnEnable()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		_angles = ((Component)this).transform.eulerAngles;
		Cursor.lockState = (CursorLockMode)1;
	}

	private void OnDisable()
	{
		Cursor.lockState = (CursorLockMode)0;
	}

	private void Update()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		_angles.x -= Input.GetAxis("Mouse Y") * mouseSpeed;
		_angles.y += Input.GetAxis("Mouse X") * mouseSpeed;
		((Component)this).transform.eulerAngles = _angles;
		float num = (Input.GetKey((KeyCode)304) ? fastSpeed : speed);
		Transform transform = ((Component)this).transform;
		transform.position += Input.GetAxis("Horizontal") * num * ((Component)this).transform.right + Input.GetAxis("Vertical") * num * ((Component)this).transform.forward;
	}
}
