using UnityEngine;

namespace AssetBundles;

public class AssetBundleDownloadFromFileOperation : AssetBundleDownloadOperation
{
	private AssetBundleCreateRequest m_Request;

	protected override bool downloadIsDone
	{
		get
		{
			if (m_Request != null)
			{
				return ((AsyncOperation)m_Request).isDone;
			}
			return true;
		}
	}

	public AssetBundleDownloadFromFileOperation(string assetBundleName, AssetBundleCreateRequest request)
		: base(assetBundleName)
	{
		m_Request = request;
		assetBundle = new AssetBundleData();
	}

	protected override void FinishDownload()
	{
		error = null;
		AssetBundle val = m_Request.assetBundle;
		if ((Object)(object)val == (Object)null)
		{
			error = $"{assetBundleName} is not a valid asset bundle.";
		}
		else
		{
			assetBundle.m_AssetBundle = val;
		}
		m_Request = null;
	}

	public override string GetSourceURL()
	{
		return assetBundleName;
	}
}
