using System.Collections;
using UnityEngine;

namespace Aube;

[ExecuteInEditMode]
public class NestedPrefab : MonoBehaviour
{
	public delegate void LoadDelegate(NestedPrefab target);

	[SerializeField]
	[HideInInspector]
	private GameObject m_instance;

	private LoadDelegate m_listener;

	[SerializeField]
	private GameObject m_prefab;

	public GameObject Instance => m_instance;

	public GameObject Prefab => m_prefab;

	public void RegisterOnLoad(LoadDelegate method)
	{
		if ((Object)(object)m_instance != (Object)null)
		{
			method(this);
			return;
		}
		DelegateExtensions.Register(ref m_listener, method, register: true);
		Singleton<ResourceManager>.Instance.StartJob(Load());
	}

	protected void Awake()
	{
		if (Application.isPlaying && ((Behaviour)this).enabled && (Object)(object)m_instance == (Object)null && Singleton<ResourceManager>.IsInstanced)
		{
			Singleton<ResourceManager>.Instance.StartJob(Load());
		}
	}

	protected IEnumerator Load()
	{
		if ((Object)(object)m_prefab != (Object)null)
		{
			yield return Singleton<ResourceManager>.Instance.StartJob(Singleton<ResourceManager>.Instance.Load(m_prefab, 1));
			m_instance = Singleton<ResourceManager>.Instance.AcquireInstance(m_prefab, ((Component)this).transform);
			while (ResourceManager.GameNeedsUpdate)
			{
				yield return null;
			}
		}
		((Behaviour)this).enabled = false;
		m_listener?.Invoke(this);
		m_listener = null;
	}
}
