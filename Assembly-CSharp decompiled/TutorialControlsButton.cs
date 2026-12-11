using TMPro;
using UnityEngine;

public class TutorialControlsButton : TutorialAbstractButton
{
	public TutorialItem.CONTROLS_TYPE Type { get; set; }

	public TextMeshProUGUI Label { get; private set; }

	public override void Init(MenuHDTutorial menu)
	{
		base.Init(menu);
		Label = ((Component)this).GetComponentInChildren<TextMeshProUGUI>();
	}

	protected override void OnSelect()
	{
		m_menu.OnSelectControlsItem(Type);
	}

	protected override void OnSubmit()
	{
		m_menu.OnSubmitControls();
	}
}
