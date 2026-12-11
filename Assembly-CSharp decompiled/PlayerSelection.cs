using System;
using Aube;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct PlayerSelection(Toggle t, Selectable b) : IEquatable<PlayerSelection>
{
	public Toggle tab = t;

	public Selectable button = b;

	public bool Equals(PlayerSelection other)
	{
		if ((Object)(object)tab == (Object)(object)other.tab)
		{
			return (Object)(object)button == (Object)(object)other.button;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Aube.Math.GenerateHashCode(tab, button);
	}
}
