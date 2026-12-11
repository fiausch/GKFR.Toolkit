using UnityEngine;

public class ManageRenderSettings : MonoBehaviour
{
	public float fogDensite = 0.1f;

	public Color ambientLight = new Color(0.2f, 0.3f, 0.4f, 0.5f);

	public Color fogColor = new Color(0.2f, 0.3f, 0.4f, 0.5f);

	public float FStartDistance = 1f;

	public float FEndDistance = 100f;

	public void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		RenderSettings.fog = true;
		RenderSettings.fogMode = (FogMode)1;
		RenderSettings.fogColor = fogColor;
		RenderSettings.fogDensity = fogDensite;
		RenderSettings.ambientLight = ambientLight;
		RenderSettings.fogStartDistance = FStartDistance;
		RenderSettings.fogEndDistance = FEndDistance;
	}

	public ManageRenderSettings()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
	}
}
