using UnityEngine;

public class BlobShadowLod : MonoBehaviour
{
	public Projector m_pBlobShadow;

	public void Start()
	{
		if (Object.op_Implicit((Object)(object)m_pBlobShadow) && Shader.globalMaximumLOD > 500)
		{
			m_pBlobShadow.material.shader = Shader.Find("Garfield/ProjectorMultiply");
		}
	}

	public void Update()
	{
		((Behaviour)m_pBlobShadow).enabled = false;
	}

	public void OnWillRenderObject()
	{
		if (Object.op_Implicit((Object)(object)m_pBlobShadow))
		{
			((Behaviour)m_pBlobShadow).enabled = true;
		}
	}

	public void OnRenderObject()
	{
		if (Object.op_Implicit((Object)(object)m_pBlobShadow))
		{
			((Behaviour)m_pBlobShadow).enabled = false;
		}
	}
}
