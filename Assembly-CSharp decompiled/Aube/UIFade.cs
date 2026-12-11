using UnityEngine;

namespace Aube;

public class UIFade : UIPageBase
{
	private bool m_isAnimFinished = true;

	[SerializeField]
	private Animator m_animator;

	[SerializeField]
	private string m_fadeInTrigger = "Fade In";

	[SerializeField]
	private string m_fadeOutTrigger = "Fade Out";

	public bool LoadingController(SceneLoader.Event evt)
	{
		switch (evt)
		{
		case SceneLoader.Event.STARTED:
		case SceneLoader.Event.GAME_LOADED:
			switch (GetPageState())
			{
			case PageState.HIDDEN:
			case PageState.DISAPPEAR:
				Show(value: true);
				return false;
			case PageState.APPEAR:
				return false;
			case PageState.VISIBLE:
				return true;
			}
			break;
		case SceneLoader.Event.UNLOAD:
		case SceneLoader.Event.LOADING_FINISHED:
			Show(value: false);
			return true;
		}
		return true;
	}

	public void SetVisible()
	{
		SetPageState(PageState.VISIBLE);
	}

	protected override void Awake()
	{
		base.Awake();
		RegisterStateListener(OnPageStateChange, register: true);
	}

	protected void FadeIn()
	{
		m_isAnimFinished = false;
		m_animator.SetTrigger(m_fadeInTrigger);
	}

	protected void FadeOut()
	{
		m_isAnimFinished = false;
		m_animator.SetTrigger(m_fadeOutTrigger);
	}

	protected void OnFadeAnimFinished()
	{
		m_isAnimFinished = true;
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override bool UpdateTransition(PageTransition transition)
	{
		return !m_isAnimFinished;
	}

	private void OnDestroy()
	{
		RegisterStateListener(OnPageStateChange, register: false);
	}

	private void OnPageStateChange(UIPageBase page)
	{
		switch (GetPageState())
		{
		case PageState.APPEAR:
			FadeOut();
			break;
		case PageState.DISAPPEAR:
			FadeIn();
			break;
		}
	}
}
