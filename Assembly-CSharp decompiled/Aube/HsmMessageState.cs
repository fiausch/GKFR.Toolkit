using System;

namespace Aube;

public class HsmMessageState : HsmMessage
{
	public HsmState.InitParam Param { get; protected set; }

	public Type State { get; protected set; }

	public static HsmMessageState Create(Type state, HsmState.InitParam param = null, ResultDelegate resultCallback = null)
	{
		HsmMessageState hsmMessageState = PoolManager.Acquire<HsmMessageState>();
		hsmMessageState.Setup(state, param, resultCallback);
		return hsmMessageState;
	}

	public static HsmMessageState Create(HsmMessageState other, ResultDelegate resultCallback = null)
	{
		HsmMessageState hsmMessageState = PoolManager.Acquire<HsmMessageState>();
		hsmMessageState.Setup(other.State, other.Param, resultCallback);
		return hsmMessageState;
	}

	public static void Release(ref HsmMessageState instance)
	{
		Release(instance);
		instance = null;
	}

	public static void Release(HsmMessageState instance)
	{
		if (instance != null)
		{
			PoolManager.Release(instance.Param);
			PoolManager.Release(instance);
		}
	}

	public HsmMessageState()
	{
		Reset();
	}

	public HsmMessageState(Type state, HsmState.InitParam param = null, ResultDelegate resultCallback = null)
	{
		Setup(state, param, resultCallback);
	}

	public override string GetDescription()
	{
		return base.GetDescription() + "(state: " + ((State != null) ? State.Name : "null") + ")";
	}

	public override bool OnProcessed(object receiver, bool processed)
	{
		if (!processed)
		{
			PoolManager.Release(Param);
			Param = null;
		}
		return base.OnProcessed(receiver, processed);
	}

	public bool IsStateType<T>()
	{
		return typeof(T).IsAssignableFrom(State);
	}

	public override void Reset()
	{
		base.Reset();
		Setup(null, null, null);
	}

	protected void Setup(Type state, HsmState.InitParam param, ResultDelegate resultCallback)
	{
		m_options = MessageOptions.REQUIRE_RECEIVER;
		m_resultCallback = resultCallback;
		State = state;
		Param = param;
	}
}
