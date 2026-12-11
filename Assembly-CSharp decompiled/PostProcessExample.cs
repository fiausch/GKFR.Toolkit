using UnityEngine;

[ExecuteInEditMode]
public class PostProcessExample : MonoBehaviour
{
	public Material PostProcessMat;

	private void Awake()
	{
		if ((Object)(object)PostProcessMat == (Object)null)
		{
			((Behaviour)this).enabled = false;
		}
		else
		{
			PostProcessMat.mainTexture = PostProcessMat.mainTexture;
		}
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Graphics.Blit((Texture)(object)src, dest, PostProcessMat);
	}
}
