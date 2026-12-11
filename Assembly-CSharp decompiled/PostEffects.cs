using Aube;
using UnityEngine;

public class PostEffects : MonoBehaviour
{
	public static Material CheckShaderAndCreateMaterial(Shader s, Material m2Create)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		if (Object.op_Implicit((Object)(object)m2Create) && (Object)(object)m2Create.shader == (Object)(object)s)
		{
			return m2Create;
		}
		if (!Object.op_Implicit((Object)(object)s))
		{
			Log.Warning("PostEffects: missing shader for " + ((object)m2Create).ToString());
			return null;
		}
		if (!s.isSupported)
		{
			Log.Warning("The shader " + ((object)s).ToString() + " is not supported");
			return null;
		}
		m2Create = new Material(s);
		((Object)m2Create).hideFlags = (HideFlags)52;
		return m2Create;
	}

	public static bool CheckSupport(bool needDepth)
	{
		if (!SystemInfo.supportsImageEffects)
		{
			return false;
		}
		if (needDepth && !SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)1))
		{
			return false;
		}
		return true;
	}
}
