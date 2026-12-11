using System.Collections.Generic;
using UnityEngine;

namespace Aube;

public class AnimEventHandler : MonoBehaviour
{
	public delegate void AnimEventDelegate(GameObject obj, AnimationEvent evt);

	private const string SOUND_EVENT_TYPE = "Sound";

	private const string FOOTSTEP_EVENT_TYPE = "Step";

	private static Dictionary<string, AnimEventDelegate> s_builtInEventTypes = new Dictionary<string, AnimEventDelegate>();

	public static void RegisterSoundHandler(AnimEventDelegate theDelegate, bool isRegister)
	{
		RegisterBuiltInTypeHandler("Sound", theDelegate, isRegister);
	}

	public static void RegisterFootStepHandler(AnimEventDelegate theDelegate, bool isRegister)
	{
		RegisterBuiltInTypeHandler("Step", theDelegate, isRegister);
	}

	protected void Sound(AnimationEvent evt)
	{
		if (((Behaviour)this).enabled)
		{
			PlayDelegateForBuiltInType("Sound", evt);
		}
	}

	protected void Step(AnimationEvent evt)
	{
		if (((Behaviour)this).enabled)
		{
			PlayDelegateForBuiltInType("Step", evt);
		}
	}

	protected void Execute(AnimationEvent evt)
	{
		if (((Behaviour)this).enabled)
		{
			_ = GamePreferences.LogAnimEvent.Value;
			AnimEvent animEvent = evt.objectReferenceParameter as AnimEvent;
			if ((Object)(object)animEvent != (Object)null)
			{
				animEvent.Execute(((Component)this).gameObject, evt);
			}
		}
	}

	private static void RegisterBuiltInTypeHandler(string eventType, AnimEventDelegate theDelegate, bool isRegister)
	{
		AnimEventDelegate value = null;
		s_builtInEventTypes.TryGetValue(eventType, out value);
		DelegateExtensions.Register(ref value, theDelegate, isRegister);
		s_builtInEventTypes[eventType] = value;
	}

	private string GetAnimEventName(AnimationEvent evt)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		string arg = ((evt.objectReferenceParameter != (Object)null) ? evt.objectReferenceParameter.name : "null");
		AnimatorClipInfo animatorClipInfo = evt.animatorClipInfo;
		return $"param({arg}), anim({((Object)animatorClipInfo.clip).name}), time({evt.time})";
	}

	private void PlayDelegateForBuiltInType(string eventType, AnimationEvent evt)
	{
		AnimEventDelegate value = null;
		if (s_builtInEventTypes.TryGetValue(eventType, out value))
		{
			_ = GamePreferences.LogAnimEvent.Value;
			value(((Component)this).gameObject, evt);
		}
		else
		{
			Log.Warning(string.Format("No registered handler {2}, AnimEvent({0}): {1}", ((Object)this).name, GetAnimEventName(evt), this), LogTag.Animation);
		}
	}
}
