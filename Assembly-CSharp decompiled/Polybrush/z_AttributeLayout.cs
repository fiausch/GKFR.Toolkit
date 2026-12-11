using System;
using UnityEngine;

namespace Polybrush;

[Serializable]
public class z_AttributeLayout : IEquatable<z_AttributeLayout>
{
	public const int NoMask = -1;

	public const int DefaultMask = 0;

	public static readonly int[] DefaultMaskValues = new int[33]
	{
		-1, 0, 1, 2, 3, 4, 5, 6, 7, 8,
		9, 10, 11, 12, 13, 14, 15, 16, 17, 18,
		19, 20, 21, 22, 23, 24, 25, 26, 27, 28,
		29, 30, 31
	};

	public static readonly GUIContent[] DefaultMaskDescriptions = new GUIContent[33]
	{
		new GUIContent("No Mask"),
		new GUIContent("0"),
		new GUIContent("1"),
		new GUIContent("2"),
		new GUIContent("3"),
		new GUIContent("4"),
		new GUIContent("5"),
		new GUIContent("6"),
		new GUIContent("7"),
		new GUIContent("8"),
		new GUIContent("9"),
		new GUIContent("10"),
		new GUIContent("11"),
		new GUIContent("12"),
		new GUIContent("13"),
		new GUIContent("14"),
		new GUIContent("15"),
		new GUIContent("16"),
		new GUIContent("17"),
		new GUIContent("18"),
		new GUIContent("19"),
		new GUIContent("20"),
		new GUIContent("21"),
		new GUIContent("22"),
		new GUIContent("23"),
		new GUIContent("24"),
		new GUIContent("25"),
		new GUIContent("26"),
		new GUIContent("27"),
		new GUIContent("28"),
		new GUIContent("29"),
		new GUIContent("30"),
		new GUIContent("31")
	};

	public static readonly Vector2 NormalizedRange = new Vector2(0f, 1f);

	public z_MeshChannel channel;

	public z_ComponentIndex index;

	public Vector2 range = new Vector2(0f, 1f);

	public string propertyTarget;

	public int mask;

	[NonSerialized]
	public Texture2D previewTexture;

	public float min
	{
		get
		{
			return range.x;
		}
		set
		{
			range.x = value;
		}
	}

	public float max
	{
		get
		{
			return range.y;
		}
		set
		{
			range.y = value;
		}
	}

	public z_AttributeLayout(z_MeshChannel channel, z_ComponentIndex index)
		: this(channel, index, Vector2.up, 0)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	}

	public z_AttributeLayout(z_MeshChannel channel, z_ComponentIndex index, Vector2 range, int mask)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		this.channel = channel;
		this.index = index;
		this.range = range;
		this.mask = mask;
	}

	public z_AttributeLayout(z_MeshChannel channel, z_ComponentIndex index, Vector2 range, int mask, string targetProperty, Texture2D texture = null)
		: this(channel, index, range, mask)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		propertyTarget = targetProperty;
		previewTexture = texture;
	}

	public bool Equals(z_AttributeLayout other)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (channel == other.channel && propertyTarget.Equals(other.propertyTarget) && index == other.index && range == other.range)
		{
			return mask == other.mask;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format("{0} {1}.{2} ({3:f2}, {4:f2})  {5}", new object[6]
		{
			propertyTarget,
			channel.ToString(),
			index.GetString(),
			min,
			max,
			mask
		});
	}

	static z_AttributeLayout()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected Obj, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
	}
}
