using System.Collections.Generic;
using UnityEngine;

public class Smear : MonoBehaviour
{
	private Queue<Vector3> m_recentPositions = new Queue<Vector3>();

	public int FramesBufferSize;

	public Renderer Renderer;

	private Material m_instancedMaterial;

	private Material InstancedMaterial
	{
		get
		{
			return m_instancedMaterial;
		}
		set
		{
			m_instancedMaterial = value;
		}
	}

	private void Start()
	{
		InstancedMaterial = Renderer.material;
	}

	private void LateUpdate()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (m_recentPositions.Count > FramesBufferSize)
		{
			InstancedMaterial.SetVector("_PrevPosition", Vector4.op_Implicit(m_recentPositions.Dequeue()));
		}
		InstancedMaterial.SetVector("_Position", Vector4.op_Implicit(((Component)this).transform.position));
		m_recentPositions.Enqueue(((Component)this).transform.position);
	}
}
