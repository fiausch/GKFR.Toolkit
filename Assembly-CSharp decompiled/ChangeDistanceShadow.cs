using UnityEngine;

public class ChangeDistanceShadow : MonoBehaviour
{
	public float m_ShadowDistance = 50f;

	private float m_CurrentShadowDistance;

	private void OnEnable()
	{
		m_CurrentShadowDistance = QualitySettings.shadowDistance;
		QualitySettings.shadowDistance = m_ShadowDistance;
	}

	private void OnDisable()
	{
		QualitySettings.shadowDistance = m_CurrentShadowDistance;
	}
}
