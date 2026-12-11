using UnityEngine;

namespace Aube;

public abstract class GameState : HsmState
{
	private GameMode m_owner;

	protected override void SetDefaultValues()
	{
		base.SetDefaultValues();
		m_owner = null;
	}

	protected T GetGameMode<T>() where T : GameMode
	{
		return m_owner as T;
	}

	protected override bool Init(InitParam param)
	{
		if (base.Init(param))
		{
			object owner = Owner;
			m_owner = ((GameObject)((owner is GameObject) ? owner : null)).GetComponent<GameMode>();
		}
		return (Object)(object)m_owner != (Object)null;
	}
}
