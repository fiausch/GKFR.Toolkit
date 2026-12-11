using UnityEngine;

namespace Aube;

public abstract class MonoBehaviourCustomUpdate : MonoBehaviour, CustomUpdateManager.ICustomUpdate
{
	private CustomUpdateManager.ICustomUpdateHandle m_handle;

	private bool m_isRegistered;

	public virtual bool HasCustomUpdate(CustomUpdateManager.UpdateMode mode)
	{
		return mode == CustomUpdateManager.UpdateMode.DEFAULT;
	}

	public virtual void CustomUpdate()
	{
	}

	public virtual void CustomLateUpdate()
	{
	}

	public virtual void CustomFixedUpdate()
	{
	}

	protected virtual void OnDisable()
	{
		if (m_handle != null && m_isRegistered)
		{
			GameManager instance = Singleton<GameManager>.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				instance.CustomUpdateManager.UnregisterCustomUpdate(m_handle);
			}
			m_isRegistered = false;
		}
	}

	protected virtual void OnEnable()
	{
		if (m_handle != null && !m_isRegistered)
		{
			Singleton<GameManager>.Instance.CustomUpdateManager.RegisterCustomUpdate(m_handle);
			m_isRegistered = true;
		}
	}

	protected virtual void Start()
	{
		m_handle = Singleton<GameManager>.Instance.CustomUpdateManager.CreateCustomUpdate(this);
		Singleton<GameManager>.Instance.CustomUpdateManager.RegisterCustomUpdate(m_handle);
		m_isRegistered = true;
	}
}
