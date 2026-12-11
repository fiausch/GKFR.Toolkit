using System;
using System.Collections.Generic;
using UnityEngine;

namespace AssetBundles;

public class AssetBundleLoadAllAssetOperationFull : AssetBundleLoadAllAssetOperation
{
	protected string m_AssetBundleName;

	protected string m_DownloadingError;

	protected Type m_Type;

	protected AssetBundleRequest m_request;

	public AssetBundleLoadAllAssetOperationFull(string bundleName, Type type)
	{
		m_AssetBundleName = bundleName;
		m_Type = type;
	}

	public override Object[] GetAssets()
	{
		if (m_request != null && ((AsyncOperation)m_request).isDone)
		{
			List<Object> list = new List<Object>(m_request.allAssets.Length);
			for (int i = 0; i < m_request.allAssets.Length; i++)
			{
				if (m_request.allAssets[i] != (Object)null)
				{
					list.Add(m_request.allAssets[i]);
				}
			}
			return list.ToArray();
		}
		return null;
	}

	public override bool Update()
	{
		if (m_request != null)
		{
			return false;
		}
		AssetBundleData loadedAssetBundle = AssetBundleManager.GetLoadedAssetBundle(m_AssetBundleName, out m_DownloadingError);
		if (loadedAssetBundle != null)
		{
			m_request = loadedAssetBundle.m_AssetBundle.LoadAllAssetsAsync();
			return false;
		}
		if (m_DownloadingError != null)
		{
			return false;
		}
		return true;
	}

	public override bool IsDone()
	{
		if (m_request == null && m_DownloadingError != null)
		{
			if (m_DownloadingError != "Canceled")
			{
				Debug.LogError((object)m_DownloadingError);
			}
			return true;
		}
		if (m_request != null)
		{
			return ((AsyncOperation)m_request).isDone;
		}
		return false;
	}
}
