using Aube.Relays;
using UnityEngine;

namespace Aube;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static Relay<bool> m_instantiateRelay = new Relay<bool>();

	private static T s_instance = default;

	public static T Instance => s_instance;

	public static bool IsInstanced => (Object)(object)s_instance != (Object)null;

	public static IRelayLink<bool> InstantiateRelay => m_instantiateRelay;

	protected virtual void Awake()
	{
		if (!IsInstanced)
		{
			s_instance = (T)(object)((this is T) ? this : null);
			if ((Object)(object)((Component)this).transform.parent == (Object)null)
			{
				Object.DontDestroyOnLoad((Object)(object)this);
			}
		}
		if ((Object)(object)s_instance != (Object)(object)this)
		{
			Log.Error($"{((object)this).GetType().Name}: already instanced -> destroying {((Object)this).name}");
			Object.Destroy((Object)(object)this);
		}
		else
		{
			m_instantiateRelay.Dispatch(t: true);
		}
	}

	protected virtual void OnDestroy()
	{
		if ((Object)(object)s_instance == (Object)(object)this)
		{
			m_instantiateRelay.Dispatch(t: false);
			s_instance = default;
		}
	}

	protected virtual void OnApplicationQuit()
	{
	}
}
