using System;
using System.Collections;
using Aube.Relays;
using UnityEngine;

namespace Aube;

public abstract class GameMode : MonoBehaviour
{
	public abstract class InitParam : PoolManager.IObject
	{
		public virtual void Reset()
		{
		}
	}

	protected HsmState.Machine m_stateMachine;

	protected InitParam m_param;

	public IRelayLink<object, HsmState, HsmState> GameStateRelay => m_stateMachine.StateRelay;

	public GameState GameState => m_stateMachine.CurrentState as GameState;

	public InitParam Param
	{
		get
		{
			return m_param;
		}
		set
		{
			if (value != m_param)
			{
				PoolManager.Release(ref m_param);
				m_param = value;
			}
		}
	}

	public static T GetInstance<T>() where T : GameMode
	{
		return Singleton<GameManager>.Instance.GetGameMode<T>();
	}

	public T GetGameState<T>() where T : GameState
	{
		return GameState as T;
	}

	public T FindStateInStack<T>() where T : GameState
	{
		return FindStateInStack(typeof(T)) as T;
	}

	public GameState FindStateInStack(Type state)
	{
		return m_stateMachine.FindStateInStack(state) as GameState;
	}

	public abstract IEnumerator OnLoadStarted(ISceneDesc scene, InitParam param);

	public abstract IEnumerator OnSceneLoaded(ISceneDesc scene, InitParam param);

	public void ProcessMessage(HsmMessage message)
	{
		m_stateMachine.ProcessMessage(message);
	}

	public void RequestGameState<T>(HsmState.InitParam param = null) where T : GameState
	{
		m_stateMachine.ProcessMessage(HsmMessageState.Create(typeof(T), param));
	}

	public void RequestGameState(Type state, HsmState.InitParam param = null)
	{
		m_stateMachine.ProcessMessage(HsmMessageState.Create(state, param));
	}

	public virtual void StartGame(ISceneDesc scene, InitParam param)
	{
		((Behaviour)this).enabled = true;
	}

	public virtual void StopGame()
	{
		m_stateMachine.Clear();
		((Behaviour)this).enabled = false;
	}

	protected virtual void Awake()
	{
		((Behaviour)this).enabled = false;
		m_stateMachine = new HsmState.Machine(((Component)this).gameObject, FormatLog, GetLogContext);
		m_stateMachine.LogEnabled = GamePreferences.LogGameState.Value;
		GamePreferences.LogGameState.RegisterCommandListener(OnLogActivationChanged, register: true);
	}

	protected virtual void Update()
	{
		m_stateMachine.Update(Time.deltaTime);
	}

	protected virtual void OnDestroy()
	{
		GamePreferences.LogGameState.RegisterCommandListener(OnLogActivationChanged, register: false);
		Param = null;
	}

	protected virtual void OnDrawGizmos()
	{
		m_stateMachine?.OnDrawGizmos();
	}

	protected virtual void OnDrawGizmosSelected()
	{
		m_stateMachine?.OnDrawGizmosSelected();
	}

	protected void OnLogActivationChanged(ConsoleCommand.Parameters parameters)
	{
		parameters.GetValue<bool>(1, out var value);
		m_stateMachine.LogEnabled = value;
	}

	protected string FormatLog(string message)
	{
		return message;
	}

	protected Object GetLogContext()
	{
		return (Object)(object)this;
	}
}
