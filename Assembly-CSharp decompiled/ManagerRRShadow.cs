using UnityEngine;

public class ManagerRRShadow : MonoBehaviour
{
	private MeshRenderer[] m_meshrenderer;

	private void Awake()
	{
		m_meshrenderer = ((Component)this).GetComponentsInChildren<MeshRenderer>();
		MeshRenderer[] meshrenderer = m_meshrenderer;
		for (int i = 0; i < meshrenderer.Length; i++)
		{
			((Renderer)meshrenderer[i]).receiveShadows = false;
		}
	}
}
