using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Polybrush;

public class z_SplatSet
{
	private const float WEIGHT_EPSILON = 0.0001f;

	private int weightCount;

	private Dictionary<z_MeshChannel, int> channelMap;

	private Vector4[][] weights;

	public z_AttributeLayout[] attributeLayout;

	public int attributeCount => attributeLayout.Length;

	public z_SplatSet(int vertexCount, z_AttributeLayout[] attributes, bool preAlloc = true)
	{
		channelMap = z_SplatWeight.GetChannelMap(attributes);
		int count = channelMap.Count;
		attributeLayout = attributes;
		weights = new Vector4[count][];
		weightCount = vertexCount;
		if (preAlloc)
		{
			for (int i = 0; i < count; i++)
			{
				weights[i] = new Vector4[vertexCount];
			}
		}
	}

	public z_SplatSet(z_SplatSet other)
	{
		int num = other.attributeCount;
		attributeLayout = new z_AttributeLayout[num];
		Array.Copy(other.attributeLayout, 0, attributeLayout, 0, num);
		channelMap = new Dictionary<z_MeshChannel, int>();
		foreach (KeyValuePair<z_MeshChannel, int> item in other.channelMap)
		{
			channelMap.Add(item.Key, item.Value);
		}
		int count = other.channelMap.Count;
		weightCount = other.weightCount;
		weights = new Vector4[count][];
		for (int i = 0; i < count; i++)
		{
			weights[i] = new Vector4[weightCount];
			Array.Copy(other.weights[i], weights[i], weightCount);
		}
	}

	private static Vector4 Color32ToVec4(Color32 color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		return new Vector4((float)(int)color.r / 255f, (float)(int)color.g / 255f, (float)(int)color.b / 255f, (float)(int)color.a / 255f);
	}

