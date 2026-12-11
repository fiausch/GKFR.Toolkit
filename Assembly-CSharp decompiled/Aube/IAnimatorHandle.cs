using System;
using Aube.AnimatorData;
using UnityEngine;

namespace Aube;

public interface IAnimatorHandle
{
	float Speed { get; set; }

	AnimatorUpdateMode UpdateType { get; set; }

	Animator Animator { get; set; }

	bool IsPlaying(State state);

	void Release();

	bool GetBool(BoolParam param);

	float GetFloat(FloatParam param);

	int GetInteger(IntegerParam param);

	void SetBool(BoolParam param, bool value);

	void SetFloat(FloatParam param, float value);

	void SetInteger(IntegerParam param, int value);

	void SetTrigger(TriggerParam param);

	void ResetTrigger(TriggerParam param);

	RuntimeAnimatorController GetController();

	void SetController(RuntimeAnimatorController controller);

	void RegisterStateEventListener(Action<StateAnimEvent.Event, Animator, AnimatorStateInfo, int> method, State stateTag, bool register);
}
