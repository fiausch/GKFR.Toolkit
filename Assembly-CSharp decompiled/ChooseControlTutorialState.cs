using UnityEngine;

public class ChooseControlTutorialState : IGTutorialState
{
	public void Start()
	{
		DisablePanelOnTouch = false;
	}

	public void OnSelectGyro()
	{
		Singleton<GameOptionManager>.Instance.SetInputType(E_InputType.Gyroscopic, pSave: true);
		GameMode.OnSuccess();
		((Component)this).gameObject.SetActive(false);
	}

	public void OnSelectTouch()
	{
		Singleton<GameOptionManager>.Instance.SetInputType(E_InputType.Touched, pSave: true);
		GameMode.OnSuccess();
		((Component)this).gameObject.SetActive(false);
	}

	public override void OnDisable()
	{
		base.OnDisable();
		Time.timeScale = 1f;
	}
}
