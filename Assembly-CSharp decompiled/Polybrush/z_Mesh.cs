using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Polybrush;

public class z_Mesh
{
	public string name = "";

	public Vector3[] vertices;

	public Vector3[] normals;

	public Color32[] colors;

	public Vector4[] tangents;

	public List<Vector4> uv0;

	public List<Vector4> uv1;

	public List<Vector4> uv2;

	public List<Vector4> uv3;

	private int _subMeshCount;

	private int[] triangles;

	private int[][] indices;

	private MeshTopology[] meshTopology = new MeshTopology[1];

	public int subMeshCount
	{
		get
		{
			return _subMeshCount;
		}
		set
		{
			int[][] destinationArray = new int[value][];
			MeshTopology[] destinationArray2 = new MeshTopology[value];
			if (indices != null)
			{
				Array.Copy(indices, 0, destinationArray, 0, _subMeshCount);
			}
			Array.Copy(meshTopology, 0, destinationArray2, 0, _subMeshCount);
			indices = destinationArray;
			meshTopology = destinationArray2;
			_subMeshCount = value;
		}
	}

	public int vertexCount
	{
		get
		{
			if (vertices == null)
			{
				return 0;
			}
			return vertices.Length;
		}
	}

	public MeshTopology GetTopology(int index)
	{
		return meshTopology[index];
	}

	public List<Vector4> GetUVs(int index)
	{
		return index switch
		{
			0 => uv0, 
			1 => uv1, 
			2 => uv2, 
			3 => uv3, 
			_ => null, 
		};
	}

	public void SetUVs(int index, List<Vector4> uvs)
	{
		switch (index)
		{
		case 0:
			uv0 = uvs;
			break;
		case 1:
			uv1 = uvs;
			break;
		case 2:
			uv2 = uvs;
			break;
		case 3:
			uv3 = uvs;
			break;
		}
	}

	public void Clear()
	{
		subMeshCount = 0;
		vertices = null;
		normals = null;
		colors = null;
		tangents = null;
		uv0 = null;
		uv1 = null;
		uv2 = null;
		uv3 = null;
	}

	public int[] GetTriangles()
	{
		if (triangles == null)
		{
			triangles = indices.SelectMany((int[] x) => x).ToArray();
		}
		return triangles;
	}

	public int[] GetIndices(int index)
	{
		return indices[index];
	}

	public void SetTriangles(int[] triangles, int index)
	{
		indices[index] = triangles;
	}

	public void RecalculateNormals()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] array = new Vector3[vertexCount];
		int[] array2 = new int[vertexCount];
		int[] array3 = triangles;
		for (int i = 0; i < array3.Length; i += 3)
		{
			int num = array3[i];
			int num2 = array3[i + 1];
			int num3 = array3[i + 2];
			Vector3 val = z_Math.Normal(vertices[num], vertices[num2], vertices[num3]);
			array[num].x += val.x;
			array[num2].x += val.x;
			array[num3].x += val.x;
			array[num].y += val.y;
			array[num2].y += val.y;
			array[num3].y += val.y;
			array[num].z += val.z;
			array[num2].z += val.z;
			array[num3].z += val.z;
			array2[num]++;
			array2[num2]++;
			array2[num3]++;
		}
		for (int j = 0; j < vertexCount; j++)
		{
			normals[j].x = array[j].x * (float)array2[j];
			normals[j].y = array[j].y * (float)array2[j];
			normals[j].z = array[j].z * (float)array2[j];
		}
	}

	public void ApplyAttributesToUnityMesh(Mesh m, z_MeshChannel attrib = z_MeshChannel.All)
	{
		if (attrib == z_MeshChannel.All)
		{
			m.vertices = vertices;
			m.normals = normals;
			m.colors32 = colors;
			m.tangents = tangents;
			m.SetUVs(0, uv0);
			m.SetUVs(1, uv1);
			m.SetUVs(2, uv2);
			m.SetUVs(3, uv3);
			return;
		}
		if ((attrib & z_MeshChannel.Null) > z_MeshChannel.Null)
		{
			m.vertices = vertices;
		}
		if ((attrib & z_MeshChannel.Normal) > z_MeshChannel.Null)
		{
			m.normals = normals;
		}
		if ((attrib & z_MeshChannel.Color) > z_MeshChannel.Null)
		{
			m.colors32 = colors;
		}
		if ((attrib & z_MeshChannel.Tangent) > z_MeshChannel.Null)
		{
			m.tangents = tangents;
		}
		if ((attrib & z_MeshChannel.UV0) > z_MeshChannel.Null)
		{
			m.SetUVs(0, uv0);
		}
		if ((attrib & z_MeshChannel.UV2) > z_MeshChannel.Null)
		{
			m.SetUVs(1, uv1);
		}
		if ((attrib & z_MeshChannel.UV3) > z_MeshChannel.Null)
		{
			m.SetUVs(2, uv2);
		}
		if ((attrib & z_MeshChannel.UV4) > z_MeshChannel.Null)
		{
			m.SetUVs(3, uv3);
		}
	}
}
