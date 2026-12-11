using UnityEngine;

namespace AssetBundles;

public class Utility
{
	public const string AssetBundlesOutputPath = "AssetBundles";

	public const string AssetBundlesStreamingAssetsPath = "";

	public static string GetPlatformName()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetPlatformForAssetBundles(Application.platform);
	}

	private static string GetPlatformForAssetBundles(RuntimePlatform platform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		if ((int)platform <= 11)
		{
			if ((int)platform <= 2)
			{
				if ((int)platform == 1)
				{
					return "OSX";
				}
				if ((int)platform == 2)
				{
					return "Windows";
				}
			}
			else
			{
				if ((int)platform == 8)
				{
					return "iOS";
				}
				if ((int)platform == 11)
				{
					return "Android";
				}
			}
		}
		else if ((int)platform <= 17)
		{
			if ((int)platform == 13)
			{
				return "Linux";
			}
			if ((int)platform == 17)
			{
				return "WebGL";
			}
		}
		else if ((int)platform == 25 || (int)platform == 27 || (int)platform == 32)
		{
			return ((object)platform/*cast due to constrained. prefix*/).ToString();
		}
		return null;
	}
}