	private static Color32 Vec4ToColor32(Vector4 vec)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		return new Color32((byte)(255f * vec.x), (byte)(255f * vec.y), (byte)(255f * vec.z), (byte)(255f * vec.w));
	}

	public z_SplatSet(z_Mesh mesh, z_AttributeLayout[] attributes)
		: this(mesh.vertexCount, attributes, preAlloc: false)
	{
		foreach (KeyValuePair<z_MeshChannel, int> item in channelMap)
		{
			switch (item.Key)
			{
			case z_MeshChannel.UV0:
			case z_MeshChannel.UV2:
			case z_MeshChannel.UV3:
			case z_MeshChannel.UV4:
			{
				List<Vector4> uVs = mesh.GetUVs(z_MeshChannelUtility.UVChannelToIndex(item.Key));
				weights[item.Value] = ((uVs.Count == weightCount) ? uVs.ToArray() : new Vector4[weightCount]);
				break;
			}
			case z_MeshChannel.Color:
			{
				Color32[] colors = mesh.colors;
				weights[item.Value] = ((colors != null && colors.Length == weightCount) ? Array.ConvertAll(colors, (Color32 x) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return Color32ToVec4(x);
				}) : new Vector4[weightCount]);
				break;
			}
			case z_MeshChannel.Tangent:
			{
				Vector4[] tangents = mesh.tangents;
				weights[item.Value] = ((tangents != null && tangents.Length == weightCount) ? tangents : new Vector4[weightCount]);
				break;
			}
			}
		}
	}

	public z_SplatWeight GetMinWeights()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		z_SplatWeight z_SplatWeight2 = new z_SplatWeight(channelMap);
		z_AttributeLayout[] array = attributeLayout;
		foreach (z_AttributeLayout z_AttributeLayout2 in array)
		{
			Vector4 value = z_SplatWeight2[z_AttributeLayout2.channel];
			value[(int)z_AttributeLayout2.index] = z_AttributeLayout2.min;
			z_SplatWeight2[z_AttributeLayout2.channel] = value;
		}
		return z_SplatWeight2;
	}

	public z_SplatWeight GetMaxWeights()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		z_SplatWeight z_SplatWeight2 = new z_SplatWeight(channelMap);
		z_AttributeLayout[] array = attributeLayout;
		foreach (z_AttributeLayout z_AttributeLayout2 in array)
		{
			Vector4 value = z_SplatWeight2[z_AttributeLayout2.channel];
			value[(int)z_AttributeLayout2.index] = z_AttributeLayout2.max;
			z_SplatWeight2[z_AttributeLayout2.channel] = value;
		}
		return z_SplatWeight2;
	}

	public void LerpWeights(z_SplatSet lhs, z_SplatSet rhs, int mask, float[] alpha)
	{
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		z_AttributeLayout[] array = attributeLayout;
		foreach (z_AttributeLayout z_AttributeLayout2 in array)
		{
			int key = channelMap[z_AttributeLayout2.channel];
			if (z_AttributeLayout2.mask == mask)
			{
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, z_AttributeLayout2.index.ToFlag());
				}
				else
				{
					dictionary[key] |= z_AttributeLayout2.index.ToFlag();
				}
			}
		}
		foreach (KeyValuePair<int, uint> item in dictionary)
		{
			Vector4[] array2 = lhs.weights[item.Key];
			Vector4[] array3 = rhs.weights[item.Key];
			Vector4[] array4 = weights[item.Key];
			for (int j = 0; j < weightCount; j++)
			{
				if ((item.Value & 1) != 0)
				{
					array4[j].x = Mathf.Lerp(array2[j].x, array3[j].x, alpha[j]);
				}
				if ((item.Value & 2) != 0)
				{
					array4[j].y = Mathf.Lerp(array2[j].y, array3[j].y, alpha[j]);
				}
				if ((item.Value & 4) != 0)
				{
					array4[j].z = Mathf.Lerp(array2[j].z, array3[j].z, alpha[j]);
				}
				if ((item.Value & 8) != 0)
				{
					array4[j].w = Mathf.Lerp(array2[j].w, array3[j].w, alpha[j]);
				}
			}
		}
	}

	public void LerpWeights(z_SplatSet lhs, z_SplatWeight rhs, float alpha)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < weightCount; i++)
		{
			foreach (KeyValuePair<z_MeshChannel, int> item in channelMap)
			{
				weights[item.Value][i] = Vector4.LerpUnclamped(lhs.weights[item.Value][i], rhs[item.Key], alpha);
			}
		}
	}

	public void CopyTo(z_SplatSet other)
	{
		if (other.weightCount != weightCount)
		{
			Debug.LogError((object)"Copying splat set to mis-matched container length");
			return;
		}
		for (int i = 0; i < channelMap.Count; i++)
		{
			Array.Copy(weights[i], other.weights[i], weightCount);
		}
	}

	public void Apply(z_Mesh mesh)
	{
		z_AttributeLayout[] array = attributeLayout;
		foreach (z_AttributeLayout z_AttributeLayout2 in array)
		{
			switch (z_AttributeLayout2.channel)
			{
			case z_MeshChannel.UV0:
			case z_MeshChannel.UV2:
			case z_MeshChannel.UV3:
			case z_MeshChannel.UV4:
			{
				List<Vector4> uvs = new List<Vector4>(weights[channelMap[z_AttributeLayout2.channel]]);
				mesh.SetUVs(z_MeshChannelUtility.UVChannelToIndex(z_AttributeLayout2.channel), uvs);
				break;
			}
			case z_MeshChannel.Color:
				mesh.colors = Array.ConvertAll(weights[channelMap[z_AttributeLayout2.channel]], (Vector4 x) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					return Vec4ToColor32(x);
				});
				break;
			case z_MeshChannel.Tangent:
				mesh.tangents = weights[channelMap[z_MeshChannel.Tangent]];
				break;
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		z_AttributeLayout[] array = attributeLayout;
		foreach (z_AttributeLayout z_AttributeLayout2 in array)
		{
			stringBuilder.AppendLine(z_AttributeLayout2.ToString());
		}
		stringBuilder.AppendLine("--");
		for (int j = 0; j < weightCount; j++)
		{
			stringBuilder.AppendLine(weights[j].ToString());
		}
		return stringBuilder.ToString();
	}
}
