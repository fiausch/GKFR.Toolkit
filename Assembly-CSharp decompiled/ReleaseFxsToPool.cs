using Aube;
using UnityEngine;

public class ReleaseFxsToPool : MonoBehaviour
{
	public void OnParticleSystemStopped()
	{
		Aube.Singleton<GKResourcesManager>.Instance.ReleaseInstance(((Component)this).gameObject);
	}
}
