using UnityEngine;

namespace GraphicDNA.MassiveVegetation;

public static class MethodExtenders
{
	public static bool IsNull(this Object pSrc)
	{
		return pSrc == null;
	}
}
