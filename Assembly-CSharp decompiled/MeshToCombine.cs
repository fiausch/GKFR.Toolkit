using UnityEngine;

public class MeshToCombine : MonoBehaviour
{
	[SerializeField]
	private bool m_addMeshCollider;

	[SerializeField]
	private bool m_castShadow = true;

	[SerializeField]
	private bool m_generateSecondaryUVSet;

	[SerializeField]
	private bool m_keepLayer = true;

	[SerializeField]
	private float m_maxDistance = -1f;

	[SerializeField]
	private bool m_receiveShadow = true;

	public bool AddMeshCollider => m_addMeshCollider;

	public bool CastShadow => m_castShadow;

	public bool GenerateSecondaryUVSet => m_generateSecondaryUVSet;

	public bool KeepLayer => m_keepLayer;

	public float MaxDistance => m_maxDistance;

	public bool ReceiveShadow => m_receiveShadow;
}
