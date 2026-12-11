using UnityEngine;
using UnityEngine.Rendering;

public class LightmapFixHelper : MonoBehaviour
{
	public bool m_CastShadow = true;

	public GameObject[] m_CopyObject;

	public Transform m_MovePosToCalc;

	public bool m_ReceiveShadow = true;

	public bool m_SetStatic = true;

	private GameObject[] m_CopiedObject;

	private ShadowCastingMode[] m_StartCastShadowMode;

	private Vector3 m_StartPos;

	private bool[] m_StartReceiveShadow;

	private Renderer[] m_StartRenderers;

	private bool m_StartStatic;

	[ContextMenu("OnPostLighting")]
	public void OnPostLighting()
	{
	}

	[ContextMenu("OnPreLighting")]
	public void OnPreLighting()
	{
	}
}
