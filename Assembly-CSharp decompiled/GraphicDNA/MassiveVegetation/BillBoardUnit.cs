using System;
using System.Collections.Generic;
using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

[Serializable]
public class BillBoardUnit
{
	[SerializeField]
	public Vector3 Position;

	[SerializeField]
	public Vector2 WorldSize;

	[SerializeField]
	public int AtlasPartIdx;

	public static int SizeInBytes => 24;

	public List<byte> ToByteArray()
	{
		List<byte> list = new List<byte>();
		list.AddRange(BitConverter.GetBytes(Position.x));
		list.AddRange(BitConverter.GetBytes(Position.y));
		list.AddRange(BitConverter.GetBytes(Position.z));
		list.AddRange(BitConverter.GetBytes(WorldSize.x));
		list.AddRange(BitConverter.GetBytes(WorldSize.y));
		list.AddRange(BitConverter.GetBytes((short)AtlasPartIdx));
		return list;
	}

	public BillBoardUnit(Vector3 pPosition, Vector2 pWorldSize, int pAtlasIdx)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Position = pPosition;
		WorldSize = pWorldSize;
		AtlasPartIdx = pAtlasIdx;
	}

	public void RandomizeSize(Vector2 defaultSize, Vector2 allowedVariation, float aspect, bool pAllowAspectChange, bool pRandomFlip)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = defaultSize - allowedVariation;
		Vector2 val2 = defaultSize + allowedVariation;
		RandomizeSize(val.x, val.y, val2.x, val2.y, aspect, pAllowAspectChange, pRandomFlip);
	}

	public void RandomizeSize(float minWidth, float minHeight, float maxWidth, float maxHeight, float aspect, bool pAllowAspectChange, bool pRandomFlip)
	{
		if (pAllowAspectChange)
		{
			WorldSize.x = Random.Range(minWidth, maxWidth);
			WorldSize.y = Random.Range(minHeight, maxHeight);
		}
		else
		{
			WorldSize.y = Random.Range(minHeight, maxHeight);
			WorldSize.x = SpriteInfo.WidthFromHeightAspect(WorldSize.y, aspect);
		}
		if (pRandomFlip && (float)Random.Range(-1, 1) < 0f)
		{
			WorldSize.x = 0f - Math.Abs(WorldSize.x);
		}
	}

	public BillBoardUnit Clone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new BillBoardUnit(Position, WorldSize, AtlasPartIdx);
	}
}
