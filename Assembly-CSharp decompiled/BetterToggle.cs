using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Animator))]
public class BetterToggle : Toggle
{
	private Animator m_animator;

	protected override void Start()
	{
		((Toggle)this).Start();
		m_animator = ((Component)this).GetComponent<Animator>();
		((UnityEvent<bool>)(object)base.onValueChanged).AddListener((UnityAction<bool>)ManageAnimation);
		ManageAnimation(((Toggle)this).isOn);
	}

	private void ManageAnimation(bool active)
	{
		m_animator.SetBool("SelectionTabs_on", active);
	}
}
