using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using AssetBundles;
using UnityEngine;
using UnityEngine.Serialization;

namespace Aube;

[Serializable]
public class ResourcePointer : ISerializationCallbackReceiver, IEquatable<ResourcePointer>
{
	public delegate void LoadDelegate(ResourcePointer resource);

	public enum State
	{
		IDLE,
		LOADING
	}

	public class InstanceComparer : IEqualityComparer<ResourcePointer>
	{
		public bool Equals(ResourcePointer x, ResourcePointer y)
		{
			return x == y;
		}

		public int GetHashCode(ResourcePointer obj)
		{
			return RuntimeHelpers.GetHashCode(obj);
		}
	}

	protected const string RESOURCE_FOLDER = "Resources/";

	[NonSerialized]
	protected Object m_resource;

	[NonSerialized]
	protected State m_state;

	[SerializeField]
	private string m_bundle;

	[SerializeField]
	private string m_guid;

	[SerializeField]
	[FormerlySerializedAs("m_name")]
	private string m_path;

	[NonSerialized]
	private string m_name;

	public virtual Type ResourceType => typeof(Object);

	public string Bundle => m_bundle;

	public string Path => m_path;

	public string Name => m_name ?? (m_name = GetFileName(m_path));

	public string Identifier => m_guid ?? "null";

	public bool IsLoaded => m_resource != (Object)null;

	public bool IsValid
	{
		get
		{
			if (!string.IsNullOrEmpty(m_path))
			{
				if (string.IsNullOrEmpty(m_bundle))
				{
					return m_path.IndexOf("Resources/") >= 0;
				}
				return true;
			}
			return false;
		}
	}

	public Object Resource
	{
		get
		{
			return m_resource;
		}
		protected set
		{
			if (m_resource != value)
			{
				Object resource = m_resource;
				m_resource = value;
				OnResourceChanged(resource, m_resource);
			}
		}
	}

	protected bool IsEditorMode => false;

	public static string GetFileName(string path)
	{
		if (path == null)
		{
			return path;
		}
		return System.IO.Path.GetFileNameWithoutExtension(path);
	}

	public ResourcePointer(ResourcePointer other)
	{
		if (other != null)
		{
			CopyFrom(other);
		}
	}

	public ResourcePointer(string bundle = null, string path = null)
	{
		if (!string.IsNullOrEmpty(bundle) && !string.IsNullOrEmpty(path))
		{
			m_bundle = bundle;
			m_path = path;
		}
	}

	public void CopyTo(ResourcePointer other)
	{
		other.CopyFrom(this);
	}

	public virtual void CopyFrom(ResourcePointer other)
	{
		m_bundle = other.m_bundle;
		m_path = other.m_path;
		m_guid = other.m_guid;
		m_name = other.m_name;
		Resource = other.m_resource;
	}

	public virtual void Clear()
	{
		m_bundle = null;
		m_path = null;
		m_guid = null;
		m_name = null;
		Unload();
	}

	public virtual void LoadAsync(LoadDelegate callback = null)
	{
		if (Singleton<ResourceManager>.IsInstanced && Resource == (Object)null)
		{
			Singleton<ResourceManager>.Instance.StartJob(LoadAsyncCoroutine(callback));
		}
		else
		{
			callback?.Invoke(this);
		}
	}

	public virtual IEnumerator LoadAsyncCoroutine(LoadDelegate callback = null)
	{
		m_state = State.LOADING;
		if (!string.IsNullOrEmpty(Path))
		{
			if ((Object)(object)Singleton<ResourceManager>.Instance != (Object)null && !Singleton<ResourceManager>.Instance.IsInitialized)
			{
				yield return (object)new WaitUntil((Func<bool>)(() => Singleton<ResourceManager>.Instance.IsInitialized));
				if (m_state == State.IDLE)
				{
					yield break;
				}
			}
			bool isBehaviour = typeof(MonoBehaviour).IsAssignableFrom(ResourceType);
			Type type = (isBehaviour ? typeof(GameObject) : ResourceType);
			Object val = null;
			bool flag = false;
			if (string.IsNullOrEmpty(Bundle))
			{
				string text = Path;
				int num = Path.IndexOf("Resources/");
				if (num >= 0)
				{
					num += "Resources/".Length;
					if (num <= text.Length)
					{
						int num2 = Path.LastIndexOf('.');
						int length = ((num2 < num) ? (Path.Length - num) : (num2 - num));
						text = Path.Substring(num, length);
					}
					ResourceRequest request = Resources.LoadAsync(text);
					yield return request;
					if (m_state == State.IDLE)
					{
						yield break;
					}
					val = ((request != null) ? request.asset : null);
					flag = true;
				}
			}
			if (!flag)
			{
				AssetBundleLoadAssetOperation request2 = AssetBundleManager.LoadAssetAsync(Bundle, Path, type);
				yield return request2;
				if (m_state == State.IDLE)
				{
					yield break;
				}
				val = request2?.GetAsset<Object>();
			}
			if (isBehaviour)
			{
				GameObject val2 = (GameObject)(object)((val is GameObject) ? val : null);
				Resource = (Object)(object)(((Object)(object)val2 != (Object)null) ? val2.GetComponent(ResourceType) : null);
			}
			else if (val != (Object)null)
			{
				Resource = val;
			}
			else
			{
				Log.Error($"{GetType().Name}: no resource loaded (Bundle:{Bundle}, Name:{Name})");
			}
		}
		m_state = State.IDLE;
		callback?.Invoke(this);
	}

	public virtual void OnAfterDeserialize()
	{
	}

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void Unload()
	{
		Resource = null;
		m_state = State.IDLE;
	}

	public bool Equals(ResourcePointer other)
	{
		if (other == null)
		{
			return false;
		}
		return string.Equals(m_guid, other.m_guid);
	}

	public override bool Equals(object other)
	{
		return Equals(other as ResourcePointer);
	}

	public override int GetHashCode()
	{
		return Math.GenerateHashCode(m_bundle, m_path);
	}

	public override string ToString()
	{
		return m_bundle + "\\" + m_path;
	}

	protected virtual void OnResourceChanged(Object previous, Object current)
	{
	}
}
