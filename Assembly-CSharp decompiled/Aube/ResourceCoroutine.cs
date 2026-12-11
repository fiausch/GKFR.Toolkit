using System;
using System.Collections;
using UnityEngine;

namespace Aube;

public class ResourceCoroutine
{
	public IEnumerator Routine { get; private set; }

	public Coroutine Coroutine { get; private set; }

	public Action OnFinishCallback { get; private set; }

	public ResourceCoroutine(IEnumerator routine, Action finishCallback = null)
	{
		Routine = routine;
		OnFinishCallback = finishCallback;
	}

	public Coroutine Start()
	{
		Singleton<ResourceManager>.Instance.RegisterCoroutine(this, register: true);
		Coroutine = ((MonoBehaviour)Singleton<ResourceManager>.Instance).StartCoroutine(RunJob());
		return Coroutine;
	}

	public void Stop()
	{
		if (Singleton<ResourceManager>.Instance.IsJobRunning(Coroutine))
		{
			((MonoBehaviour)Singleton<ResourceManager>.Instance).StopCoroutine(Coroutine);
			Singleton<ResourceManager>.Instance.RegisterCoroutine(this, register: false);
		}
	}

	private IEnumerator RunJob()
	{
		while (ResourceManager.GameNeedsUpdate)
		{
			yield return null;
		}
		while (Routine.MoveNext())
		{
			yield return Routine.Current;
			while (ResourceManager.GameNeedsUpdate)
			{
				yield return null;
			}
		}
		Singleton<ResourceManager>.Instance.RegisterCoroutine(this, register: false);
		OnFinishCallback?.Invoke();
	}
}
