using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

[ExecuteInEditMode]
public class SceneCamera : MonoBehaviour
{
	[SerializeField]
	public Vector3 Position = Vector3.zero;

	[SerializeField]
	public Vector3 Forward = Vector3.forward;

	[SerializeField]
	public float ShadowDistance = 50f;

	[SerializeField]
	public int CaptureFrameRate = 60;

	[SerializeField]
	public bool CaptureEnabled;

	[SerializeField]
	public int CaptureFileNameStartFrameIdx;

	[SerializeField]
	public int CaptureMaxFrames = int.MaxValue;

	[SerializeField]
	public string Folder;

	public static void TeleportSceneCamera(Vector3 cam_position, Vector3 cam_forward)
	{
	}

	private void OnEnable()
	{
		QualitySettings.shadowDistance = ShadowDistance;
	}

	private void Start()
	{
	}

	private void Update()
	{
		_ = ShadowDistance;
		_ = QualitySettings.shadowDistance;
		QualitySettings.shadowDistance = ShadowDistance;
	}

	public SceneCamera()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
