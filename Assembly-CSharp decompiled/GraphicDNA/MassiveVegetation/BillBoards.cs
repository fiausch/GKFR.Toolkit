using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace GraphicDNA.MassiveVegetation;

[AddComponentMenu("GraphicDNA/BillBoards")]
[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class BillBoards : MonoBehaviour, ISerializationCallbackReceiver
{
	public enum eCastShadows
	{
		Off,
		On,
		FakeProjection
	}

	public enum eTransparencyMode
	{
		Opaque,
		CutOffAlphaTest,
		CutOffAlphaToCoverage,
		BlendTransparent
	}

	public enum eDistributionType
	{
		Regular,
		TextureBased
	}

	public enum eRotationMode
	{
		RotateY_LookCameraPosition,
		RotateY_LookCameraDirection
	}

	[SerializeField]
	public eRotationMode RotationMode = eRotationMode.RotateY_LookCameraDirection;

	[SerializeField]
	public eTransparencyMode TransparencyMode = eTransparencyMode.CutOffAlphaToCoverage;

	[SerializeField]
	public bool DepthSortingEnabled = true;

	private Vector3 DepthSortingLastCamPosition = Vector3.zero;

	[SerializeField]
	public bool ReceiveShadows;

	[SerializeField]
	public Color ColorTint = Color.white;

	[SerializeField]
	public float AlphaCutoff = 0.5f;

	[SerializeField]
	public bool ReceiveLighting;

	[SerializeField]
	public float ShadowsStrength = 0.65f;

	[SerializeField]
	public float LightAmbient = 0.35f;

	[SerializeField]
	public float LightIntensity = 1f;

	[SerializeField]
	public float AmbientOcclusionAmount;

	[SerializeField]
	public eCastShadows CastShadows = eCastShadows.On;

	[SerializeField]
	public float MipMapBias;

	[SerializeField]
	public float BillboardsVerticality = 1f;

	[SerializeField]
	public float OverallScaleMultiplier = 1f;

	[SerializeField]
	public float OverallHeightMultiplier = 1f;

	[SerializeField]
	public bool DrawLabelsInEditor = true;

	[SerializeField]
	public bool DistanceCullingEnabled;

	[SerializeField]
	public float DistanceCullingMax = 999f;

	[SerializeField]
	public float DistanceCullingFade = 30f;

	[SerializeField]
	public bool mWindAnimationEnabled;

	[SerializeField]
	public bool mCheckGroundInMultiCreate = true;

	[SerializeField]
	public float mWindSpeed = 0.5f;

	[SerializeField]
	public float mWindDistortion = 3f;

	[SerializeField]
	public bool mDoubleBillboardAnimation;

	[SerializeField]
	[Tooltip("Sprite to be used as TextureAtlas. You can set this property to the main Sprite asset, or to any of its individual child sprites (sub-assets)")]
	public Sprite SpriteAtlas;

	[SerializeField]
	public Texture2D FakeShadowTexture;

	[SerializeField]
	public float FakeShadowHeight;

	[SerializeField]
	public MeshRenderer RestrictToBoundsMeshRenderer;

	[SerializeField]
	public Bounds RestrictToBounds;

	[SerializeField]
	public bool RestrictBoundsY;

	[SerializeField]
	public float RestrictBoundsYMin = float.MinValue;

	[SerializeField]
	public float RestrictBoundsYMax = float.MaxValue;

	[SerializeField]
	public Texture2D DistributionTexture;

	[SerializeField]
	public float DistributionTextureDrawHeightPercent = 0.5f;

	[SerializeField]
	public float DistributionTextureDrawAlpha = 0.5f;

	[SerializeField]
	public float DistributionTextureThreshold = 0.5f;

	[SerializeField]
	public Vector2 DistributionTextureTile = new Vector2(1f, 1f);

	[SerializeField]
	public Vector2 DistributionTextureOffset;

	[SerializeField]
	public eDistributionType DistributionType;

	[NonSerialized]
	[HideInInspector]
	public List<BillBoardUnit> Units = new List<BillBoardUnit>();

	[SerializeField]
	public float[] SerializableUnits;

	[NonSerialized]
	public Vector3[] mWorldVertices;

	[HideInInspector]
	[SerializeField]
	public SpriteInfo[] mParts = new SpriteInfo[0];

	[SerializeField]
	public float mMinBillboardSeparation = 2f;

	[SerializeField]
	public float mGenerationRandomRange = 0.2f;

	[SerializeField]
	public int PaginationUnitsPerPage = 500;

	[SerializeField]
	public LayerMask mCollisionLayerMask = LayerMask.op_Implicit(-1);

	[SerializeField]
	public Vector2 ColliderDefaultSize = new Vector2(1f, 1f);

	protected Vector3 mLastTransformPos;

	protected Quaternion mLastTransformRot;

	protected Vector3 mLastTransformScale;

	protected MeshFilter mMeshFilter;

	protected MeshRenderer mRender;

	protected Material mMaterial;

	private bool mVisible;

	[NonSerialized]
	public bool mAutoRefreshInEditor = true;

	public static GameObject EditorBillBoard;

	public static int MaxVertexCount => 65534;

	public int Count
	{
		get
		{
			if ((Object)(object)mMeshFilter == (Object)null || (Object)(object)mMeshFilter.sharedMesh == (Object)null)
			{
				return 0;
			}
			return mMeshFilter.sharedMesh.vertexCount;
		}
	}

	public float EstimatedMinSeparation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			float num = RestrictToBounds.size.x * RestrictToBounds.size.z;
			if (num > 0f)
			{
				return (float)MaxVertexCount / num;
			}
			return 0.001f;
		}
	}

	public float EstimatedNumberOfBillboardsInBoundsX
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (mMinBillboardSeparation > 0f)
			{
				return RestrictToBounds.size.x / mMinBillboardSeparation;
			}
			return 0f;
		}
	}

	public float EstimatedNumberOfBillboardsInBoundsZ
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (mMinBillboardSeparation > 0f)
			{
				return RestrictToBounds.size.z / mMinBillboardSeparation;
			}
			return 0f;
		}
	}

	public int EstimatedNumberOfBillboardsInBounds
	{
		get
		{
			double num = Mathf.Min(100000000f, EstimatedNumberOfBillboardsInBoundsX * EstimatedNumberOfBillboardsInBoundsZ);
			return Mathf.Max(1, (int)num);
		}
	}

	protected virtual void MyBeforeSerialize()
	{
		if (Units.Count > 0)
		{
			SerializableUnits = new float[Units.Count * 6];
			int num = 0;
			for (int i = 0; i < Units.Count; i++)
			{
				BillBoardUnit billBoardUnit = Units[i];
				SerializableUnits[num++] = billBoardUnit.Position.x;
				SerializableUnits[num++] = billBoardUnit.Position.y;
				SerializableUnits[num++] = billBoardUnit.Position.z;
				SerializableUnits[num++] = billBoardUnit.WorldSize.x;
				SerializableUnits[num++] = billBoardUnit.WorldSize.y;
				SerializableUnits[num++] = billBoardUnit.AtlasPartIdx;
			}
		}
		else
		{
			SerializableUnits = new float[0];
		}
	}

	protected virtual void MyAfterDeserialize()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		Units.Clear();
		if (SerializableUnits != null && SerializableUnits.Length != 0)
		{
			BillBoardUnit[] array = new BillBoardUnit[SerializableUnits.Length / 6];
			int num = 0;
			Vector3 pPosition = default;
			Vector2 pWorldSize = default;
			for (int i = 0; i < SerializableUnits.Length; i += 6)
			{
				pPosition.x = SerializableUnits[i];
				pPosition.y = SerializableUnits[i + 1];
				pPosition.z = SerializableUnits[i + 2];
				pWorldSize.x = SerializableUnits[i + 3];
				pWorldSize.y = SerializableUnits[i + 4];
				int pAtlasIdx = (int)SerializableUnits[i + 5];
				array[num] = new BillBoardUnit(pPosition, pWorldSize, pAtlasIdx);
				num++;
			}
			Units = array.ToList();
		}
	}

	public void OnBeforeSerialize()
	{
		MyBeforeSerialize();
	}

	public void OnAfterDeserialize()
	{
		MyAfterDeserialize();
	}

	public static T[] RemoveIndicesFromArray<T>(T[] array, IList<int> indices)
	{
		T[] array2 = new T[array.Length - indices.Count];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (!indices.Contains(i))
			{
				array2[num] = array[i];
				num++;
			}
		}
		return array2;
	}

	public static T[] AddItemToArray<T>(T[] array, T newItem)
	{
		T[] array2 = new T[array.Length + 1];
		Array.Copy(array, array2, array.Length);
		array2[^1] = newItem;
		return array2;
	}

	protected void ConfigureAlphaBlending(bool pBlendingEnabled)
	{
		if (!pBlendingEnabled)
		{
			((Renderer)mRender).sharedMaterial.SetFloat("_SrcBlend", 1f);
			((Renderer)mRender).sharedMaterial.SetFloat("_DstBlend", 0f);
			((Renderer)mRender).sharedMaterial.SetFloat("_SrcBlendAlpha", 1f);
			((Renderer)mRender).sharedMaterial.SetFloat("_DstBlendAlpha", 0f);
			((Renderer)mRender).sharedMaterial.SetFloat("_ZWrite", 1f);
		}
		else
		{
			((Renderer)mRender).sharedMaterial.SetFloat("_SrcBlend", 5f);
			((Renderer)mRender).sharedMaterial.SetFloat("_DstBlend", 10f);
			((Renderer)mRender).sharedMaterial.SetFloat("_SrcBlendAlpha", 5f);
			((Renderer)mRender).sharedMaterial.SetFloat("_DstBlendAlpha", 7f);
			((Renderer)mRender).sharedMaterial.SetFloat("_ZWrite", 1f);
		}
	}

	protected virtual void SetAtlasInformationToShader()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		Vector4[] array = new Vector4[128];
		Vector4[] array2 = new Vector4[128];
		int num = -1;
		SpriteInfo[] array3 = mParts;
		foreach (SpriteInfo spriteInfo in array3)
		{
			spriteInfo.CalcPivotCenter();
			num++;
			if (num >= array.Length)
			{
				break;
			}
			if (!((Object)(object)spriteInfo.Sprite == (Object)null))
			{
				Vector2 uVTopLeft = spriteInfo.UVTopLeft;
				Vector2 uVBottomRight = spriteInfo.UVBottomRight;
				array[num] = new Vector4(uVTopLeft.x, uVTopLeft.y, uVBottomRight.x, uVBottomRight.y);
				array2[num] = new Vector4(spriteInfo.XCenter01, spriteInfo.YCenter01, 0f, 0f);
			}
		}
		((Renderer)mRender).sharedMaterial.SetVectorArray("mSpriteAtlasUVCoords", array);
		((Renderer)mRender).sharedMaterial.SetVectorArray("mSpriteAtlasPivotCenters01", array2);
		((Renderer)mRender).receiveShadows = ReceiveShadows;
		if (ReceiveLighting)
		{
			((Renderer)mRender).sharedMaterial.EnableKeyword("LIGHTING_ON");
			((Renderer)mRender).sharedMaterial.SetFloat("_LightAmbient", Mathf.Clamp01(LightAmbient));
		}
		else
		{
			((Renderer)mRender).sharedMaterial.DisableKeyword("LIGHTING_ON");
		}
		((Renderer)mRender).sharedMaterial.SetFloat("_LightIntensity", Mathf.Clamp(LightIntensity, 0f, 3f));
		((Renderer)mRender).sharedMaterial.SetFloat("_ShadowsStrength", Mathf.Clamp01(ShadowsStrength));
		((Renderer)mRender).sharedMaterial.SetFloat("_BottomVertsLightMultiplier", Mathf.Clamp01(1f - AmbientOcclusionAmount));
		((Renderer)mRender).sharedMaterial.SetFloat("_Cutoff", Mathf.Clamp01(AlphaCutoff));
		((Renderer)mRender).sharedMaterial.color = ColorTint;
		if (RotationMode == eRotationMode.RotateY_LookCameraPosition)
		{
			((Renderer)mRender).sharedMaterial.SetFloat("_BillboardsVerticality", BillboardsVerticality);
			((Renderer)mRender).sharedMaterial.EnableKeyword("BILLBOARDS_LOOK_CAMERAPOS");
		}
		else
		{
			((Renderer)mRender).sharedMaterial.DisableKeyword("BILLBOARDS_LOOK_CAMERAPOS");
			((Renderer)mRender).sharedMaterial.SetFloat("_BillboardsVerticality", 1f);
		}
		switch (TransparencyMode)
		{
		case eTransparencyMode.BlendTransparent:
			((Renderer)mRender).sharedMaterial.renderQueue = 3000;
			((Renderer)mRender).sharedMaterial.SetOverrideTag("RenderType", "Transparent");
			((Renderer)mRender).sharedMaterial.EnableKeyword("_ALPHATEST_ON");
			ConfigureAlphaBlending(pBlendingEnabled: true);
			((Renderer)mRender).sharedMaterial.SetFloat("_AlphaToCoverage", 0f);
			break;
		case eTransparencyMode.CutOffAlphaToCoverage:
			((Renderer)mRender).sharedMaterial.renderQueue = 2450;
			((Renderer)mRender).sharedMaterial.SetOverrideTag("RenderType", "TransparentCutout");
			((Renderer)mRender).sharedMaterial.EnableKeyword("_ALPHATEST_ON");
			ConfigureAlphaBlending(pBlendingEnabled: false);
			((Renderer)mRender).sharedMaterial.SetFloat("_AlphaToCoverage", 1f);
			break;
		case eTransparencyMode.CutOffAlphaTest:
			((Renderer)mRender).sharedMaterial.renderQueue = 2450;
			((Renderer)mRender).sharedMaterial.SetOverrideTag("RenderType", "TransparentCutout");
			((Renderer)mRender).sharedMaterial.EnableKeyword("_ALPHATEST_ON");
			ConfigureAlphaBlending(pBlendingEnabled: false);
			((Renderer)mRender).sharedMaterial.SetFloat("_AlphaToCoverage", 0f);
			break;
		case eTransparencyMode.Opaque:
			((Renderer)mRender).sharedMaterial.renderQueue = 2000;
			((Renderer)mRender).sharedMaterial.SetOverrideTag("RenderType", "Opaque");
			((Renderer)mRender).sharedMaterial.DisableKeyword("_ALPHATEST_ON");
			ConfigureAlphaBlending(pBlendingEnabled: false);
			((Renderer)mRender).sharedMaterial.SetFloat("_AlphaToCoverage", 0f);
			break;
		}
		switch (CastShadows)
		{
		case eCastShadows.FakeProjection:
			((Renderer)mRender).shadowCastingMode = (ShadowCastingMode)1;
			((Renderer)mRender).sharedMaterial.EnableKeyword("FAKE_SHADOW_TEXTURE");
			((Renderer)mRender).sharedMaterial.SetTexture("_FakeShadowTex", (Texture)(object)FakeShadowTexture);
			((Renderer)mRender).sharedMaterial.SetFloat("_FakeShadowHeight", FakeShadowHeight);
			break;
		case eCastShadows.On:
			((Renderer)mRender).shadowCastingMode = (ShadowCastingMode)1;
			((Renderer)mRender).sharedMaterial.DisableKeyword("FAKE_SHADOW_TEXTURE");
			break;
		case eCastShadows.Off:
			((Renderer)mRender).shadowCastingMode = (ShadowCastingMode)0;
			break;
		}
		if (mWindAnimationEnabled)
		{
			((Renderer)mRender).sharedMaterial.EnableKeyword("WIND_ANIMATION_ON");
			((Renderer)mRender).sharedMaterial.SetFloat("_WindDistortion", mWindDistortion);
			((Renderer)mRender).sharedMaterial.SetFloat("_WindSpeed", mWindSpeed);
			if (mDoubleBillboardAnimation)
			{
				((Renderer)mRender).sharedMaterial.EnableKeyword("DOUBLE_BILLBOARD");
			}
			else
			{
				((Renderer)mRender).sharedMaterial.DisableKeyword("DOUBLE_BILLBOARD");
			}
		}
		else
		{
			((Renderer)mRender).sharedMaterial.DisableKeyword("WIND_ANIMATION_ON");
			((Renderer)mRender).sharedMaterial.DisableKeyword("DOUBLE_BILLBOARD");
		}
		if (DistanceCullingEnabled)
		{
			((Renderer)mRender).sharedMaterial.EnableKeyword("DISTANCE_CULLING");
			((Renderer)mRender).sharedMaterial.SetFloat("_DistanceCullingMaxSq", DistanceCullingMax * DistanceCullingMax);
			((Renderer)mRender).sharedMaterial.SetFloat("_DistanceCullingFadeSq", DistanceCullingFade * DistanceCullingFade);
		}
		else
		{
			((Renderer)mRender).sharedMaterial.DisableKeyword("DISTANCE_CULLING");
		}
		((Renderer)mRender).sharedMaterial.SetFloat("_OverallScaleMultiplier", OverallScaleMultiplier);
		((Renderer)mRender).sharedMaterial.SetFloat("_OverallHeightMultiplier", OverallHeightMultiplier);
	}

	public virtual void Refresh()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		DepthSortingLastCamPosition = new Vector3(-9999f, -9999f, -9999f);
		mRender = ((Component)this).GetComponent<MeshRenderer>();
		if (((Object)(object)mRender).IsNull())
		{
			mRender = ((Component)this).gameObject.AddComponent<MeshRenderer>();
		}
		if ((Object)(object)mMaterial == (Object)null)
		{
			mMaterial = ((Renderer)mRender).sharedMaterial;
		}
		if (((Object)(object)mMaterial).IsNull() || ((Object)(object)mMaterial.shader).IsNull())
		{
			Shader val = Shader.Find("GraphicDNA/BillBoard GeomShader");
			if (((Object)(object)val).IsNull())
			{
				Debug.LogError((object)"Billboard GeomShader not found. MassiveVegetation Billboards require this component. This might happen if you just imported the package, try to refresh the scene and if the error persists, try re-importing the package from the asset store");
				return;
			}
			mMaterial = new Material(val);
		}
		((Renderer)mRender).sharedMaterial = mMaterial;
		if (!((Object)(object)SpriteAtlas).IsNull())
		{
			mMaterial.mainTexture = (Texture)(object)SpriteAtlas.texture;
			if (!((Object)(object)mMaterial.mainTexture).IsNull())
			{
				mMaterial.mainTexture.mipMapBias = MipMapBias;
			}
		}
		if (mParts.Length != 0)
		{
			SetAtlasInformationToShader();
			mMeshFilter = ((Component)this).GetComponent<MeshFilter>();
			if (((Object)(object)mMeshFilter).IsNull())
			{
				mMeshFilter = ((Component)this).gameObject.AddComponent<MeshFilter>();
			}
			RefreshMesh();
			if (DepthSortingEnabled)
			{
				SortMeshVertices();
			}
		}
	}

	private Camera GetCurrentCamera()
	{
		if (!((Object)(object)Camera.current).IsNull())
		{
			return Camera.current;
		}
		return Camera.main;
	}

	public virtual void SortMeshVertices()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)mMeshFilter).IsNull())
		{
			return;
		}
		Mesh sharedMesh = mMeshFilter.sharedMesh;
		if (((Object)(object)sharedMesh).IsNull())
		{
			return;
		}
		Camera currentCamera = GetCurrentCamera();
		Vector3 camPos = ((Component)currentCamera).transform.position;
		Vector3 val = camPos - DepthSortingLastCamPosition;
		if (val.sqrMagnitude < 0.001f)
		{
			return;
		}
		if (mWorldVertices == null || mWorldVertices.Length != sharedMesh.vertices.Length || mLastTransformPos != ((Component)this).transform.position || mLastTransformRot != ((Component)this).transform.rotation || mLastTransformScale != ((Component)this).transform.localScale)
		{
			Vector3[] vertices = sharedMesh.vertices;
			mWorldVertices = new Vector3[vertices.Length];
			for (int i = 0; i < vertices.Length; i++)
			{
				mWorldVertices[i] = ((Component)this).transform.TransformPoint(vertices[i]);
			}
			mLastTransformPos = ((Component)this).transform.position;
			mLastTransformRot = ((Component)this).transform.rotation;
			mLastTransformScale = ((Component)this).transform.localScale;
		}
		int[] indices = sharedMesh.GetIndices(0);
		Array.Sort(indices, (int a, int b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			Vector3 val2 = camPos - mWorldVertices[a];
			float sqrMagnitude = val2.sqrMagnitude;
			val2 = camPos - mWorldVertices[b];
			return -sqrMagnitude.CompareTo(val2.sqrMagnitude);
		});
		sharedMesh.SetIndices(indices, (MeshTopology)5, 0);
		DepthSortingLastCamPosition = camPos;
	}

	protected virtual void RefreshMesh()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)mMeshFilter).IsNull() && !((Object)(object)mMeshFilter.sharedMesh).IsNull())
		{
			Object.DestroyImmediate((Object)(object)mMeshFilter.sharedMesh);
		}
		mMeshFilter.sharedMesh = null;
		Mesh val = new Mesh();
		((Object)val).hideFlags = (HideFlags)52;
		mAutoRefreshInEditor = Units.Count > 0;
		int count = Units.Count;
		if (count == 0)
		{
			return;
		}
		if (DepthSortingEnabled)
		{
			val.MarkDynamic();
		}
		Vector3[] array = new Vector3[count];
		int[] array2 = new int[count];
		Color[] array3 = new Color[count];
		int num = -1;
		Bounds bounds = default;
		foreach (BillBoardUnit unit in Units)
		{
			num++;
			array[num] = Vector4.op_Implicit(new Vector4(unit.Position.x, unit.Position.y, unit.Position.z, (float)num));
			array2[num] = num;
			array3[num] = new Color(unit.WorldSize.x, unit.WorldSize.y, 0f, (float)Mathf.Clamp(unit.AtlasPartIdx, 0, mParts.Length));
			bounds.Encapsulate(new Bounds(unit.Position, new Vector3(unit.WorldSize.x, unit.WorldSize.y, unit.WorldSize.x)));
		}
		val.indexFormat = (IndexFormat)1;
		val.vertices = array;
		val.SetIndices(array2, (MeshTopology)5, 0);
		val.colors = array3;
		val.bounds = bounds;
		mWorldVertices = null;
		mMeshFilter.sharedMesh = val;
	}

	public static bool RayCastWorldPos(Vector3 pWorldPos, out RaycastHit hitInfo, LayerMask collisionLayerMask)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return Physics.Raycast(new Ray(pWorldPos + Vector3.up * 100f, Vector3.down), ref hitInfo, float.MaxValue, collisionLayerMask.value);
	}

	public bool PlantBillboards(ICollection<BillBoardUnit> pUnits)
	{
		bool flag = false;
		foreach (BillBoardUnit pUnit in pUnits)
		{
			flag |= PlantBillboard(pUnit);
		}
		return flag;
	}

	public bool PlantBillboard(BillBoardUnit p)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (RayCastWorldPos(((Component)this).transform.TransformPoint(p.Position), out var hitInfo, mCollisionLayerMask))
		{
			p.Position = ((Component)this).transform.InverseTransformPoint(hitInfo.point);
			return true;
		}
		return false;
	}

	public bool RandSize(ICollection<BillBoardUnit> pUnits)
	{
		foreach (BillBoardUnit pUnit in pUnits)
		{
			RandSizeBillBoard(pUnit);
		}
		return true;
	}

	public bool RandSizeBillBoard(BillBoardUnit p, bool pAllowAspectChange = false)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Clamp(p.AtlasPartIdx, 0, mParts.Length - 1);
		p.RandomizeSize(mParts[num].DefaultWorldSize, mParts[num].AllowedWorldSizeVariation, mParts[num].Aspect, pAllowAspectChange, mParts[num].AllowSpriteFlip);
		return true;
	}

	protected List<int> GetListOfSpriteIndicesEnabled()
	{
		List<int> list = new List<int>();
		int num = -1;
		SpriteInfo[] array = mParts;
		foreach (SpriteInfo obj in array)
		{
			num++;
			if (obj.Enabled)
			{
				list.Add(num);
			}
		}
		return list;
	}

	protected int GetRandomSpriteIdx()
	{
		List<int> listOfSpriteIndicesEnabled = GetListOfSpriteIndicesEnabled();
		return GetRandomSpriteIdx(listOfSpriteIndicesEnabled);
	}

	protected int GetRandomSpriteIdx(List<int> spriteIndices)
	{
		if (spriteIndices.Count == 0)
		{
			return -1;
		}
		int index = Random.Range(0, spriteIndices.Count);
		return spriteIndices[index];
	}

	public bool RandTypes(ICollection<BillBoardUnit> pUnits)
	{
		foreach (BillBoardUnit pUnit in pUnits)
		{
			RandTypeBillboard(pUnit);
		}
		return true;
	}

	public bool RandTypeBillboard(BillBoardUnit p)
	{
		p.AtlasPartIdx = GetRandomSpriteIdx();
		RandSizeBillBoard(p);
		return true;
	}

	public bool SetTypes(ICollection<BillBoardUnit> pUnits, int pTextureIdx)
	{
		foreach (BillBoardUnit pUnit in pUnits)
		{
			SetTypeBillboard(pUnit, pTextureIdx);
		}
		return true;
	}

	public bool SetTypeBillboard(BillBoardUnit pUnit, int pTextureIdx)
	{
		pUnit.AtlasPartIdx = pTextureIdx;
		RandSizeBillBoard(pUnit);
		return true;
	}

	protected Vector3 GetNewRandomPos(Vector3 pStartLocalPos, float pMinSeparation, Nullable pRestrictToBounds)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (pRestrictToBounds.HasValue)
		{
			Bounds value = pRestrictToBounds.Value;
			float num = value.min.x + 0.001f;
			value = pRestrictToBounds.Value;
			float num2 = Random.Range(num, value.max.x - 0.001f);
			value = pRestrictToBounds.Value;
			float num3 = value.min.z + 0.001f;
			value = pRestrictToBounds.Value;
			float num4 = Random.Range(num3, value.max.z - 0.001f);
			Vector3 val = new Vector3(num2, 0f, num4);
			return ((Component)this).transform.InverseTransformPoint(val);
		}
		float num5 = Random.Range(pMinSeparation, pMinSeparation * 2f);
		Vector2 insideUnitCircle = Random.insideUnitCircle;
		Vector3 val2 = new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y);
		return pStartLocalPos + val2 * num5;
	}

	protected bool PositionValid(ICollection<BillBoardUnit> Units, Vector3 pLocalPos, float pMinSeparation, Nullable pRestrictToBounds = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (pRestrictToBounds.HasValue)
		{
			Vector3 val = ((Component)this).transform.TransformPoint(pLocalPos);
			float x = val.x;
			Bounds value = pRestrictToBounds.Value;
			if (!(x < value.min.x))
			{
				float z = val.z;
				value = pRestrictToBounds.Value;
				if (!(z < value.min.z))
				{
					float x2 = val.x;
					value = pRestrictToBounds.Value;
					if (!(x2 > value.max.x))
					{
						float z2 = val.z;
						value = pRestrictToBounds.Value;
						if (!(z2 > value.max.z))
						{
							goto IL_0088;
						}
					}
				}
			}
			return false;
		}
		goto IL_0088;
		IL_0088:
		float num = pMinSeparation * pMinSeparation;
		foreach (BillBoardUnit Unit in Units)
		{
			Vector3 val2 = pLocalPos - Unit.Position;
			if (val2.sqrMagnitude < num)
			{
				return false;
			}
		}
		return true;
	}

	public void AddUnitsWithTextureDistribution(bool pCheckGround, Texture2D pDistributionTexture, Vector2 pTextureOffset, Vector2 pTextureTiling, float pTextureThreshold, out double pMaxPotentialNumberOfUnits)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		pMaxPotentialNumberOfUnits = 0.0;
		if (mParts.Length == 0 || mMinBillboardSeparation <= 0f)
		{
			return;
		}
		float num = RestrictToBounds.size.x / mMinBillboardSeparation;
		float num2 = RestrictToBounds.size.z / mMinBillboardSeparation;
		pMaxPotentialNumberOfUnits = num * num2;
		Matrix4x4 localToWorldMatrix = ((Component)this).transform.localToWorldMatrix;
		Vector3 val = localToWorldMatrix.MultiplyPoint(RestrictToBounds.center);
		localToWorldMatrix = ((Component)this).transform.localToWorldMatrix;
		Vector3 val2 = localToWorldMatrix.MultiplyPoint(RestrictToBounds.min);
		float num3 = val2.x;
		float num4 = val2.z;
		if (mGenerationRandomRange > 0f)
		{
			num3 += Random.Range(0f - mGenerationRandomRange, mGenerationRandomRange);
			num4 += Random.Range(0f - mGenerationRandomRange, mGenerationRandomRange);
		}
		List<Vector3> list = new List<Vector3>();
		Random.InitState(DateTime.Now.TimeOfDay.Seconds);
		int num5 = 0;
		for (int i = 0; (float)i < num; i++)
		{
			if (num5 >= MaxVertexCount)
			{
				break;
			}
			for (int j = 0; (float)j < num2; j++)
			{
				if (num5 >= MaxVertexCount)
				{
					break;
				}
				Vector3 val3 = ((!(mGenerationRandomRange > 0f)) ? new Vector3(num3, val.y, num4) : new Vector3(num3 + Random.Range(0f - mGenerationRandomRange, mGenerationRandomRange), val.y, num4 + Random.Range(0f - mGenerationRandomRange, mGenerationRandomRange)));
				bool flag = true;
				if ((Object)(object)pDistributionTexture != (Object)null)
				{
					float num6 = (val3.x - val2.x) / RestrictToBounds.size.x;
					float num7 = (val3.z - val2.z) / RestrictToBounds.size.z;
					num6 *= pTextureTiling.x;
					num7 *= pTextureTiling.y;
					num6 += pTextureOffset.x;
					num7 += pTextureOffset.y;
					num6 -= (float)Math.Truncate(Mathf.Abs(num6));
					num7 -= (float)Math.Truncate(Mathf.Abs(num6));
					num6 = 1f - num6;
					num7 = 1f - num7;
					int num8 = (int)(num6 * (float)((Texture)pDistributionTexture).width);
					int num9 = (int)(num7 * (float)((Texture)pDistributionTexture).height);
					Color black = Color.black;
					try
					{
						black = pDistributionTexture.GetPixel(num8, num9);
					}
					catch
					{
						Debug.Log((object)("WARNING: Trying to refresh BillboardBatch with a texture distribution, but the texture '" + ((Object)pDistributionTexture).name + "' seems to be non-readable. You can make the texture readable in the Texture Import Settings. No billboards will be added."));
						return;
					}
					if ((black.r + black.g + black.b) / 3f < pTextureThreshold)
					{
						flag = false;
					}
				}
				if (pCheckGround & flag)
				{
					if (RayCastWorldPos(val3 + new Vector3(0f, 10f, 0f), out var hitInfo, mCollisionLayerMask))
					{
						val3.y = hitInfo.point.y;
					}
					else
					{
						flag = false;
					}
				}
				if (RestrictBoundsY & flag)
				{
					flag &= val3.y >= RestrictBoundsYMin && val3.y <= RestrictBoundsYMax;
				}
				if (flag)
				{
					list.Add(((Component)this).transform.InverseTransformPoint(val3));
					num5++;
				}
				num4 += mMinBillboardSeparation;
			}
			num4 = val2.z;
			num3 += mMinBillboardSeparation;
		}
		AddUnitsAtLocalPos(list);
	}

	public void AddUnits(bool pCheckGround, out double pMaxPotentialNumberOfUnits)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AddUnitsWithTextureDistribution(pCheckGround, null, Vector2.zero, Vector2.zero, 0f, out pMaxPotentialNumberOfUnits);
	}

	public BillBoardUnit AddUnitAtWorldPos(Vector3 pWorldPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Vector3 pLocalPos = ((Component)this).transform.InverseTransformPoint(pWorldPos);
		return AddUnitAtLocalPos(pLocalPos);
	}

	public BillBoardUnit AddUnitAtLocalPos(Vector3 pLocalPos)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int randomSpriteIdx = GetRandomSpriteIdx();
		BillBoardUnit billBoardUnit = new BillBoardUnit(pLocalPos, mParts[randomSpriteIdx].DefaultWorldSize, randomSpriteIdx);
		billBoardUnit.RandomizeSize(mParts[randomSpriteIdx].DefaultWorldSize, mParts[randomSpriteIdx].AllowedWorldSizeVariation, mParts[randomSpriteIdx].Aspect, pAllowAspectChange: false, mParts[randomSpriteIdx].AllowSpriteFlip);
		return billBoardUnit;
	}

	public void AddUnitsAtLocalPos(List<Vector3> pLocalPos)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (mParts.Length == 0)
		{
			return;
		}
		BillBoardUnit[] array = new BillBoardUnit[pLocalPos.Count];
		List<int> listOfSpriteIndicesEnabled = GetListOfSpriteIndicesEnabled();
		int num = -1;
		foreach (Vector3 pLocalPo in pLocalPos)
		{
			num++;
			int randomSpriteIdx = GetRandomSpriteIdx(listOfSpriteIndicesEnabled);
			BillBoardUnit billBoardUnit = new BillBoardUnit(pLocalPo, mParts[randomSpriteIdx].DefaultWorldSize, randomSpriteIdx);
			billBoardUnit.RandomizeSize(mParts[randomSpriteIdx].DefaultWorldSize, mParts[randomSpriteIdx].AllowedWorldSizeVariation, mParts[randomSpriteIdx].Aspect, pAllowAspectChange: false, mParts[randomSpriteIdx].AllowSpriteFlip);
			array[num] = billBoardUnit;
		}
		Units.Clear();
		Units = array.ToList();
	}

	private void Start()
	{
		Refresh();
	}

	private void Update()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		mVisible = true;
		if (DistanceCullingEnabled && !((Object)(object)mMeshFilter).IsNull() && !((Object)(object)mMeshFilter.sharedMesh).IsNull())
		{
			Camera currentCamera = GetCurrentCamera();
			Bounds bounds = ((Renderer)mRender).bounds;
			float num = bounds.SqrDistance(((Component)currentCamera).transform.position);
			float num2 = DistanceCullingMax + DistanceCullingFade;
			float num3 = num2 * num2;
			if (num > num3 && ((Renderer)mRender).enabled)
			{
				((Renderer)mRender).enabled = false;
				mVisible = false;
			}
			if (num <= num3 && !((Renderer)mRender).enabled)
			{
				((Renderer)mRender).enabled = true;
			}
		}
		if (mVisible && DepthSortingEnabled)
		{
			SortMeshVertices();
		}
		MyUpdate();
	}

	protected virtual void MyUpdate()
	{
	}

	private void OnDestroy()
	{
		if (!((Object)(object)mMeshFilter).IsNull() && !((Object)(object)mMeshFilter.sharedMesh).IsNull())
		{
			Object.DestroyImmediate((Object)(object)mMeshFilter.sharedMesh);
		}
	}

	public BillBoards()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
	}
}
