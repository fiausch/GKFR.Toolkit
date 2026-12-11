using System;
using Aube;
using UnityEngine;
using UnityEngine.UI;

public class KartSelectionCombination : MonoBehaviour
{
	[Serializable]
	private class CharacterColors : EnumArray<ECharacter, Color>
	{
	}

	[SerializeField]
	private CharacterColors m_characterColors;

	[SerializeField]
	private Image m_characterImage;

	[SerializeField]
	private Image m_kartImage;

	[SerializeField]
	private Image m_hatImage;

	[SerializeField]
	private Image m_customImage;

	private Animator m_anim;

	public void UpdateColors(MenuHDKartSelection.KartSelectionCarac selectionCaracs)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)m_characterImage).color = GetColor(selectionCaracs.character.Owner);
		((Graphic)m_kartImage).color = GetColor(selectionCaracs.kart.Owner);
		((Graphic)m_hatImage).color = GetColor(selectionCaracs.hat.GetOwner());
		((Graphic)m_customImage).color = GetColor(selectionCaracs.custom.GetOwner());
		bool flag = GkUtils.IsPerfectCombination(selectionCaracs.character, selectionCaracs.kart, selectionCaracs.hat, selectionCaracs.custom);
		m_anim.SetBool("KartCombinaison_best", flag);
		if (!flag)
		{
			m_anim.SetTrigger("KartCombinaison_newEquip");
		}
	}

	private void Awake()
	{
		m_anim = ((Component)this).GetComponent<Animator>();
	}

	private Color GetColor(ECharacter chara)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (chara == ECharacter.NONE)
		{
			return m_characterColors[m_characterColors.Length - 1];
		}
		return m_characterColors[(int)chara];
	}
}
