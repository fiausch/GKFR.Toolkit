public class TutorialBonusButton : TutorialAbstractButton
{
	public TutorialItem.BONUS_TYPE Type { get; set; }

	protected override void OnSelect()
	{
		m_menu.OnSelectBonusItem(Type);
	}

	protected override void OnSubmit()
	{
		m_menu.OnSubmitBonus();
	}
}
