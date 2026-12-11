using System;
using System.Collections;
using System.Collections.Generic;
using Aube;
using UnityEngine;

public class GKResourcesManager : Aube.Singleton<GKResourcesManager>
{
	[Serializable]
	public class ResourceToInitialize
	{
		[SerializeField]
		private ResourcePointer m_objectToLoad;

		[SerializeField]
		private int m_poolSize = 1;

		public ResourcePointer ObjectToLoad => m_objectToLoad;

		public int PoolSize => m_poolSize;
	}

	public enum GKResources
	{
		PIE,
		AUTOLOCK_PIE,
		DIAMOND,
		SPRING,
		MAGIC,
		UFO,
		PIE_IMPACT,
		AUTOLOCK_PIE_IMPACT,
		DIAMOND_EXPLOSION,
		SPRING_USED,
		MAGIC_TP_IMPACT,
		MAGIC_TP_IMPACT_FAILED
	}

	[Serializable]
	private class BonusData : EnumArray<GKResources, ResourceToInitialize>
	{
	}

	private bool m_isLoaded;

	private GameObject m_currentGameObjectLoaded;

	[SerializeField]
	private BonusData m_bonusData = new BonusData();

	private Dictionary<GKResources, GameObject> m_bonusPrefab = new Dictionary<GKResources, GameObject>();

	public Dictionary<GKResources, GameObject> BonusPrefab => m_bonusPrefab;

	protected void Start()
	{
		base.Awake();
		Aube.Singleton<ResourceManager>.Instance.StartJob(Load());
	}

	public BonusEntity AcquireResource(GKResources resourceType, bool activate = true)
	{
		return ((m_bonusData[(int)resourceType].ObjectToLoad != null) ? Aube.Singleton<ResourceManager>.Instance.AcquireInstance(m_bonusPrefab[resourceType], null, create: true, activate) : null).GetComponent<BonusEntity>();
	}

	public ParticleSystem AcquireFXResource(GKResources resourceType, bool activate = true)
	{
		return ((m_bonusData[(int)resourceType].ObjectToLoad != null) ? Aube.Singleton<ResourceManager>.Instance.AcquireInstance(m_bonusPrefab[resourceType], null, create: true, activate) : null).GetComponent<ParticleSystem>();
	}

	public void ReleaseInstance(GameObject resource)
	{
		Aube.Singleton<ResourceManager>.Instance.ReleaseInstance(resource);
	}

	private IEnumerator Load()
	{
		foreach (GKResources resource in Enum.GetValues(typeof(GKResources)))
		{
			if (m_bonusData[(int)resource].ObjectToLoad != null)
			{
				m_isLoaded = false;
				m_currentGameObjectLoaded = null;
				m_bonusData[(int)resource].ObjectToLoad.LoadAsync(LoadCallback);
				yield return (object)new WaitWhile((Func<bool>)(() => !m_isLoaded));
				GameObject currentGameObjectLoaded = m_currentGameObjectLoaded;
				if (!m_bonusPrefab.ContainsKey(resource))
				{
					m_bonusPrefab.Add(resource, currentGameObjectLoaded);
				}
				yield return Aube.Singleton<ResourceManager>.Instance.Load(currentGameObjectLoaded, m_bonusData[(int)resource].PoolSize);
			}
		}
	}

	private void LoadCallback(ResourcePointer resource)
	{
		m_isLoaded = true;
		Object resource2 = resource.Resource;
		m_currentGameObjectLoaded = (GameObject)(object)((resource2 is GameObject) ? resource2 : null);
	}
}
