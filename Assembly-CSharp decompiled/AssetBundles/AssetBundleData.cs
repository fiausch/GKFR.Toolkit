using System;
using UnityEngine;

namespace AssetBundles;

public class AssetBundleData
{
	public const string DOWNLOAD_CANCELED = "Canceled";

	public AssetBundle m_AssetBundle;

	public int m_ReferencedCount;

	public int m_InternalReferencedCount;

	public bool m_IsLoading;

	public string m_DownloadError;

	internal bool m_IsFullyLoaded;

	internal bool m_KeepLoaded;

	internal event Action unload;

	internal void OnUnload()
	{
		if ((Object)(object)m_AssetBundle != (Object)null)
		{
			m_AssetBundle.Unload(false);
		}
		if (unload != null)
		{
			unload();
		}
	}

	public AssetBundleData()
	{
		m_AssetBundle = null;
		m_ReferencedCount = 1;
		m_IsLoading = true;
		m_IsFullyLoaded = false;
		m_DownloadError = null;
	}

	public static bool IsLoaded(AssetBundleData data, out string downloadError)
	{
		if (data == null)
		{
			downloadError = "Canceled";
			return false;
		}
		downloadError = data.m_DownloadError;
		if (!data.m_IsLoading)
		{
			return data.m_DownloadError == null;
		}
		return false;
	}
}
