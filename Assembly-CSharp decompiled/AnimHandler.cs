using UnityEngine;

public class AnimHandler : MonoBehaviour
{
	public void Start_Drift(AnimationEvent animEvent)
	{
		((Component)((Component)this).transform.parent).GetComponentInChildren<Kart>().CurrentJumpState = Kart.JumpState.LANDING;
	}

	public void Start_Descending(AnimationEvent animEvent)
	{
		((Component)((Component)this).transform.parent).GetComponentInChildren<Kart>().CurrentJumpState = Kart.JumpState.DESCENDING;
	}
}
