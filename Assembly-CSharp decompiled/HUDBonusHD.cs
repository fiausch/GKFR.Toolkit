using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDBonusHD : MonoBehaviour
{
	private const int LABEL_NUMBER_SIZE = 120;

	[SerializeField]
	private GameObject m_slot1;

	[SerializeField]
	private GameObject m_slot2;

	[SerializeField]
	private Image m_slotBackground;

	[SerializeField]
	private Image m_topArrowBackground;

	[SerializeField]
	private Image m_botArrowBackground;

	private const float DISABLED_ALPHA = 0.4f;

	private HUDBonusSlotHD[] m_bonusSlots = new HUDBonusSlotHD[2];

	private GameObject m_cursorBottom;

	private GameObject m_cursorTop;

	private GameObject m_inputTop;

	private GameObject m_inputBottom;

	private GameObject m_quantitySlot1;

	private GameObject m_quantitySlot2;

	private bool m_showCursorBottom;

	private TextMeshProUGUI m_quantityLabel1;

	private TextMeshProUGUI m_quantityLabel2;

	private Animation m_slot1BackAnim;

	private Animation m_slot1ItemAnim;

	private Animation m_slot2BackAnim;

	private Animation m_slot2ItemAnim;

	private Animation m_arrowAnimTop;

	private Animation m_arrowAnimBottom;

	private Image m_slot1ItemSprite;

	private Image m_slot2ItemSprite;

	private CanvasGroup m_slot1BackgroundCanvas;

	private CanvasGroup m_slot2BackgroundCanvas;

	private int m_indexToAffectSlot1;

	private int m_indexToAffectSlot2;

	public Action<int> OnAnimationFinished { get; set; }

	public int LogBonus { get; private set; }

	public int LogUsed { get; private set; }

	public int LogUsedBack { get; private set; }

	public HUDBonusSlotHD[] Slots => m_bonusSlots;

	public void InitColor(Driver driver)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1)
		{
			PlayerData playerData = Singleton<GameConfigurator>.Instance.PlayerDataList[driver.Id];
			((Graphic)m_slotBackground).color = playerData.Color;
			((Graphic)m_topArrowBackground).color = playerData.Color;
			((Graphic)m_botArrowBackground).color = playerData.Color;
		}
	}

	public void Awake()
	{
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		m_bonusSlots[0] = m_slot1.GetComponentInChildren<HUDBonusSlotHD>();
		m_bonusSlots[1] = m_slot2.GetComponentInChildren<HUDBonusSlotHD>();
		HUDBonusSlotHD[] bonusSlots = m_bonusSlots;
		foreach (HUDBonusSlotHD obj in bonusSlots)
		{
			obj.OnAnimationFinished = (Action<int>)Delegate.Combine(obj.OnAnimationFinished, new Action<int>(AnimationFinished));
			obj.InformSwapOk = (Action)Delegate.Combine(obj.InformSwapOk, new Action(OnSwapOk));
			obj.InformLaunchFinished = (Action)Delegate.Combine(obj.InformLaunchFinished, new Action(OnLaunchFinished));
		}
		m_slot1BackgroundCanvas = m_slot1.GetComponent<CanvasGroup>();
		Transform val = m_slot1.transform.FindInHierarchy("SlotBase");
		GameObject val2 = ((val != null) ? ((Component)val).gameObject : null);
		if (Object.op_Implicit((Object)(object)val2))
		{
			m_slot1BackAnim = val2.GetComponent<Animation>();
		}
		Transform val3 = m_slot1.transform.FindInHierarchy("ImgBonusItem");
		GameObject val4 = ((val3 != null) ? ((Component)val3).gameObject : null);
		if (Object.op_Implicit((Object)(object)val4))
		{
			m_slot1ItemAnim = val4.GetComponent<Animation>();
			m_slot1ItemSprite = val4.GetComponent<Image>();
		}
		Transform val5 = m_slot1.transform.FindInHierarchy("ItemValue");
		m_quantitySlot1 = ((val5 != null) ? ((Component)val5).gameObject : null);
		if (Object.op_Implicit((Object)(object)m_quantitySlot1))
		{
			m_quantitySlot1.SetActive(false);
			m_quantityLabel1 = m_quantitySlot1.GetComponentInChildren<TextMeshProUGUI>();
		}
		Transform val6 = m_slot1.transform.FindInHierarchy("CursorBottom");
		m_cursorBottom = ((val6 != null) ? ((Component)val6).gameObject : null);
		if (Object.op_Implicit((Object)(object)m_cursorBottom))
		{
			m_arrowAnimBottom = m_cursorBottom.GetComponent<Animation>();
			m_cursorBottom.SetActive(false);
		}
		Transform val7 = m_slot1.transform.FindInHierarchy("CursorTop");
		m_cursorTop = ((val7 != null) ? ((Component)val7).gameObject : null);
		if (Object.op_Implicit((Object)(object)m_cursorTop))
		{
			m_arrowAnimTop = m_cursorBottom.GetComponent<Animation>();
			m_cursorTop.SetActive(false);
		}
		Transform val8 = m_slot1.transform.FindInHierarchy("InputTop");
		m_inputTop = ((val8 != null) ? ((Component)val8).gameObject : null);
		m_inputTop.SetActive(false);
		Transform val9 = m_slot1.transform.FindInHierarchy("InputBottom");
		m_inputBottom = ((val9 != null) ? ((Component)val9).gameObject : null);
		m_inputBottom.SetActive(false);
		m_slot2BackgroundCanvas = m_slot2.GetComponent<CanvasGroup>();
		val2 = ((Component)m_slot2.transform.FindInHierarchy("SlotBase")).gameObject;
		if (Object.op_Implicit((Object)(object)val2))
		{
			m_slot2BackAnim = val2.GetComponent<Animation>();
		}
		Transform val10 = m_slot2.transform.FindInHierarchy("ImgBonusItem");
		val4 = ((val10 != null) ? ((Component)val10).gameObject : null);
		if (Object.op_Implicit((Object)(object)val4))
		{
			m_slot2ItemAnim = val4.GetComponent<Animation>();
			m_slot2ItemSprite = val4.GetComponent<Image>();
		}
		Transform val11 = m_slot2.transform.FindInHierarchy("ItemValue");
		m_quantitySlot2 = ((val11 != null) ? ((Component)val11).gameObject : null);
		if (Object.op_Implicit((Object)(object)m_quantitySlot2))
		{
			m_quantitySlot2.SetActive(false);
			m_quantityLabel2 = m_quantitySlot2.GetComponentInChildren<TextMeshProUGUI>();
		}
		if (Object.op_Implicit((Object)(object)m_slot1BackgroundCanvas) && Object.op_Implicit((Object)(object)m_slot2BackgroundCanvas))
		{
			m_slot1BackgroundCanvas.alpha = 0.4f;
			m_slot2BackgroundCanvas.alpha = 0.4f;
		}
		Color color = ((Graphic)m_slot1ItemSprite).color;
		color.a = 0f;
		((Graphic)m_slot1ItemSprite).color = color;
		color = ((Graphic)m_slot2ItemSprite).color;
		color.a = 0f;
		((Graphic)m_slot2ItemSprite).color = color;
		m_indexToAffectSlot1 = -1;
		m_indexToAffectSlot2 = -1;
	}

	private void AnimationFinished(int slotIndex)
	{
		if (OnAnimationFinished != null)
		{
			OnAnimationFinished(slotIndex);
			Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.BonusEarned);
		}
		if (slotIndex != 0)
		{
			return;
		}
		m_cursorTop.SetActive(true);
		m_inputTop.SetActive(true);
		GameObject inputBottom = m_inputBottom;
		if (inputBottom != null)
		{
			inputBottom.SetActive(true);
		}
		if (m_showCursorBottom)
		{
			GameObject cursorBottom = m_cursorBottom;
			if (cursorBottom != null)
			{
				cursorBottom.SetActive(true);
			}
			m_showCursorBottom = false;
		}
		else
		{
			m_cursorTop.SetActive(false);
		}
	}

	public void StartAnimation(int slotIndex, BonusCategory item)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (slotIndex < 0 || slotIndex >= m_bonusSlots.Length || !((Object)(object)m_bonusSlots[slotIndex] != (Object)null))
		{
			return;
		}
		switch (slotIndex)
		{
		case 1:
			if (m_slot2ItemAnim.isPlaying && m_indexToAffectSlot1 == -1)
			{
				ResetSlot2();
			}
			if (m_slot2ItemAnim.isPlaying && m_indexToAffectSlot1 != -1)
			{
				ForceSwap();
			}
			break;
		case 0:
			if (m_slot1ItemAnim.isPlaying)
			{
				ResetSlot1();
			}
			break;
		}
		CanvasGroup val = null;
		Image val2 = null;
		if (slotIndex == 0)
		{
			val = m_slot1BackgroundCanvas;
			val2 = m_slot1ItemSprite;
		}
		else
		{
			val = m_slot2BackgroundCanvas;
			val2 = m_slot2ItemSprite;
		}
		if (Object.op_Implicit((Object)(object)val) && Object.op_Implicit((Object)(object)val2))
		{
			val.alpha = 1f;
			Color color = ((Graphic)val2).color;
			color.a = 1f;
			((Graphic)val2).color = color;
		}
		m_bonusSlots[slotIndex].Launch(item);
		m_showCursorBottom = KartBonus.IsBehind(item);
		if (LogManager.Instance != null)
		{
			LogBonus++;
		}
	}

	public void ResetSlot(int index)
	{
		if (index >= 0 && index < m_bonusSlots.Length && (Object)(object)m_bonusSlots[index] != (Object)null)
		{
			m_bonusSlots[index].Reset();
		}
	}

	public void DeactivateSlot(int index)
	{
		if (index >= 0 && index < m_bonusSlots.Length && (Object)(object)m_bonusSlots[index] != (Object)null)
		{
			m_bonusSlots[index].Deactivate();
		}
	}

	public void Launch(int index, bool behind)
	{
		if (index < 0 || index >= m_bonusSlots.Length || !((Object)(object)m_bonusSlots[index] != (Object)null) || m_bonusSlots[index].WantedBonus == BonusCategory.NONE)
		{
			return;
		}
		if (m_indexToAffectSlot1 != -1)
		{
			ForceSwap();
		}
		if (index != 0)
		{
			return;
		}
		GameObject cursorBottom = m_cursorBottom;
		if (cursorBottom != null)
		{
			cursorBottom.SetActive(false);
		}
		GameObject inputBottom = m_inputBottom;
		if (inputBottom != null)
		{
			inputBottom.SetActive(false);
		}
		m_showCursorBottom = false;
		m_cursorTop.SetActive(false);
		m_inputTop.SetActive(false);
		m_slot1BackAnim.Play("BonusItem_Swapped");
		bool flag = KartBonus.IsBehind(m_bonusSlots[index].WantedBonus) & behind;
		if (flag)
		{
			m_arrowAnimBottom.Play("BonusItem_Swapped");
			m_slot1ItemAnim.PlayQueued("BonusItem_Used_Front", (QueueMode)0, (PlayMode)4);
		}
		else
		{
			m_arrowAnimTop.Play("BonusItem_Swapped");
			m_slot1ItemAnim.PlayQueued("BonusItem_Used_Back", (QueueMode)0, (PlayMode)4);
		}
		if (LogManager.Instance != null)
		{
			LogUsed++;
			if (flag)
			{
				LogUsedBack++;
			}
		}
	}

	public void AffectSlot(int index, int index2, bool behind)
	{
		if (index >= 0 && index < m_bonusSlots.Length && (Object)(object)m_bonusSlots[index] != (Object)null && index2 >= 0 && index2 < m_bonusSlots.Length && (Object)(object)m_bonusSlots[index2] != (Object)null)
		{
			m_slot2ItemAnim.PlayQueued("Bonus2_Swap", (QueueMode)2, (PlayMode)4);
			m_slot2BackAnim.PlayQueued("Slot2_Swap", (QueueMode)2, (PlayMode)4);
			Launch(index, behind);
			m_indexToAffectSlot1 = index;
			m_indexToAffectSlot2 = index2;
		}
	}

	public void SetQuantity(int quantity, int slot)
	{
		bool flag = slot == 0;
		GameObject val = (flag ? m_quantitySlot1 : m_quantitySlot2);
		TextMeshProUGUI val2 = (flag ? m_quantityLabel1 : m_quantityLabel2);
		if (quantity <= 1)
		{
			val.SetActive(false);
			return;
		}
		val.SetActive(true);
		((TMP_Text)val2).text = "x <size=" + 120 + "%>" + quantity;
	}

	public void OnLaunchFinished()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (m_indexToAffectSlot1 == -1)
		{
			m_slot1BackgroundCanvas.alpha = 0.4f;
		}
		ResetSlot1();
		Color color = ((Graphic)m_slot1ItemSprite).color;
		color.a = 0f;
		((Graphic)m_slot1ItemSprite).color = color;
	}

	public void OnSwapOk()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		m_slot2BackgroundCanvas.alpha = 0.4f;
		m_bonusSlots[m_indexToAffectSlot1].Affect(m_bonusSlots[m_indexToAffectSlot2]);
		m_showCursorBottom = KartBonus.IsBehind(m_bonusSlots[m_indexToAffectSlot1].WantedBonus);
		ChangeArrowTexture();
		Color color = ((Graphic)m_slot2ItemSprite).color;
		color.a = 0f;
		((Graphic)m_slot2ItemSprite).color = color;
		color = ((Graphic)m_slot1ItemSprite).color;
		color.a = 1f;
		((Graphic)m_slot1ItemSprite).color = color;
		ResetSlot(m_indexToAffectSlot2);
		ResetSlot2();
		m_indexToAffectSlot1 = -1;
		m_indexToAffectSlot2 = -1;
		ResetLegacyAnimation(m_slot1ItemAnim, "BonusItem_Used_Front");
		m_slot1ItemAnim.PlayQueued("BonusItem_Swapped", (QueueMode)0, (PlayMode)4);
	}

	public void ForceSwap()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		ResetSlot1();
		m_bonusSlots[m_indexToAffectSlot1].Affect(m_bonusSlots[m_indexToAffectSlot2]);
		m_showCursorBottom = KartBonus.IsBehind(m_bonusSlots[m_indexToAffectSlot1].WantedBonus);
		ChangeArrowTexture();
		ResetSlot2();
		Color color = ((Graphic)m_slot1ItemSprite).color;
		color.a = 1f;
		((Graphic)m_slot1ItemSprite).color = color;
		m_indexToAffectSlot1 = -1;
		m_indexToAffectSlot2 = -1;
		ResetLegacyAnimation(m_slot1ItemAnim, "BonusItem_Used_Front");
		m_slot1ItemAnim.PlayQueued("BonusItem_Swapped", (QueueMode)0, (PlayMode)4);
	}

	public void ChangeArrowTexture()
	{
		if (m_bonusSlots[m_indexToAffectSlot1].State == BONUS_ANIM_STATE.STOPPED && m_indexToAffectSlot1 == 0)
		{
			bool active = KartBonus.IsBehind(m_bonusSlots[0].WantedBonus);
			GameObject cursorBottom = m_cursorBottom;
			if (cursorBottom != null)
			{
				cursorBottom.SetActive(active);
			}
			GameObject inputBottom = m_inputBottom;
			if (inputBottom != null)
			{
				inputBottom.SetActive(true);
			}
			m_showCursorBottom = false;
			m_cursorTop.SetActive(active);
			m_inputTop.SetActive(true);
		}
	}

	public void ResetSlot1()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ResetSlot(0);
		ResetLegacyAnimation(m_slot1ItemAnim, "BonusItem_Used_Front");
		ResetLegacyAnimation(m_slot1BackAnim, "BonusItem_Swapped");
		((Component)m_slot1ItemSprite).transform.localScale = Vector3.one;
		((Component)m_slot1ItemSprite).transform.localEulerAngles = Vector3.zero;
	}

	public void ResetSlot2()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		m_slot2BackgroundCanvas.alpha = 0.4f;
		Color color = ((Graphic)m_slot2ItemSprite).color;
		color.a = 0f;
		((Graphic)m_slot2ItemSprite).color = color;
		ResetSlot(1);
		ResetLegacyAnimation(m_slot2ItemAnim, "Bonus2_Swap");
		ResetLegacyAnimation(m_slot2BackAnim, "Slot2_Swap");
		((Component)m_slot2ItemSprite).transform.localScale = Vector3.one;
		((Component)m_slot2ItemSprite).transform.localEulerAngles = Vector3.zero;
		SetQuantity(0, 1);
	}

	public void ResetSlots()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		ResetSlot1();
		ResetSlot2();
		DeactivateSlot(1);
		m_slot1BackgroundCanvas.alpha = 0.4f;
		Color color = ((Graphic)m_slot1ItemSprite).color;
		color.a = 0f;
		((Graphic)m_slot1ItemSprite).color = color;
		m_cursorBottom.SetActive(false);
		m_inputBottom.SetActive(false);
		m_showCursorBottom = false;
		m_cursorTop.SetActive(false);
		m_inputTop.SetActive(false);
		SetQuantity(0, 0);
		SetQuantity(0, 1);
	}

	private void ResetLegacyAnimation(Animation anim, string animName)
	{
		anim.Play(animName);
		AnimationState val = anim[animName];
		val.enabled = true;
		val.weight = 1f;
		val.normalizedTime = 0f;
		anim.Sample();
		val.enabled = false;
	}
}
