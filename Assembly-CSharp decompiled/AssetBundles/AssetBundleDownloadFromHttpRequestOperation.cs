using System;
using UnityEngine;
using UnityEngine.Networking;

namespace AssetBundles;

public class AssetBundleDownloadFromHttpRequestOperation : AssetBundleDownloadOperation
{
	private UnityWebRequest m_Uwr;

	private string m_Url;

	protected override bool downloadIsDone
	{
		get
		{
			if (m_Uwr != null)
			{
				return m_Uwr.isDone;
			}
			return true;
		}
	}

	public AssetBundleDownloadFromHttpRequestOperation(string assetBundleName, UnityWebRequest uwr)
		: base(assetBundleName)
	{
		if (uwr == null)
		{
			throw new ArgumentNullException("uwr");
		}
		m_Url = uwr.url;
		m_Uwr = uwr;
		assetBundle = new AssetBundleData();
	}

	protected override void FinishDownload()
	{
		error = m_Uwr.error;
		if (string.IsNullOrEmpty(error))
		{
			AssetBundle content = DownloadHandlerAssetBundle.GetContent(m_Uwr);
			if ((Object)(object)content == (Object)null)
			{
				error = $"{assetBundleName} is not a valid asset bundle.";
			}
			else
			{
				assetBundle.m_AssetBundle = content;
			}
			m_Uwr.Dispose();
			m_Uwr = null;
		}
	}

	public override string GetSourceURL()
	{
		return m_Url;
	}
}
