using System;
using System.Collections;
using UnityEngine;

namespace Aube;

public class UIPageBase : MonoBehaviour
{
	public enum PageState
	{
		HIDDEN,
		APPEAR,
		VISIBLE,
		DISAPPEAR
	}

	public enum PageTransition
	{
		APPEAR = 1,
		DISAPPEAR = 3
	}

	public delegate void StateDelegate(UIPageBase page);

	private PageState m_pageState;

	private StateDelegate m_stateListener;

	public bool IsActive => m_pageState != PageState.HIDDEN;

	public PageState GetPageState()
	{
		return m_pageState;
	}

	public virtual void PushToFront()
	{
		((Component)this).transform.SetAsLastSibling();
	}

	public void RegisterStateListener(StateDelegate method, bool register)
	{
		if (register)
		{
			m_stateListener = (StateDelegate)Delegate.Combine(m_stateListener, method);
		}
		else
		{
			m_stateListener = (StateDelegate)Delegate.Remove(m_stateListener, method);
		}
	}

	public virtual void Show(bool value)
	{
		if (value && (GetPageState() == PageState.HIDDEN || GetPageState() == PageState.DISAPPEAR))
		{
			SetPageState(PageState.APPEAR);
		}
		else if (!value && (GetPageState() == PageState.VISIBLE || GetPageState() == PageState.APPEAR))
		{
			SetPageState(value ? PageState.APPEAR : PageState.DISAPPEAR);
		}
		else if (!value && GetPageState() == PageState.HIDDEN)
		{
			SetPageState(PageState.HIDDEN, force: true);
		}
	}

	public virtual IEnumerator OnLoad()
	{
		yield return null;
	}

	public virtual void OnUnload()
	{
	}

	protected virtual void Awake()
	{
	}

	protected void SetPageState(PageState state, bool force = false)
	{
		bool flag = state != m_pageState;
		if (flag | force)
		{
			m_pageState = state;
			((Component)this).gameObject.SetActive(m_pageState != PageState.HIDDEN);
			if ((m_stateListener != null) & flag)
			{
				m_stateListener(this);
			}
			UpdatePageState();
		}
	}

	protected virtual void Update()
	{
		UpdatePageState();
	}

	protected virtual bool UpdateTransition(PageTransition transition)
	{
		return false;
	}

	private void UpdatePageState()
	{
		switch (m_pageState)
		{
		case PageState.APPEAR:
			if (!UpdateTransition(PageTransition.APPEAR))
			{
				SetPageState(PageState.VISIBLE);
			}
			break;
		case PageState.DISAPPEAR:
			if (!UpdateTransition(PageTransition.DISAPPEAR))
			{
				SetPageState(PageState.HIDDEN);
			}
			break;
		}
	}
}
