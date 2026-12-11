using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public abstract class AbstractMenuHD : MonoBehaviour
{
	public delegate void AskNext(PAGE menuPage, AbstractMenuHD askingMenu);

	public delegate void AskPrevious(AbstractMenuHD askingMenu);

	protected MenuHDContainer m_container;

	protected PAGE m_nextPage;

	public int PlayerId { get; set; } = -1;

	public Canvas MenuCanvas { get; private set; }

	public AskNext AskNextMenu { get; set; }

	public AskPrevious AskPreviousMenu { get; set; }

	public PlayerSelection LastSelection { get; set; }

	protected virtual bool RegisterNetworkEvents { get; } = true;

	public virtual void Init(int playerId, Camera cam)
	{
		PlayerId = playerId;
		MenuCanvas = ((Component)this).GetComponent<Canvas>();
		MenuCanvas.renderMode = (RenderMode)1;
		MenuCanvas.planeDistance = 0f;
		MenuCanvas.worldCamera = cam;
	}

	public virtual void Enter(bool useLastSelection)
	{
		if (RegisterNetworkEvents)
		{
			GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
		}
	}

	public virtual void Exit()
	{
		if (RegisterNetworkEvents)
		{
			GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
		}
		if (PlayerId >= 0)
		{
			LastSelection = GkEventSystem.Current.Selections[PlayerId];
		}
	}

	public virtual void OnSubmitAction()
	{
	}

	public virtual void OnCancelAction()
	{
	}

	public virtual void OnSecondaryAction()
	{
	}

	public virtual void OnTertiaryAction()
	{
	}

	public virtual void OnPauseAction()
	{
	}

	public virtual void OnPopupAction()
	{
	}

	protected virtual void OnNetworkEvent(GkNetMgr.Event evt)
	{
	}

	protected virtual void EnterDefaultSelection(Selectable[] selectables, Toggle[] tabs)
	{
		if (selectables != null && selectables.Length != 0)
		{
			int i;
			for (i = 0; i < selectables.Length && (!((Behaviour)selectables[i]).isActiveAndEnabled || !selectables[i].interactable); i++)
			{
			}
			if (i < selectables.Length)
			{
				GkEventSystem.Current.SelectButton(selectables[i]);
			}
		}
		if (tabs != null && tabs.Length != 0)
		{
			int j;
			for (j = 0; j < tabs.Length && (!((Behaviour)tabs[j]).isActiveAndEnabled || !((Selectable)tabs[j]).interactable); j++)
			{
			}
			if (j < tabs.Length)
			{
				GkEventSystem.Current.SelectTab(tabs[j]);
			}
		}
	}

	protected Navigation GetSelectableNavigation<T>(T[] array, int i) where T : Selectable
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Navigation val = ((Selectable)array[i]).navigation;
		Mode mode = val.mode;
		if ((int)mode != 1 && (int)mode != 2)
		{
			return ((Selectable)array[i]).navigation;
		}
		val = default;
		val.mode = (Mode)4;
		Navigation result = val;
		if ((int)mode == 1)
		{
			if (i > 0)
			{
				result.selectOnLeft = (Selectable)(object)array[i - 1];
			}
			if (i < array.Length - 1)
			{
				result.selectOnRight = (Selectable)(object)array[i + 1];
			}
		}
		else if ((int)mode == 2)
		{
			if (i > 0)
			{
				result.selectOnUp = (Selectable)(object)array[i - 1];
			}
			if (i < array.Length - 1)
			{
				result.selectOnDown = (Selectable)(object)array[i + 1];
			}
		}
		return result;
	}

	protected void SelectButtonOnEnter(Selectable defaultButton, bool useLastSelection)
	{
		if (!useLastSelection || (Object)(object)LastSelection.button == (Object)null)
		{
			GkEventSystem.Current.SelectButton(defaultButton);
		}
		else
		{
			GkEventSystem.Current.SelectButton(LastSelection.button);
		}
	}

	protected void SelectTabOnEnter(Toggle defaultTab, bool useLastSelection)
	{
		if (!useLastSelection)
		{
			GkEventSystem.Current.SelectTab(defaultTab);
		}
		else
		{
			GkEventSystem.Current.SelectTab(LastSelection.tab);
		}
	}
}
