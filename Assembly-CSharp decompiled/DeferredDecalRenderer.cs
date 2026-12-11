using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class DeferredDecalRenderer : MonoBehaviour
{
	public Mesh m_CubeMesh;

	private Dictionary<Camera, CommandBuffer> m_Cameras = new Dictionary<Camera, CommandBuffer>();

	public void OnDisable()
	{
		foreach (KeyValuePair<Camera, CommandBuffer> camera in m_Cameras)
		{
			if (Object.op_Implicit((Object)(object)camera.Key))
			{
				camera.Key.RemoveCommandBuffer((CameraEvent)6, camera.Value);
			}
		}
	}

	public void OnEnable()
	{
		foreach (KeyValuePair<Camera, CommandBuffer> camera in m_Cameras)
		{
			if (Object.op_Implicit((Object)(object)camera.Key))
			{
				camera.Key.RemoveCommandBuffer((CameraEvent)6, camera.Value);
				camera.Key.AddCommandBuffer((CameraEvent)6, camera.Value);
			}
		}
	}

	public void OnWillRenderObject()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		if (!((Component)this).gameObject.activeInHierarchy || !((Behaviour)this).enabled)
		{
			OnDisable();
			return;
		}
		Camera current = Camera.current;
		if (!Object.op_Implicit((Object)(object)current))
		{
			return;
		}
		CommandBuffer val = null;
		if (m_Cameras.ContainsKey(current))
		{
			val = m_Cameras[current];
			val.Clear();
		}
		else
		{
			val = new CommandBuffer();
			val.name = "Deferred decals";
			m_Cameras[current] = val;
			current.AddCommandBuffer((CameraEvent)6, val);
		}
		DeferredDecalSystem instance = DeferredDecalSystem.instance;
		int num = Shader.PropertyToID("_NormalsCopy");
		val.GetTemporaryRT(num, -1, -1);
		val.Blit(RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)12), RenderTargetIdentifier.op_Implicit(num));
		val.SetRenderTarget(RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)10), RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)2));
		foreach (Decal item in instance.m_DecalsDiffuse)
		{
			val.DrawMesh(m_CubeMesh, ((Component)item).transform.localToWorldMatrix, item.m_Material);
		}
		val.SetRenderTarget(RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)12), RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)2));
		foreach (Decal decalsNormal in instance.m_DecalsNormals)
		{
			val.DrawMesh(m_CubeMesh, ((Component)decalsNormal).transform.localToWorldMatrix, decalsNormal.m_Material);
		}
		RenderTargetIdentifier[] array = new RenderTargetIdentifier[2]
		{
			RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)10),
			RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)12)
		};
		val.SetRenderTarget(array, RenderTargetIdentifier.op_Implicit((BuiltinRenderTextureType)2));
		foreach (Decal item2 in instance.m_DecalsBoth)
		{
			val.DrawMesh(m_CubeMesh, ((Component)item2).transform.localToWorldMatrix, item2.m_Material);
		}
		val.ReleaseTemporaryRT(num);
	}
}
