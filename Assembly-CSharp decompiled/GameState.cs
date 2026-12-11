using UnityEngine;

public abstract class GameState : MonoBehaviour
{
	protected GameMode m_pGameMode;

	public GameMode GameMode
	{
		get
		{
			return m_pGameMode;
		}
		set
		{
			m_pGameMode = value;
		}
	}

	public GameState()
	{
	}

	public virtual void OnDestroy()
	{
	}

	public abstract void Enter();

	public abstract void Exit();

	public abstract void Update();
}
