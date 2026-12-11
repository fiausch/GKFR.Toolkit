using UnityEngine;

public class DirecTactTutorialState : IGTutorialState
{
	public Animation ControlsAnim;

	public override void OnEnable()
	{
		Singleton<GameOptionManager>.Instance.SetInputType(E_InputType.Touched, pSave: false);
		base.OnEnable();
		Animation controlsAnim = ControlsAnim;
		if (controlsAnim != null)
		{
			controlsAnim.Play();
		}
	}

	public override void OnDisable()
	{
		Animation controlsAnim = ControlsAnim;
		if (controlsAnim != null)
		{
			controlsAnim.Stop();
		}
		base.OnDisable();
	}
}
