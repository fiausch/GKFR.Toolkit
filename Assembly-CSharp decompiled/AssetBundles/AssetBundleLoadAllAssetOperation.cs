using UnityEngine;

namespace AssetBundles;

public abstract class AssetBundleLoadAllAssetOperation : AssetBundleLoadOperation
{
	public abstract Object[] GetAssets();
}
