using System;
using UnityEngine;

[Serializable]
public class GkAnimController
{
	private Animator _animator;

	private int _bonusParameter;

	private int _bonusState;

	private bool _canStop;

	public Animator Animator => _animator;

	public GkAnimController(Animator pAnimator)
	{
		_animator = pAnimator;
		_bonusParameter = -1;
		_bonusState = -1;
		_canStop = true;
	}

	public void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
		if (_bonusState != -1 && currentAnimatorStateInfo.fullPathHash == _bonusState && _canStop && !_animator.IsInTransition(0))
		{
			_animator.SetBool(_bonusParameter, false);
			_bonusParameter = -1;
			_bonusState = -1;
		}
	}

	public void Play(int pAnimParameter, int pAnimState, bool pCanStop)
	{
		if (_bonusState != -1 && _bonusParameter != -1)
		{
			_animator.SetBool(_bonusParameter, false);
		}
		_bonusParameter = pAnimParameter;
		_bonusState = pAnimState;
		_canStop = pCanStop;
		_animator.SetTrigger(pAnimParameter);
	}

	public void Stop(int pAnimState)
	{
		if (_bonusState == pAnimState)
		{
			_canStop = true;
		}
	}

	public void StopAll()
	{
		_canStop = true;
	}
}
