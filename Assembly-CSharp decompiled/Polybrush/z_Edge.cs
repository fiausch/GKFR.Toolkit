using System;
using System.Collections.Generic;

namespace Polybrush;

public struct z_Edge(int _x, int _y) : IEquatable<z_Edge>
{
	public int x = _x;

	public int y = _y;

	public bool Equals(z_Edge p)
	{
		if (p.x != x || p.y != y)
		{
			if (p.x == y)
			{
				return p.y == x;
			}
			return false;
		}
		return true;
	}

	public override bool Equals(object b)
	{
		if (b is z_Edge)
		{
			return Equals((z_Edge)b);
		}
		return false;
	}

	public static bool operator ==(z_Edge a, z_Edge b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(z_Edge a, z_Edge b)
	{
		return !a.Equals(b);
	}

	public override int GetHashCode()
	{
		int hashCode = ((x < y) ? x : y).GetHashCode();
		int hashCode2 = ((x < y) ? y : x).GetHashCode();
		return (17 * 29 + hashCode.GetHashCode()) * 29 + hashCode2.GetHashCode();
	}

	public override string ToString()
	{
		return $"{{{{{x},{y}}}}}";
	}

	public static List<int> ToList(IEnumerable<z_Edge> edges)
	{
		List<int> list = new List<int>();
		foreach (z_Edge edge in edges)
		{
			list.Add(edge.x);
			list.Add(edge.y);
		}
		return list;
	}

	public static HashSet<int> ToHashSet(IEnumerable<z_Edge> edges)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (z_Edge edge in edges)
		{
			hashSet.Add(edge.x);
			hashSet.Add(edge.y);
		}
		return hashSet;
	}
}
