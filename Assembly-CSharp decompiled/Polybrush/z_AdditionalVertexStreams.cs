using UnityEngine;

namespace Polybrush;

[ExecuteInEditMode]
public class z_AdditionalVertexStreams : MonoBehaviour
{
	public Mesh m_AdditionalVertexStreamMesh;

	private MeshRenderer _meshRenderer;

	private MeshRenderer meshRenderer
	{
		get
		{
			if ((Object)(object)_meshRenderer == (Object)null)
			{
				_meshRenderer = ((Component)this).gameObject.GetComponent<MeshRenderer>();
			}
			return _meshRenderer;
		}
	}

	private void Start()
	{
		SetAdditionalVertexStreamsMesh(m_AdditionalVertexStreamMesh);
	}

	public void SetAdditionalVertexStreamsMesh(Mesh mesh)
	{
		m_AdditionalVertexStreamMesh = mesh;
		meshRenderer.additionalVertexStreams = mesh;
	}
}
