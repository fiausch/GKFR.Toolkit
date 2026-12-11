using System.Collections.Generic;
using UnityEngine;

namespace AssetBundles;

public class AssetBundleLoadAllAssetOperationSimulation : AssetBundleLoadAllAssetOperation
{
	private Object[] m_simulatedObject;

	public AssetBundleLoadAllAssetOperationSimulation(Object[] simulatedObject)
	{
		List<Object> list = new List<Object>(simulatedObject.Length);
		for (int i = 0; i < simulatedObject.Length; i++)
		{
			list.Add(simulatedObject[i]);
		}
		m_simulatedObject = list.ToArray();
	}

	public override Object[] GetAssets()
	{
		return m_simulatedObject;
	}

	public override bool Update()
	{
		return false;
	}

	public override bool IsDone()
	{
		return true;
	}
}
