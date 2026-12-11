using UnityEngine;

public class PipeFx : MonoBehaviour
{
	public enum PIPE_TYPE
	{
		SMOKE_IDLE,
		FIRST_BOOST,
		SECOND_BOOST,
		PERFUME_BOOST
	}

	public PIPE_TYPE type;

	private ParticleSystem m_particleSys;

	public void Play()
	{
		m_particleSys.Play(true);
	}

	public void Stop()
	{
		m_particleSys.Stop(true, (ParticleSystemStopBehavior)1);
	}

	private void Awake()
	{
		m_particleSys = ((Component)this).GetComponent<ParticleSystem>();
	}
}
