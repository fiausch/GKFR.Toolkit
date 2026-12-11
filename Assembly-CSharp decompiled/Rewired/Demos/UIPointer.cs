using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rewired.Demos;

[AddComponentMenu("")]
[RequireComponent(typeof(RectTransform))]
public sealed class UIPointer : UIBehaviour
{
	[Tooltip("Should the hardware pointer be hidden?")]
	[SerializeField]
	private bool _hideHardwarePointer = true;

	[Tooltip("Sets the pointer to the last sibling in the parent hierarchy. Do not enable this on multiple UIPointers under the same parent transform or they will constantly fight each other for dominance.")]
	[SerializeField]
	private bool _autoSort = true;

	[NonSerialized]
	private RectTransform _canvasRectTransform;

	public bool autoSort
	{
		get
		{
			return _autoSort;
		}
		set
		{
			if (value != _autoSort)
			{
				_autoSort = value;
				if (value)
				{
					((Component)this).transform.SetAsLastSibling();
				}
			}
		}
	}

	protected override void Awake()
	{
		((UIBehaviour)this).Awake();
		Graphic[] componentsInChildren = ((Component)this).GetComponentsInChildren<Graphic>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].raycastTarget = false;
		}
		if (_hideHardwarePointer)
		{
			Cursor.visible = false;
		}
		if (_autoSort)
		{
			((Component)this).transform.SetAsLastSibling();
		}
		GetDependencies();
	}

	private void Update()
	{
		if (_autoSort && ((Component)this).transform.GetSiblingIndex() < ((Component)this).transform.parent.childCount - 1)
		{
			((Component)this).transform.SetAsLastSibling();
		}
	}

	protected override void OnTransformParentChanged()
	{
		((UIBehaviour)this).OnTransformParentChanged();
		GetDependencies();
	}

	protected override void OnCanvasGroupChanged()
	{
		((UIBehaviour)this).OnCanvasGroupChanged();
		GetDependencies();
	}

	public void OnScreenPositionChanged(Vector2 screenPosition)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_canvasRectTransform == (Object)null))
		{
			Rect rect = _canvasRectTransform.rect;
			Vector2 val = Vector2.op_Implicit(Camera.main.ScreenToViewportPoint(Vector2.op_Implicit(screenPosition)));
			val.x = val.x * rect.width - _canvasRectTransform.pivot.x * rect.width;
			val.y = val.y * rect.height - _canvasRectTransform.pivot.y * rect.height;
			Transform transform = ((Component)this).transform;
			((RectTransform)((transform is RectTransform) ? transform : null)).anchoredPosition = val;
		}
	}

	private void GetDependencies()
	{
		Canvas componentInChildren = ((Component)((Component)this).transform.root).GetComponentInChildren<Canvas>();
		_canvasRectTransform = (((Object)(object)componentInChildren != (Object)null) ? ((Component)componentInChildren).GetComponent<RectTransform>() : null);
	}
}
