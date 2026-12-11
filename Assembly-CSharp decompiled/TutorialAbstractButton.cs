using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class TutorialAbstractButton : MonoBehaviour
{
	protected MenuHDTutorial m_menu;

	public BetterButton Button { get; private set; }

	public virtual void Init(MenuHDTutorial menu)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		m_menu = menu;
		Button = ((Component)this).GetComponent<BetterButton>();
		((UnityEvent)Button.SelectAction).AddListener((UnityAction)OnSelect);
		((UnityEvent)((Button)Button).onClick).AddListener((UnityAction)OnSubmit);
	}

	protected abstract void OnSelect();

	protected abstract void OnSubmit();
}
