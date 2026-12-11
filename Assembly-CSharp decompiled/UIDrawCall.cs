using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class UIDrawCall : MonoBehaviour
{
	public enum Clipping
	{
		None,
		HardClip,
		AlphaClip,
		SoftClip
	}

	private Transform mTrans;

	private Material mSharedMat;

	private Mesh mMesh0;

	private Mesh mMesh1;

	private MeshFilter mFilter;

	private MeshRenderer mRen;

	private Clipping mClipping;

	private Vector4 mClipRange;

	private Vector2 mClipSoft;

	private Material mMat;

	private Material mDepthMat;

	private int[] mIndices;

	private bool mUseDepth;

	private bool mReset = true;

	private bool mEven = true;

	private int mDepth;

	public bool depthPass
	{
		get
		{
			return mUseDepth;
		}
		set
		{
			if (mUseDepth != value)
			{
				mUseDepth = value;
				mReset = true;
			}
		}
	}

	public int depth
	{
		get
		{
			return mDepth;
		}
		set
		{
			if (mDepth != value)
			{
				mDepth = value;
				if ((Object)(object)mMat != (Object)null && (Object)(object)mSharedMat != (Object)null)
				{
					mMat.renderQueue = mSharedMat.renderQueue + value;
				}
			}
		}
	}

	public Transform cachedTransform
	{
		get
		{
			if ((Object)(object)mTrans == (Object)null)
			{
				mTrans = ((Component)this).transform;
			}
			return mTrans;
		}
	}

	public Material material
	{
		get
		{
			return mSharedMat;
		}
		set
		{
			mSharedMat = value;
		}
	}

	public Texture mainTexture
	{
		get
		{
			return mMat.mainTexture;
		}
		set
		{
			mMat.mainTexture = value;
		}
	}

	public int triangles
	{
		get
		{
			Mesh val = (mEven ? mMesh0 : mMesh1);
			if (!((Object)(object)val != (Object)null))
			{
				return 0;
			}
			return val.vertexCount >> 1;
		}
	}

	public bool isClipped => mClipping != Clipping.None;

	public Clipping clipping
	{
		get
		{
			return mClipping;
		}
		set
		{
			if (mClipping != value)
			{
				mClipping = value;
				mReset = true;
			}
		}
	}

	public Vector4 clipRange
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mClipRange;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			mClipRange = value;
		}
	}

	public Vector2 clipSoftness
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return mClipSoft;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			mClipSoft = value;
		}
	}

	private Mesh GetMesh(ref bool rebuildIndices, int vertexCount)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		mEven = !mEven;
		if (mEven)
		{
			if ((Object)(object)mMesh0 == (Object)null)
			{
				mMesh0 = new Mesh();
				((Object)mMesh0).hideFlags = (HideFlags)52;
				((Object)mMesh0).name = "Mesh0 for " + ((Object)mSharedMat).name;
				mMesh0.MarkDynamic();
				rebuildIndices = true;
			}
			else if (rebuildIndices || mMesh0.vertexCount != vertexCount)
			{
				rebuildIndices = true;
				mMesh0.Clear();
			}
			return mMesh0;
		}
		if ((Object)(object)mMesh1 == (Object)null)
		{
			mMesh1 = new Mesh();
			((Object)mMesh1).hideFlags = (HideFlags)52;
			((Object)mMesh1).name = "Mesh1 for " + ((Object)mSharedMat).name;
			mMesh1.MarkDynamic();
			rebuildIndices = true;
		}
		else if (rebuildIndices || mMesh1.vertexCount != vertexCount)
		{
			rebuildIndices = true;
			mMesh1.Clear();
		}
		return mMesh1;
	}

	private void UpdateMaterials()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		bool flag = mClipping != Clipping.None;
		if ((Object)(object)mMat == (Object)null)
		{
			mMat = new Material(mSharedMat);
			((Object)mMat).hideFlags = (HideFlags)52;
			mMat.CopyPropertiesFromMaterial(mSharedMat);
			mMat.renderQueue = mSharedMat.renderQueue + mDepth;
		}
		if (flag && mClipping != Clipping.None)
		{
			Shader val = null;
			string name = ((Object)mSharedMat.shader).name;
			name = name.Replace(" (AlphaClip)", "");
			name = name.Replace(" (SoftClip)", "");
			if (mClipping == Clipping.HardClip || mClipping == Clipping.AlphaClip)
			{
				val = Shader.Find(name + " (AlphaClip)");
			}
			else if (mClipping == Clipping.SoftClip)
			{
				val = Shader.Find(name + " (SoftClip)");
			}
			if ((Object)(object)val != (Object)null)
			{
				mMat.shader = val;
			}
			else
			{
				mClipping = Clipping.None;
				Debug.LogError((object)(name + " doesn't have a clipped shader version for " + mClipping));
			}
		}
		if (mUseDepth)
		{
			if ((Object)(object)mDepthMat == (Object)null)
			{
				Shader val2 = Shader.Find("Unlit/Depth Cutout");
				mDepthMat = new Material(val2);
				((Object)mDepthMat).hideFlags = (HideFlags)52;
			}
			mDepthMat.mainTexture = mSharedMat.mainTexture;
		}
		else if ((Object)(object)mDepthMat != (Object)null)
		{
			NGUITools.Destroy((Object)(object)mDepthMat);
			mDepthMat = null;
		}
		if ((Object)(object)mDepthMat != (Object)null)
		{
			if (((Renderer)mRen).sharedMaterials == null || ((Renderer)mRen).sharedMaterials.Length != 2 || !((Object)(object)((Renderer)mRen).sharedMaterials[1] == (Object)(object)mMat))
			{
				((Renderer)mRen).sharedMaterials = new Material[2] { mDepthMat, mMat };
			}
		}
		else if ((Object)(object)((Renderer)mRen).sharedMaterial != (Object)(object)mMat)
		{
			((Renderer)mRen).sharedMaterials = new Material[1] { mMat };
		}
	}

	public void Set(BetterList<Vector3> verts, BetterList<Vector3> norms, BetterList<Vector4> tans, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		int size = verts.size;
		if (size > 0 && size == uvs.size && size == cols.size && size % 4 == 0)
		{
			if ((Object)(object)mFilter == (Object)null)
			{
				mFilter = ((Component)this).gameObject.GetComponent<MeshFilter>();
			}
			if ((Object)(object)mFilter == (Object)null)
			{
				mFilter = ((Component)this).gameObject.AddComponent<MeshFilter>();
			}
			if ((Object)(object)mRen == (Object)null)
			{
				mRen = ((Component)this).gameObject.GetComponent<MeshRenderer>();
			}
			if ((Object)(object)mRen == (Object)null)
			{
				mRen = ((Component)this).gameObject.AddComponent<MeshRenderer>();
				UpdateMaterials();
			}
			else if ((Object)(object)mMat != (Object)null && (Object)(object)mMat.mainTexture != (Object)(object)mSharedMat.mainTexture)
			{
				UpdateMaterials();
			}
			if (verts.size < 65000)
			{
				int num = (size >> 1) * 3;
				bool rebuildIndices = mIndices == null || mIndices.Length != num;
				if (rebuildIndices)
				{
					mIndices = new int[num];
					int num2 = 0;
					for (int i = 0; i < size; i += 4)
					{
						mIndices[num2++] = i;
						mIndices[num2++] = i + 1;
						mIndices[num2++] = i + 2;
						mIndices[num2++] = i + 2;
						mIndices[num2++] = i + 3;
						mIndices[num2++] = i;
					}
				}
				Mesh mesh = GetMesh(ref rebuildIndices, verts.size);
				mesh.vertices = verts.ToArray();
				if (norms != null)
				{
					mesh.normals = norms.ToArray();
				}
				if (tans != null)
				{
					mesh.tangents = tans.ToArray();
				}
				mesh.uv = uvs.ToArray();
				mesh.colors32 = cols.ToArray();
				if (rebuildIndices)
				{
					mesh.triangles = mIndices;
				}
				mesh.RecalculateBounds();
				mFilter.mesh = mesh;
			}
			else
			{
				if ((Object)(object)mFilter.mesh != (Object)null)
				{
					mFilter.mesh.Clear();
				}
				Debug.LogError((object)("Too many vertices on one panel: " + verts.size));
			}
		}
		else
		{
			if ((Object)(object)mFilter.mesh != (Object)null)
			{
				mFilter.mesh.Clear();
			}
			Debug.LogError((object)("UIWidgets must fill the buffer with 4 vertices per quad. Found " + size));
		}
	}

	private void OnWillRenderObject()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (mReset)
		{
			mReset = false;
			UpdateMaterials();
		}
		if ((Object)(object)mMat != (Object)null && isClipped)
		{
			mMat.mainTextureOffset = new Vector2((0f - mClipRange.x) / mClipRange.z, (0f - mClipRange.y) / mClipRange.w);
			mMat.mainTextureScale = new Vector2(1f / mClipRange.z, 1f / mClipRange.w);
			Vector2 val = new Vector2(1000f, 1000f);
			if (mClipSoft.x > 0f)
			{
				val.x = mClipRange.z / mClipSoft.x;
			}
			if (mClipSoft.y > 0f)
			{
				val.y = mClipRange.w / mClipSoft.y;
			}
			mMat.SetVector("_ClipSharpness", Vector4.op_Implicit(val));
		}
	}

	private void OnDestroy()
	{
		NGUITools.DestroyImmediate((Object)(object)mMesh0);
		NGUITools.DestroyImmediate((Object)(object)mMesh1);
		NGUITools.DestroyImmediate((Object)(object)mMat);
		NGUITools.DestroyImmediate((Object)(object)mDepthMat);
	}
}
