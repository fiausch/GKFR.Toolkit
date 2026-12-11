using UnityEngine;

public class UFOAnimation : MonoBehaviour
{
	private UFO m_pParent;

	public void Start()
	{
		m_pParent = ((Component)((Component)this).transform.parent).GetComponent<UFO>();
	}

	public void DoLeaveFinished()
	{
		if (Object.op_Implicit((Object)(object)m_pParent))
		{
			m_pParent.Leave();
		}
	}

	public void DoLaunchFinished()
	{
		if (Object.op_Implicit((Object)(object)m_pParent))
		{
			m_pParent.Idle();
		}
	}
}
