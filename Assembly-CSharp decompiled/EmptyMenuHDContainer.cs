public class EmptyMenuHDContainer : MenuHDContainer
{
	public override void Enter(bool previous = false)
	{
	}

	public override void Exit()
	{
	}

	public override void OnSubmitAction(int playerId)
	{
	}

	public override void OnCancelAction(int playerId)
	{
	}

	public override void OnPauseAction(int playerId)
	{
	}

	public override void OnSecondaryAction(int playerId)
	{
	}

	public override void OnTertiaryAction(int playerId)
	{
	}

	public override void OnPopupAction(int playerId)
	{
	}

	protected override void OnAskNextMenu(PAGE nextPage, AbstractMenuHD askingMenu)
	{
	}

	protected override void OnAskPreviousMenu(AbstractMenuHD askingMenu)
	{
	}
}
