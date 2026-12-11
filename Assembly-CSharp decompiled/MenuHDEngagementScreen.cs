using Aube;
using UnityEngine;

public class MenuHDEngagementScreen : AbstractMenuHD
{
	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		LoadingManager.MustWait(mustWait: false);
		UISounds.PlayMenuMusic(active: true);
		if ((Object)(object)Aube.Singleton<ControllerManager>.Instance != (Object)null)
		{
			Aube.Singleton<ControllerManager>.Instance.EnableSingleModeForSwitchApplet = true;
		}
	}

	public override void OnSubmitAction()
	{
		AskNextMenu(PAGE.MAIN_MENU, this);
	}
}
