using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

[AddComponentMenu("GraphicDNA/BillBoards Batch")]
[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class BillBoardsBatch : BillBoards
{
	[SerializeField]
	public BillBoardUnitCollection DataFile;

	public Transform InteractiveActor;

	public float InteractiveActorRadius = 1f;

	public void LoadUnitsFromDataFile()
	{
		Units = DataFile.Units;
	}

	public void SaveUnitsToDataFile()
	{
		DataFile.Units.Clear();
		DataFile.Units.AddRange(Units);
	}

	protected override void MyBeforeSerialize()
	{
		SerializableUnits = new float[0];
	}

	protected override void MyAfterDeserialize()
	{
	}

	public override void Refresh()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)DataFile).IsNull())
		{
			Debug.Log((object)("Refreshing BillBoards Batch: " + ((Object)this).name));
			Units.Clear();
			double pMaxPotentialNumberOfUnits;
			switch (DistributionType)
			{
			case eDistributionType.Regular:
				AddUnits(mCheckGroundInMultiCreate, out pMaxPotentialNumberOfUnits);
				break;
			case eDistributionType.TextureBased:
				AddUnitsWithTextureDistribution(mCheckGroundInMultiCreate, DistributionTexture, DistributionTextureOffset, DistributionTextureTile, DistributionTextureThreshold, out pMaxPotentialNumberOfUnits);
				break;
			}
		}
		else
		{
			LoadUnitsFromDataFile();
		}
		base.Refresh();
	}

	public void RefreshParametersOnly()
	{
		base.Refresh();
	}

	protected override void SetAtlasInformationToShader()
	{
		base.SetAtlasInformationToShader();
		RefreshInteractiveActorInfo();
	}

	protected override void MyUpdate()
	{
		RefreshInteractiveActorInfo();
	}

	private void RefreshInteractiveActorInfo()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)InteractiveActor).IsNull())
		{
			((Renderer)mRender).sharedMaterial.DisableKeyword("INTERACTIVE_ACTOR");
			return;
		}
		((Renderer)mRender).sharedMaterial.EnableKeyword("INTERACTIVE_ACTOR");
		((Renderer)mRender).sharedMaterial.SetVector("_InteractiveActorWorldPosAndRadiusSq", new Vector4(InteractiveActor.position.x, InteractiveActor.position.y, InteractiveActor.position.z, InteractiveActorRadius * InteractiveActorRadius));
	}
}
