using Aube;
using Cinemachine;
using UnityEngine;

public class CamStateFollow : CamState
{
	[SerializeField]
	[Tooltip("Record kart movement for the last X [seconds]. Used to calculate the average speed, turn angle and direction. These parameters are used to the camera settings.")]
	[Range(0.15f, 2.5f)]
	private float m_recordDuration = 0.5f;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_percentageFovIncreaseSplitDuo = 0.15f;

	[Header("Camera's roll")]
	[SerializeField]
	[Tooltip("Invert the camera's roll angle. From left to right and right to left.")]
	private bool m_invertRollAngle;

	[SerializeField]
	[Tooltip("Max camera's roll in [degrees]. Reached when the kart has a Turn Angle greater or equal to Max Turn Angle.")]
	[Range(0f, 30f)]
	private float m_maxRollAngle;

	[SerializeField]
	[Tooltip("Damping duration in [seconds] from 0° to Max Roll Angle (and vice versa).")]
	private Math.SmoothDampAngle m_rollAngleDamp = new Math.SmoothDampAngle(0.4f);

	[SerializeField]
	[Tooltip("Minimum kart's turn angle in [degrees]. Any turn angle lower or equal to this value will give roll angle to 0.")]
	[Range(0f, 90f)]
	private float m_minTurnAngle;

	[SerializeField]
	[Tooltip("Maximum kart's turn angle in [degrees]. Any turn angle greater or equal to this value will give roll angle equal to Max Roll Angle.")]
	[Range(0f, 90f)]
	private float m_maxTurnAngle = 30f;

	[SerializeField]
	private float m_minVerticalSpeedForFall = -1f;

	[Header("Cinemachine cameras")]
	[SerializeField]
	[Tooltip("Virtual camera used to blend between Idle Cam and Max Speed Cam")]
	private CinemachineMixingCamera m_mixingCam;

	[SerializeField]
	[Tooltip("Virtual camera for an idle target.")]
	private CinemachineVirtualCamera m_idleCam;

	[SerializeField]
	[Tooltip("Virtual camera for a target at maximum speed (not counting boost).")]
	private CinemachineVirtualCamera m_maxSpeedCam;

	[SerializeField]
	[Tooltip("Virtual camera for a target using a boost or a super boost.")]
	private CinemachineVirtualCamera m_boostCam;

	[SerializeField]
	[Tooltip("Virtual camera for a target falling down.")]
	private CinemachineVirtualCamera m_fallCamera;

	[SerializeField]
	[Tooltip("Damping duration in [seconds] from Idle Cam to Max Speed Cam (and vice versa).")]
	private Math.SmoothDamp m_idleToMaxspeedDamp = new Math.SmoothDamp(0.1f);

	private MovementRecorder m_moveRecorder;

	private Kart m_kart;

	private float m_maxSpeed;

	private bool m_boosting;

	private float m_idleFov;

	private float m_maxSpeedFov;

	private float m_boostFov;

	private float m_fallFov;

	public override ECamState state => ECamState.Follow;

	public override ICinemachineCamera Camera => (ICinemachineCamera)(object)m_mixingCam;

	public override void Init(Transform target)
	{
		base.Init(target);
		m_Target = target;
		m_moveRecorder = new MovementRecorder(target, m_recordDuration);
		m_kart = ((Component)target).GetComponentInChildren<Kart>();
		m_maxSpeed = m_kart.GetMaxSpeed();
		for (int i = 0; i < m_mixingCam.ChildCameras.Length; i++)
		{
			m_mixingCam.ChildCameras[i].Follow = m_Target;
			m_mixingCam.ChildCameras[i].LookAt = m_Target;
		}
		((CinemachineVirtualCameraBase)m_boostCam).Follow = m_Target;
		((CinemachineVirtualCameraBase)m_boostCam).LookAt = m_Target;
		((CinemachineVirtualCameraBase)m_fallCamera).Follow = m_Target;
		((CinemachineVirtualCameraBase)m_fallCamera).LookAt = m_Target;
		m_idleFov = m_idleCam.m_Lens.FieldOfView;
		m_maxSpeedFov = m_maxSpeedCam.m_Lens.FieldOfView;
		m_boostFov = m_boostCam.m_Lens.FieldOfView;
		m_fallFov = m_fallCamera.m_Lens.FieldOfView;
	}

