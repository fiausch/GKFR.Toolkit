using System;
using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

[ExecuteInEditMode]
public class WaterReflection : MonoBehaviour
{
	public enum eReflectionsRenderMode
	{
		OnlyOnce,
		RealTime
	}

	public eReflectionsRenderMode RenderMode = eReflectionsRenderMode.RealTime;

	public Material Material;

	public LayerMask reflectionMask;

	public bool reflectSkybox;

	public Color clearColor = Color.grey;

	public string reflectionSampler = "_ReflectionTex";

	public float clipPlaneOffset = 0.07f;

	public bool edgeBlend = true;

	private bool mReflectionsDirty = true;

	private Vector3 mOldPos;

	private Camera mReflectionCamera;

	public void Update()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Material == (Object)null)
		{
			return;
		}
		Material.shader.maximumLOD = 501;
		if (!SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)1))
		{
			edgeBlend = false;
		}
		Shader.EnableKeyword("WATER_REFLECTIVE");
		Shader.DisableKeyword("WATER_SIMPLE");
		if (edgeBlend)
		{
			Shader.EnableKeyword("WATER_EDGEBLEND_ON");
			Shader.DisableKeyword("WATER_EDGEBLEND_OFF");
			if (Object.op_Implicit((Object)(object)Camera.main))
			{
				Camera main = Camera.main;
				main.depthTextureMode = (DepthTextureMode)(main.depthTextureMode | 1);
			}
		}
		else
		{
			Shader.EnableKeyword("WATER_EDGEBLEND_OFF");
			Shader.DisableKeyword("WATER_EDGEBLEND_ON");
		}
		if (Object.op_Implicit((Object)(object)mReflectionCamera) && Object.op_Implicit((Object)(object)Material))
		{
			Material.SetTexture(reflectionSampler, (Texture)(object)mReflectionCamera.targetTexture);
		}
	}

	public void OnWillRenderObject()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		if (!Object.op_Implicit((Object)(object)mReflectionCamera))
		{
			string text = ((Object)((Component)this).gameObject).name + "ReflectionCamera";
			GameObject val = GameObject.Find(text);
			if (!Object.op_Implicit((Object)(object)val))
			{
				val = new GameObject(text, new Type[1] { typeof(Camera) });
			}
			if (!Object.op_Implicit((Object)(object)val.GetComponent(typeof(Camera))))
			{
				val.AddComponent(typeof(Camera));
			}
			mReflectionCamera = val.GetComponent<Camera>();
			mReflectionCamera.backgroundColor = clearColor;
			mReflectionCamera.clearFlags = (CameraClearFlags)(reflectSkybox ? 1 : 2);
			mReflectionCamera.cullingMask = LayerMask.op_Implicit(reflectionMask) & ~(1 << LayerMask.NameToLayer("Water"));
			mReflectionCamera.backgroundColor = Color.black;
			((Behaviour)mReflectionCamera).enabled = false;
			if (!Object.op_Implicit((Object)(object)mReflectionCamera.targetTexture))
			{
				mReflectionCamera.targetTexture = new RenderTexture(Mathf.FloorToInt((float)Camera.current.pixelWidth * 0.5f), Mathf.FloorToInt((float)Camera.current.pixelHeight * 0.5f), 24);
				((Object)mReflectionCamera.targetTexture).hideFlags = (HideFlags)52;
			}
		}
		if (RenderMode == eReflectionsRenderMode.RealTime)
		{
			mReflectionsDirty = true;
		}
		if (mReflectionsDirty)
		{
			SetupReflectionCamera();
			RenderReflections();
		}
	}

	private void SetupReflectionCamera()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)mReflectionCamera) && (!Object.op_Implicit((Object)(object)Material) || Material.HasProperty(reflectionSampler)))
		{
			mReflectionCamera.cullingMask = LayerMask.op_Implicit(reflectionMask) & ~(1 << LayerMask.NameToLayer("Water"));
			mReflectionCamera.depthTextureMode = (DepthTextureMode)0;
			mReflectionCamera.backgroundColor = Color.black;
			mReflectionCamera.clearFlags = (CameraClearFlags)2;
			mReflectionCamera.renderingPath = (RenderingPath)1;
			mReflectionCamera.backgroundColor = clearColor;
			mReflectionCamera.clearFlags = (CameraClearFlags)(reflectSkybox ? 1 : 2);
			Vector3 position = ((Component)this).transform.position;
			Vector3 up = ((Component)this).transform.up;
			float num = 0f - Vector3.Dot(up, position) - clipPlaneOffset;
			Matrix4x4 val = CalculateReflectionMatrix(new Vector4(up.x, up.y, up.z, num));
			mReflectionCamera.worldToCameraMatrix = Camera.current.worldToCameraMatrix * val;
			Matrix4x4 worldToCameraMatrix = mReflectionCamera.worldToCameraMatrix;
			Vector3 val2 = worldToCameraMatrix.MultiplyPoint(position + up * clipPlaneOffset);
			worldToCameraMatrix = mReflectionCamera.worldToCameraMatrix;
			Vector3 val3 = worldToCameraMatrix.MultiplyVector(up);
			Vector3 normalized = val3.normalized;
			Vector4 val4 = new Vector4(normalized.x, normalized.y, normalized.z, 0f - Vector3.Dot(val2, normalized));
			Matrix4x4 projectionMatrix = Camera.current.projectionMatrix;
			Vector4 val5 = projectionMatrix.inverse * new Vector4((float)Math.Sign(val4.x), (float)Math.Sign(val4.y), 1f, 1f);
			Vector4 val6 = val4 * (2f / Vector4.Dot(val4, val5));
			projectionMatrix[2] = val6.x - projectionMatrix[3];
			projectionMatrix[6] = val6.y - projectionMatrix[7];
			projectionMatrix[10] = val6.z - projectionMatrix[11];
			projectionMatrix[14] = val6.w - projectionMatrix[15];
			mReflectionCamera.projectionMatrix = projectionMatrix;
			mOldPos = ((Component)Camera.current).transform.position;
			((Component)mReflectionCamera).transform.position = val.MultiplyPoint(mOldPos);
			Vector3 eulerAngles = ((Component)Camera.current).transform.eulerAngles;
			((Component)mReflectionCamera).transform.eulerAngles = new Vector3(0f - eulerAngles.x, eulerAngles.y, eulerAngles.z);
		}
	}

	private void RenderReflections()
	{
		if (Object.op_Implicit((Object)(object)mReflectionCamera) && (!Object.op_Implicit((Object)(object)Material) || Material.HasProperty(reflectionSampler)))
		{
			GL.invertCulling = true;
			mReflectionCamera.Render();
			GL.invertCulling = false;
			mReflectionsDirty = false;
		}
	}

	private static Matrix4x4 CalculateReflectionMatrix(Vector4 plane)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		Matrix4x4 zero = Matrix4x4.zero;
		zero.m00 = 1f - 2f * plane[0] * plane[0];
		zero.m01 = -2f * plane[0] * plane[1];
		zero.m02 = -2f * plane[0] * plane[2];
		zero.m03 = -2f * plane[3] * plane[0];
		zero.m10 = -2f * plane[1] * plane[0];
		zero.m11 = 1f - 2f * plane[1] * plane[1];
		zero.m12 = -2f * plane[1] * plane[2];
		zero.m13 = -2f * plane[3] * plane[1];
		zero.m20 = -2f * plane[2] * plane[0];
		zero.m21 = -2f * plane[2] * plane[1];
		zero.m22 = 1f - 2f * plane[2] * plane[2];
		zero.m23 = -2f * plane[3] * plane[2];
		zero.m30 = 0f;
		zero.m31 = 0f;
		zero.m32 = 0f;
		zero.m33 = 1f;
		return zero;
	}

	public WaterReflection()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
	}
}
