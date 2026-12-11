using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Polybrush;

public static class z_MeshUtility
{
	private static readonly Color clear = new Color(0f, 0f, 0f, 0f);

	public static Dictionary<z_Mesh, List<List<int>>> commonVerticesCache = new Dictionary<z_Mesh, List<List<int>>>();

	private static Dictionary<z_Mesh, Dictionary<z_Edge, List<int>>> adjacentTrianglesCache = new Dictionary<z_Mesh, Dictionary<z_Edge, List<int>>>();

	private static Dictionary<z_Mesh, List<List<int>>> commonNormalsCache = new Dictionary<z_Mesh, List<List<int>>>();

	public static Mesh DeepCopy(Mesh src)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000d: Expected Obj, but got Unknown
		Mesh val = new Mesh();
		Copy(val, src);
		return val;
	}

	public static void Copy(Mesh dest, Mesh src)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		dest.Clear();
		dest.vertices = src.vertices;
		List<Vector4> list = new List<Vector4>();
		src.GetUVs(0, list);
		dest.SetUVs(0, list);
		src.GetUVs(1, list);
		dest.SetUVs(1, list);
		src.GetUVs(2, list);
		dest.SetUVs(2, list);
		src.GetUVs(3, list);
		dest.SetUVs(3, list);
		dest.normals = src.normals;
		dest.tangents = src.tangents;
		dest.boneWeights = src.boneWeights;
		dest.colors = src.colors;
		dest.colors32 = src.colors32;
		dest.bindposes = src.bindposes;
		dest.subMeshCount = src.subMeshCount;
		for (int i = 0; i < src.subMeshCount; i++)
		{
			dest.SetIndices(src.GetIndices(i), src.GetTopology(i), i);
		}
		((Object)dest).name = z_Util.IncrementPrefix("z", ((Object)src).name);
	}

	public static Mesh CreateOverlayMesh(z_Mesh src)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		Mesh val = new Mesh();
		((Object)val).name = "Overlay Mesh: " + src.name;
		val.vertices = src.vertices;
		val.normals = src.normals;
		val.colors = z_Util.Fill<Color>(new Color(0f, 0f, 0f, 0f), val.vertexCount);
		val.subMeshCount = src.subMeshCount;
		for (int i = 0; i < src.subMeshCount; i++)
		{
			if ((int)src.GetTopology(i) == 0)
			{
				int[] indices = src.GetIndices(i);
				int[] array = new int[indices.Length * 2];
				int num = 0;
				for (int j = 0; j < indices.Length; j += 3)
				{
					array[num++] = indices[j];
					array[num++] = indices[j + 1];
					array[num++] = indices[j + 1];
					array[num++] = indices[j + 2];
					array[num++] = indices[j + 2];
					array[num++] = indices[j];
				}
				val.SetIndices(array, (MeshTopology)3, i);
			}
			else
			{
				val.SetIndices(src.GetIndices(i), src.GetTopology(i), i);
			}
		}
		return val;
	}

	public static Mesh CreateVertexBillboardMesh(z_Mesh src, List<List<int>> common)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		int num = Math.Min(16383, Enumerable.Count(common));
		Vector3[] array = new Vector3[num * 4];
		Vector2[] array2 = new Vector2[num * 4];
		Vector2[] array3 = new Vector2[num * 4];
		Color[] array4 = new Color[num * 4];
		int[] array5 = new int[num * 6];
		int num2 = 0;
		int num3 = 0;
		Vector3 up = Vector3.up;
		Vector3 right = Vector3.right;
		Vector3[] vertices = src.vertices;
		for (int i = 0; i < num; i++)
		{
			int num4 = common[i][0];
			array[num3] = vertices[num4];
			array[num3 + 1] = vertices[num4];
			array[num3 + 2] = vertices[num4];
			array[num3 + 3] = vertices[num4];
			array2[num3] = Vector2.op_Implicit(Vector3.zero);
			array2[num3 + 1] = Vector2.op_Implicit(Vector3.right);
			array2[num3 + 2] = Vector2.op_Implicit(Vector3.up);
			array2[num3 + 3] = Vector2.op_Implicit(Vector3.one);
			array3[num3] = Vector2.op_Implicit(-up - right);
			array3[num3 + 1] = Vector2.op_Implicit(-up + right);
			array3[num3 + 2] = Vector2.op_Implicit(up - right);
			array3[num3 + 3] = Vector2.op_Implicit(up + right);
			array5[num2] = num3;
			array5[num2 + 1] = num3 + 1;
			array5[num2 + 2] = num3 + 2;
			array5[num2 + 3] = num3 + 1;
			array5[num2 + 4] = num3 + 3;
			array5[num2 + 5] = num3 + 2;
			array4[num3] = clear;
			array4[num3 + 1] = clear;
			array4[num3 + 2] = clear;
			array4[num3 + 3] = clear;
			num3 += 4;
			num2 += 6;
		}
		return new Mesh
		{
			vertices = array,
			uv = array2,
			uv2 = array3,
			colors = array4,
			triangles = array5
		};
	}

	public static Dictionary<int, Vector3> GetSmoothNormalLookup(z_Mesh mesh)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] normals = mesh.normals;
		Dictionary<int, Vector3> dictionary = new Dictionary<int, Vector3>();
		if (normals == null || normals.Length != mesh.vertexCount)
		{
			return dictionary;
		}
		List<List<int>> commonVertices = GetCommonVertices(mesh);
		Vector3 val = Vector3.zero;
		Vector3 zero = Vector3.zero;
		foreach (List<int> item in commonVertices)
		{
			val.x = 0f;
			val.y = 0f;
			val.z = 0f;
			foreach (int item2 in item)
			{
				zero = normals[item2];
				val.x += zero.x;
				val.y += zero.y;
				val.z += zero.z;
			}
			val /= (float)Enumerable.Count(item);
			foreach (int item3 in item)
			{
				dictionary.Add(item3, val);
			}
		}
		return dictionary;
	}

	public static List<List<int>> GetCommonVertices(z_Mesh mesh)
	{
		if (commonVerticesCache.TryGetValue(mesh, out var value))
		{
			return value;
		}
		Vector3[] v = mesh.vertices;
		value = (from y in ((IEnumerable<int>)z_Util.Fill((int x) => x, v.Length)).ToLookup((Func<int, z_RndVec3>)((int x) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				return v[x];
			}))
			select y.ToList()).ToList();
		if (!commonVerticesCache.ContainsKey(mesh))
		{
			commonVerticesCache.Add(mesh, value);
		}
		else
		{
			commonVerticesCache[mesh] = value;
		}
		return value;
	}

	public static List<z_CommonEdge> GetEdges(z_Mesh m)
	{
		Dictionary<int, int> commonLookup = GetCommonVertices(m).GetCommonLookup();
		return GetEdges(m, commonLookup);
	}

	public static List<z_CommonEdge> GetEdges(z_Mesh m, Dictionary<int, int> lookup)
	{
		int[] triangles = m.GetTriangles();
		int num = triangles.Length;
		List<z_CommonEdge> list = new List<z_CommonEdge>(num);
		for (int i = 0; i < num; i += 3)
		{
			list.Add(new z_CommonEdge(triangles[i], triangles[i + 1], lookup[triangles[i]], lookup[triangles[i + 1]]));
			list.Add(new z_CommonEdge(triangles[i + 1], triangles[i + 2], lookup[triangles[i + 1]], lookup[triangles[i + 2]]));
			list.Add(new z_CommonEdge(triangles[i + 2], triangles[i], lookup[triangles[i + 2]], lookup[triangles[i]]));
		}
		return list;
	}

	public static HashSet<z_CommonEdge> GetEdgesDistinct(z_Mesh mesh, out List<z_CommonEdge> duplicates)
	{
		Dictionary<int, int> commonLookup = GetCommonVertices(mesh).GetCommonLookup();
		return GetEdgesDistinct(mesh, commonLookup, out duplicates);
	}

	private static HashSet<z_CommonEdge> GetEdgesDistinct(z_Mesh m, Dictionary<int, int> lookup, out List<z_CommonEdge> duplicates)
	{
		int[] triangles = m.GetTriangles();
		int num = triangles.Length;
		HashSet<z_CommonEdge> hashSet = new HashSet<z_CommonEdge>();
		duplicates = new List<z_CommonEdge>();
		for (int i = 0; i < num; i += 3)
		{
			z_CommonEdge item = new z_CommonEdge(triangles[i], triangles[i + 1], lookup[triangles[i]], lookup[triangles[i + 1]]);
			z_CommonEdge item2 = new z_CommonEdge(triangles[i + 1], triangles[i + 2], lookup[triangles[i + 1]], lookup[triangles[i + 2]]);
			z_CommonEdge item3 = new z_CommonEdge(triangles[i + 2], triangles[i], lookup[triangles[i + 2]], lookup[triangles[i]]);
			if (!hashSet.Add(item))
			{
				duplicates.Add(item);
			}
			if (!hashSet.Add(item2))
			{
				duplicates.Add(item2);
			}
			if (!hashSet.Add(item3))
			{
				duplicates.Add(item3);
			}
		}
		return hashSet;
	}

	public static HashSet<int> GetNonManifoldIndices(z_Mesh mesh)
	{
		HashSet<z_CommonEdge> edgesDistinct = GetEdgesDistinct(mesh, out var duplicates);
		edgesDistinct.ExceptWith(duplicates);
		return z_CommonEdge.ToHashSet(edgesDistinct);
	}

	public static Dictionary<int, List<int>> GetAdjacentVertices(z_Mesh mesh)
	{
		List<List<int>> commonVertices = GetCommonVertices(mesh);
		Dictionary<int, int> commonLookup = commonVertices.GetCommonLookup();
		List<z_CommonEdge> list = GetEdges(mesh, commonLookup).ToList();
		List<List<int>> list2 = new List<List<int>>();
		for (int i = 0; i < Enumerable.Count(commonVertices); i++)
		{
			list2.Add(new List<int>());
		}
		for (int j = 0; j < list.Count; j++)
		{
			list2[list[j].cx].Add(list[j].y);
			list2[list[j].cy].Add(list[j].x);
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (int item in mesh.GetTriangles().Distinct())
		{
			dictionary.Add(item, list2[commonLookup[item]]);
		}
		return dictionary;
	}

	public static Dictionary<z_Edge, List<int>> GetAdjacentTriangles(z_Mesh m)
	{
		int num = m.GetTriangles().Length;
		if (num % 3 != 0 || num / 3 == m.vertexCount)
		{
			return new Dictionary<z_Edge, List<int>>();
		}
		Dictionary<z_Edge, List<int>> value = null;
		if (adjacentTrianglesCache.TryGetValue(m, out value))
		{
			return value;
		}
		int subMeshCount = m.subMeshCount;
		value = new Dictionary<z_Edge, List<int>>();
		for (int i = 0; i < subMeshCount; i++)
		{
			int[] indices = m.GetIndices(i);
			for (int j = 0; j < indices.Length; j += 3)
			{
				int item = j / 3;
				z_Edge key = new z_Edge(indices[j], indices[j + 1]);
				z_Edge key2 = new z_Edge(indices[j + 1], indices[j + 2]);
				z_Edge key3 = new z_Edge(indices[j + 2], indices[j]);
				if (value.TryGetValue(key, out var value2))
				{
					value2.Add(item);
				}
				else
				{
					value.Add(key, new List<int> { item });
				}
				if (value.TryGetValue(key2, out value2))
				{
					value2.Add(item);
				}
				else
				{
					value.Add(key2, new List<int> { item });
				}
				if (value.TryGetValue(key3, out value2))
				{
					value2.Add(item);
					continue;
				}
				value.Add(key3, new List<int> { item });
			}
		}
		adjacentTrianglesCache.Add(m, value);
		return value;
	}

	public static List<List<int>> GetSmoothSeamLookup(z_Mesh m)
	{
		Vector3[] normals = m.normals;
		if (normals == null)
		{
			return null;
		}
		List<List<int>> value = null;
		if (commonNormalsCache.TryGetValue(m, out value))
		{
			return value;
		}
		List<List<int>> list = (from t in GetCommonVertices(m).SelectMany((List<int> x) => ((IEnumerable<int>)x).GroupBy((Func<int, z_RndVec3>)((int i) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				return normals[i];
			})))
			where t.Count() > 1
			select t.ToList()).ToList();
		commonNormalsCache.Add(m, list);
		return list;
	}

	public static void RecalculateNormals(z_Mesh m)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		List<List<int>> smoothSeamLookup = GetSmoothSeamLookup(m);
		m.RecalculateNormals();
		if (smoothSeamLookup == null)
		{
			return;
		}
		Vector3[] normals = m.normals;
		foreach (List<int> item in smoothSeamLookup)
		{
			Vector3 val = z_Math.Average(normals, item);
			foreach (int item2 in item)
			{
				normals[item2] = val;
			}
		}
		m.normals = normals;
	}

	public static string Print(Mesh m, int maxAttributesToList = 8)
	{
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format("{0,-28}{1,-28}{2,-28}{3,-28}{4,-28}{5,-28}{6,-28}", new object[7] { "Positions", "Colors", "Tangents", "UV0", "UV2", "UV3", "UV4" }));
		stringBuilder.AppendLine($"vertices: {m.vertexCount}   triangles: {m.triangles.Length}");
		Vector3[] array = m.vertices;
		Color[] array2 = m.colors;
		Vector4[] array3 = m.tangents;
		List<Vector4> list = new List<Vector4>();
		Vector2[] array4 = m.uv2;
		List<Vector4> list2 = new List<Vector4>();
		List<Vector4> list3 = new List<Vector4>();
		m.GetUVs(0, list);
		m.GetUVs(2, list2);
		m.GetUVs(3, list3);
		if (array != null && array.Count() != m.vertexCount)
		{
			array = null;
		}
		if (array2 != null && array2.Count() != m.vertexCount)
		{
			array2 = null;
		}
		if (array3 != null && array3.Count() != m.vertexCount)
		{
			array3 = null;
		}
		if (list != null && Enumerable.Count(list) != m.vertexCount)
		{
			list = null;
		}
		if (array4 != null && array4.Count() != m.vertexCount)
		{
			array4 = null;
		}
		if (list2 != null && Enumerable.Count(list2) != m.vertexCount)
		{
			list2 = null;
		}
		if (list3 != null && Enumerable.Count(list3) != m.vertexCount)
		{
			list3 = null;
		}
		int num = m.vertexCount;
		if (maxAttributesToList > -1 && maxAttributesToList < num)
		{
			num = maxAttributesToList;
		}
		for (int i = 0; i < num; i++)
		{
			stringBuilder.AppendLine(string.Format("{0,-28}{1,-28}{2,-28}{3,-28}{4,-28}{5,-28}{6,-28}", new object[7]
			{
				(array == null) ? "null" : $"{array[i].x:F2}, {array[i].y:F2}, {array[i].z:F2}",
				(array2 == null) ? "null" : string.Format("{0:F2}, {1:F2}, {2:F2}, {3:F2}", new object[4]
				{
					array2[i].r,
					array2[i].g,
					array2[i].b,
					array2[i].a
				}),
				(array3 == null) ? "null" : string.Format("{0:F2}, {1:F2}, {2:F2}, {3:F2}", new object[4]
				{
					array3[i].x,
					array3[i].y,
					array3[i].z,
					array3[i].w
				}),
				(list == null) ? "null" : string.Format("{0:F2}, {1:F2}, {2:F2}, {3:F2}", new object[4]
				{
					list[i].x,
					list[i].y,
					list[i].z,
					list[i].w
				}),
				(array4 == null) ? "null" : $"{array4[i].x:F2}, {array4[i].y:F2}",
				(list2 == null) ? "null" : string.Format("{0:F2}, {1:F2}, {2:F2}, {3:F2}", new object[4]
				{
					list2[i].x,
					list2[i].y,
					list2[i].z,
					list2[i].w
				}),
				(list3 == null) ? "null" : string.Format("{0:F2}, {1:F2}, {2:F2}, {3:F2}", new object[4]
				{
					list3[i].x,
					list3[i].y,
					list3[i].z,
					list3[i].w
				})
			}));
		}
		int num2 = m.triangles.Length;
		if (maxAttributesToList > -1 && maxAttributesToList * 3 < num2)
		{
			num2 = maxAttributesToList * 3;
		}
		for (int j = 0; j < num2; j += 3)
		{
			stringBuilder.AppendLine($"{m.triangles[j]}, {m.triangles[j + 1]}, {m.triangles[j + 2]}");
		}
		return stringBuilder.ToString();
	}

	static z_MeshUtility()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
