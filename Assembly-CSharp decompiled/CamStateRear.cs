using Cinemachine;
using UnityEngine;

public class CamStateRear : CamState
{
	[SerializeField]
	[Tooltip("Distance between the target and the camera in Z coordinates. Positive value = behind the target.")]
	private float m_distance;

	[SerializeField]
	[Tooltip("Distance between the target and the camera in Y coordinates. Positive value = over the target.")]
	private float m_height = -0.2f;

	[Range(-20f, 20f)]
	[SerializeField]
	[Tooltip("Determine camera rotation. If angle > 0, camera looks up. If angle < 0, camera looks down (in degrees).")]
	private float m_leanAngle = -10f;

	[SerializeField]
	[Tooltip("Cinemachine camera for rear view. Normally, camera's Body should be set to 'Hard Lock to Target' and Aim to 'Same As Follow Target'.")]
	private CinemachineVirtualCamera m_camera;

	private Transform m_rearTarget;

	public override ECamState state => ECamState.Rear;

	public override ICinemachineCamera Camera => (ICinemachineCamera)(object)m_camera;

	public override void Init(Transform target)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		base.Init(target);
		m_Target = target;
		Vector3 val = Vector3.up * m_height + Vector3.back * m_distance;
		Quaternion val2 = Quaternion.Euler(0f - m_leanAngle, 180f, 0f);
		m_rearTarget = Object.Instantiate<GameObject>(new GameObject("Rear Target for Camera"), val, val2, target).transform;
		((CinemachineVirtualCameraBase)m_camera).Follow = m_rearTarget;
		((CinemachineVirtualCameraBase)m_camera).LookAt = m_rearTarget;
		((CinemachineVirtualCameraBase)m_camera).Priority = 100;
	}

	public override void Enter(Transform _Transform, Transform _Target)
	{
		base.Enter(_Transform, _Target);
		((Component)m_camera).gameObject.SetActive(true);
	}

	public override void Exit()
	{
		base.Exit();
		((Component)m_camera).gameObject.SetActive(false);
	}

	public override ECamState Manage(float dt)
	{
		return state;
	}

	private void Update()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)m_rearTarget == (Object)null))
		{
			m_rearTarget.localPosition = new Vector3(0f, m_height, 0f - m_distance);
			m_rearTarget.localRotation = Quaternion.Euler(0f - m_leanAngle, 180f, 0f);
		}
	}
}