	public override void Enter(Transform _Transform, Transform _Target)
	{
		base.Enter(_Transform, _Target);
		((Component)m_mixingCam).gameObject.SetActive(true);
		((CinemachineVirtualCameraBase)m_mixingCam).Priority = 0;
		((Component)m_boostCam).gameObject.SetActive(false);
		((CinemachineVirtualCameraBase)m_boostCam).Priority = 10;
		((Component)m_fallCamera).gameObject.SetActive(false);
		((CinemachineVirtualCameraBase)m_fallCamera).Priority = 20;
	}

	public override ECamState Manage(float dt)
	{
		return state;
	}

	public void ResetMovementRecord()
	{
		m_moveRecorder.Reset();
	}

	private void FixedUpdate()
	{
		if (m_moveRecorder != null)
		{
			m_moveRecorder.Update(m_recordDuration);
			UpdateSplitDuoFov();
			UpdateKartBoosting();
			UpdateMixingWeights();
			UpdateRollAngle();
			bool active = !m_kart.IsOnGround() && m_moveRecorder.VerticalSpeed < m_minVerticalSpeedForFall && !m_kart.IsRespawning;
			((Component)m_fallCamera).gameObject.SetActive(active);
		}
	}

	private void UpdateSplitDuoFov()
	{
		float num = ((Singleton<GameConfigurator>.Instance.NbLocalPlayers == 2) ? (1f + m_percentageFovIncreaseSplitDuo) : 1f);
		m_idleCam.m_Lens.FieldOfView = m_idleFov * num;
		m_maxSpeedCam.m_Lens.FieldOfView = m_maxSpeedFov * num;
		m_boostCam.m_Lens.FieldOfView = m_boostFov * num;
		m_fallCamera.m_Lens.FieldOfView = m_fallFov * num;
	}

	private void UpdateMixingWeights()
	{
		float weight = m_mixingCam.GetWeight((CinemachineVirtualCameraBase)(object)m_maxSpeedCam);
		float num = m_idleToMaxspeedDamp.Compute(weight, m_moveRecorder.CurrentSpeed / m_maxSpeed, Time.deltaTime);
		num = Mathf.Clamp01(num);
		m_mixingCam.SetWeight((CinemachineVirtualCameraBase)(object)m_idleCam, 1f - num);
		m_mixingCam.SetWeight((CinemachineVirtualCameraBase)(object)m_maxSpeedCam, num);
	}

	private void UpdateRollAngle()
	{
		float num = Mathf.Clamp01((Mathf.Abs(m_moveRecorder.CurrentAngle) - m_minTurnAngle) / m_maxTurnAngle) * Mathf.Sign(m_moveRecorder.CurrentAngle);
		float num2 = (m_invertRollAngle ? m_maxRollAngle : (0f - m_maxRollAngle));
		float target = num * (0f - num2);
		float dutch = m_rollAngleDamp.Compute(m_idleCam.m_Lens.Dutch, target, Time.deltaTime);
		m_idleCam.m_Lens.Dutch = dutch;
		m_maxSpeedCam.m_Lens.Dutch = dutch;
	}

	private void UpdateKartBoosting()
	{
		if (m_kart.IsBoosting() && !m_boosting)
		{
			m_boosting = true;
			((Component)m_boostCam).gameObject.SetActive(true);
		}
		else if (!m_kart.IsBoosting() && m_boosting)
		{
			m_boosting = false;
			((Component)m_boostCam).gameObject.SetActive(false);
		}
	}
}
