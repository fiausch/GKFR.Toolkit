using System;
using System.Collections;
using AssetBundles;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aube;

[Serializable]
public class SceneField : IEquatable<SceneField>
{
	[Serializable]
	protected class ScenePointer : ResourcePointerGeneric<Object>
	{
		public ScenePointer()
			: base((string)null, (string)null)
		{
		}
	}

	[SerializeField]
	private ScenePointer m_asset = new ScenePointer();

	public string SceneName => m_asset.Name;

	public string Path => m_asset.Path;

	public static implicit operator string(SceneField sceneField)
	{
		return sceneField.SceneName;
	}

	public IEnumerator LoadSceneAsync(LoadSceneMode mode)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(m_asset.Bundle))
		{
			AsyncOperation op = SceneManager.LoadSceneAsync(m_asset.Name, mode);
			yield return (object)new WaitUntil((Func<bool>)(() => op == null || op.isDone));
		}
		else
		{
			AssetBundleLoadOperation op2 = AssetBundleManager.LoadLevelAsync(m_asset.Bundle, m_asset.Name, (int)mode == 1);
			yield return (object)new WaitUntil((Func<bool>)(() => op2 == null || op2.IsDone()));
		}
	}

	public bool Equals(SceneField other)
	{
		if (other == null)
		{
			return false;
		}
		return m_asset.Equals(other.m_asset);
	}

	public bool Equals(Scene other)
	{
		return SceneName == other.name;
	}

	public override bool Equals(object other)
	{
		return Equals(other as SceneField);
	}

	public override int GetHashCode()
	{
		return Math.GenerateHashCode(m_asset);
	}
}
