using System;
using System.Collections;
using UnityEngine;

namespace Aube;

public abstract class UIManagerBase<ENUM, ENUM_ARRAY> : Singleton<UIManagerBase<ENUM, ENUM_ARRAY>> where ENUM : struct, IConvertible where ENUM_ARRAY : EnumArray<ENUM, UIPageResource>, new()
{
	[Serializable]
	public class InstanceArray : EnumArray<ENUM, UIPageBase>
	{
	}

	private InstanceArray m_instances = new InstanceArray();

	[SerializeField]
	private ENUM_ARRAY m_resources = new ENUM_ARRAY();

	public int Count => m_resources.Length;

	public UIPageBase GetPage(ENUM page)
	{
		return m_instances[page];
	}

	public T GetPage<T>(ENUM page) where T : UIPageBase
	{
		return m_instances[page] as T;
	}

	public virtual IEnumerator Load(ENUM page)
	{
		if ((Object)(object)m_instances[page] == (Object)null)
		{
			yield return m_resources[page].LoadAsyncCoroutine();
			if ((Object)(object)m_resources[page].Resource != (Object)null)
			{
				m_instances[page] = Singleton<ResourceManager>.Instance.AcquireInstance<UIPageBase>(m_resources[page].Resource, ((Component)this).transform, true, false);
				while (ResourceManager.GameNeedsUpdate)
				{
					yield return null;
				}
				if ((Object)(object)m_instances[page] != (Object)null)
				{
					yield return m_instances[page].OnLoad();
					Show(page, state: false);
				}
				else
				{
					m_resources[page].Unload();
				}
			}
		}
		if ((Object)(object)m_instances[page] == (Object)null)
		{
			Log.Error($"{((object)this).GetType().Name}({GetResourceName(page)}): invalid resource (missing page ?)");
		}
	}

	public virtual void Show(ENUM page, bool state)
	{
		if ((Object)(object)m_instances[page] != (Object)null)
		{
			m_instances[page].Show(state);
		}
		else if (state)
		{
			Log.Warning($"UI: unable to show {page.ToString()}");
		}
	}

	public virtual void Unload(ENUM page)
	{
		if ((Object)(object)m_instances[page] != (Object)null)
		{
			m_instances[page].OnUnload();
			Singleton<ResourceManager>.Instance.ReleaseInstance<UIPageBase>(m_instances[page], ResourceManager.ReleaseOption.DESTROY);
			m_instances[page] = null;
			m_resources[page].Unload();
		}
	}

	protected string GetResourceName(ENUM page)
	{
		return page.ToString();
	}
}
