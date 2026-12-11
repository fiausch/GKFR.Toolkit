using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BetterDropdown : Dropdown
{
	public override void OnSubmit(BaseEventData eventData)
	{
		((Dropdown)this).OnSubmit(eventData);
		GkEventSystem.Current.SelectButton(eventData.selectedObject.GetComponent<Selectable>());
	}

	public override void Select()
	{
		((Selectable)this).Select();
		GkEventSystem.Current.SelectButton((Selectable)(object)this);
	}
}
