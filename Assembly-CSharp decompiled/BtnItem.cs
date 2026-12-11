using System;
using UnityEngine;

public class BtnItem : AbstractMenu
{
	private GameObject m_oMenuParent;

	private Object m_oData;

	private GameObject m_oDragPanel;

	private UICheckbox m_oCheckBox;

	public UIAtlas m_oAtlas;

	public override void Awake()
	{
	}

	public override void Update()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		if (Object.op_Implicit((Object)(object)m_oCheckBox) && m_oCheckBox.isChecked && Object.op_Implicit((Object)(object)m_oMenuParent) && Object.op_Implicit((Object)(object)m_oDragPanel) && Object.op_Implicit((Object)(object)m_oDragPanel))
		{
			UIPanel component = m_oDragPanel.GetComponent<UIPanel>();
			Bounds val = NGUIMath.CalculateRelativeWidgetBounds(m_oDragPanel.transform, ((Component)this).transform);
			Vector3 val2 = component.CalculateConstrainOffset(Vector2.op_Implicit(val.min), Vector2.op_Implicit(val.max));
			float num = (val.max.x - val.min.x) * 0.4f;
			m_oMenuParent.GetComponent<MenuSelectKart>().SetPanelTextAlpha(1f - Math.Min(num, Math.Max(0f, Math.Abs(val2.x) - (val.max.x - val.min.x) * 0.2f)) / num);
		}
	}

	public void Init(GameObject oMenuParent, GameObject oDragPanel, string sSpriteName, ERarity eRarity, int iPrice, Object oData, UnlockableItemSate eState, bool bSelected)
	{
		m_oMenuParent = oMenuParent;
		m_oData = oData;
		m_oDragPanel = oDragPanel;
		Transform val = ((Component)this).transform.Find("Button");
		if (Object.op_Implicit((Object)(object)val))
		{
			UIDragPanelContents component = ((Component)val).gameObject.GetComponent<UIDragPanelContents>();
			if (Object.op_Implicit((Object)(object)component))
			{
				component.draggablePanel = oDragPanel.GetComponent<UIDraggablePanel>();
			}
			Transform val2;
			if (eState != UnlockableItemSate.HIDDEN)
			{
				val2 = val.Find("Icon");
				if (Object.op_Implicit((Object)(object)val2))
				{
					UISprite component2 = ((Component)val2).GetComponent<UISprite>();
					if (Object.op_Implicit((Object)(object)component2))
					{
						component2.atlas = m_oAtlas;
						component2.spriteName = sSpriteName;
					}
				}
			}
			else
			{
				((Collider)((Component)val).GetComponent<BoxCollider>()).enabled = false;
			}
			val2 = val.Find("IconNew");
			if (Object.op_Implicit((Object)(object)val2))
			{
				if (eState == UnlockableItemSate.NEWLOCKED || eState == UnlockableItemSate.NEWUNLOCKED)
				{
					((Component)val2).gameObject.SetActive(true);
				}
				else
				{
					((Component)val2).gameObject.SetActive(false);
				}
			}
			val2 = val.Find("Rarity");
			if (Object.op_Implicit((Object)(object)val2))
			{
				UITexturePattern component3 = ((Component)val2).GetComponent<UITexturePattern>();
				if (Object.op_Implicit((Object)(object)component3))
				{
					component3.ChangeTexture(Tricks.LogBase2(Math.Max(1, (int)eRarity)));
				}
			}
			val2 = val.Find("PriceTag");
			if (Object.op_Implicit((Object)(object)val2))
			{
				if ((eState == UnlockableItemSate.LOCKED || eState == UnlockableItemSate.NEWLOCKED) && iPrice > 0)
				{
					UILabel component4 = ((Component)val2).GetComponent<UILabel>();
					if (Object.op_Implicit((Object)(object)component4))
					{
						component4.text = $"{iPrice}";
					}
					((Component)val2).gameObject.SetActive(true);
					val2 = val.Find("BgPrice");
					if (Object.op_Implicit((Object)(object)val2))
					{
						((Component)val2).gameObject.SetActive(true);
					}
					val2 = val.Find("IconMoney");
					if (Object.op_Implicit((Object)(object)val2))
					{
						((Component)val2).gameObject.SetActive(true);
					}
				}
				else
				{
					((Component)val2).gameObject.SetActive(false);
					val2 = val.Find("BgPrice");
					if (Object.op_Implicit((Object)(object)val2))
					{
						((Component)val2).gameObject.SetActive(false);
					}
					val2 = val.Find("IconMoney");
					if (Object.op_Implicit((Object)(object)val2))
					{
						((Component)val2).gameObject.SetActive(false);
					}
				}
			}
			m_oCheckBox = ((Component)val).GetComponent<UICheckbox>();
			if (Object.op_Implicit((Object)(object)m_oCheckBox))
			{
				m_oCheckBox.isChecked = bSelected;
				m_oCheckBox.radioButtonRoot = oDragPanel.transform;
			}
		}
		OnEnter();
	}

	public void OnClick()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)m_oCheckBox) && !m_oCheckBox.isChecked)
		{
			m_oCheckBox.isChecked = true;
		}
		if (Object.op_Implicit((Object)(object)m_oMenuParent))
		{
			m_oMenuParent.SendMessage("OnClickItem", (object)m_oData, (SendMessageOptions)1);
		}
		UIPanel component = m_oDragPanel.GetComponent<UIPanel>();
		Bounds val = NGUIMath.CalculateRelativeWidgetBounds(m_oDragPanel.transform, ((Component)this).transform);
		Vector3 val2 = component.CalculateConstrainOffset(Vector2.op_Implicit(val.min), Vector2.op_Implicit(val.max));
		SpringPanel.Begin(((Component)component).gameObject, m_oDragPanel.transform.localPosition + val2, 13f);
	}

	public bool IsDataEqual(Object oData)
	{
		if (!(m_oData == oData))
		{
			return false;
		}
		return true;
	}

	public void RefreshState(UnlockableItemSate eState)
	{
		Transform val = ((Component)this).transform.Find("Button");
		if (!Object.op_Implicit((Object)(object)val))
		{
			return;
		}
		if (eState != UnlockableItemSate.HIDDEN)
		{
			((Collider)((Component)val).GetComponent<BoxCollider>()).enabled = true;
		}
		Transform val2 = val.Find("IconNew");
		if (Object.op_Implicit((Object)(object)val2))
		{
			if (eState == UnlockableItemSate.NEWLOCKED || eState == UnlockableItemSate.NEWUNLOCKED)
			{
				((Component)val2).gameObject.SetActive(true);
			}
			else
			{
				((Component)val2).gameObject.SetActive(false);
			}
		}
		val2 = val.Find("PriceTag");
		if (Object.op_Implicit((Object)(object)val2) && (eState == UnlockableItemSate.UNLOCKED || eState == UnlockableItemSate.NEWUNLOCKED))
		{
			((Component)val2).gameObject.SetActive(false);
			val2 = val.Find("BgPrice");
			if (Object.op_Implicit((Object)(object)val2))
			{
				((Component)val2).gameObject.SetActive(false);
			}
			val2 = val.Find("IconMoney");
			if (Object.op_Implicit((Object)(object)val2))
			{
				((Component)val2).gameObject.SetActive(false);
			}
		}
	}

	public Object GetData()
	{
		return m_oData;
	}
}
