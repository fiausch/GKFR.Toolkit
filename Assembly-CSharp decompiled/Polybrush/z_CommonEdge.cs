using System;
using System.Collections.Generic;

namespace Polybrush;

public struct z_CommonEdge : IEquatable<z_CommonEdge>
{
	public z_Edge edge;

	public z_Edge common;

	public int x => edge.x;

	public int y => edge.y;

	public int cx => common.x;

	public int cy => common.y;

	public z_CommonEdge(int _x, int _y, int _cx, int _cy)
	{
		edge = new z_Edge(_x, _y);
		common = new z_Edge(_cx, _cy);
	}

	public bool Equals(z_CommonEdge b)
	{
		return common.Equals(b.common);
	}

	public override bool Equals(object b)
	{
		if (b is z_CommonEdge)
		{
			return common.Equals(((z_CommonEdge)b).common);
		}
		return false;
	}

	public static bool operator ==(z_CommonEdge a, z_CommonEdge b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(z_CommonEdge a, z_CommonEdge b)
	{
		return !a.Equals(b);
	}

	public override int GetHashCode()
	{
		return common.GetHashCode();
	}

	public override string ToString()
	{
		return string.Format("{{ {{{0}:{1}}}, {{{2}:{3}}} }}", new object[4] { edge.x, common.x, edge.y, common.y });
	}

	public static List<int> ToList(IEnumerable<z_CommonEdge> edges)
	{
		List<int> list = new List<int>();
		foreach (z_CommonEdge edge in edges)
		{
			list.Add(edge.edge.x);
			list.Add(edge.edge.y);
		}
		return list;
	}

	public static HashSet<int> ToHashSet(IEnumerable<z_CommonEdge> edges)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (z_CommonEdge edge in edges)
		{
			hashSet.Add(edge.edge.x);
			hashSet.Add(edge.edge.y);
		}
		return hashSet;
	}
}
