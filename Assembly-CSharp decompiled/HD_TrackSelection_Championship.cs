using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HD_TrackSelection_Championship : MonoBehaviour
{
	[SerializeField]
	private Image m_Background;

	[SerializeField]
	private Sprite m_randomBackGround;

	[SerializeField]
	private Animator m_rarityCupAnim;

	[SerializeField]
	private Image m_cupSilhouette;

	[SerializeField]
	private Image m_cup;

	[SerializeField]
	private List<Sprite> m_spritesCupSilhouette = new List<Sprite>();

	[SerializeField]
	private TextMeshProUGUI m_rarityCupText;

	public void ChangeBackground(Sprite background)
	{
		m_Background.sprite = background;
	}

	public void SetRandomBackground()
	{
		ChangeBackground(m_randomBackGround);
	}

	public void ChangeRarity(int rarity, int cup)
	{
		if (rarity == -1 || rarity > 2 || cup == 4)
		{
			m_rarityCupAnim.ResetTrigger("CupGold");
			m_rarityCupAnim.ResetTrigger("CupSilver");
			m_rarityCupAnim.ResetTrigger("CupBronze");
			m_rarityCupAnim.SetTrigger("CupNone");
		}
		else
		{
			switch (rarity)
			{
			case 0:
				m_rarityCupAnim.ResetTrigger("CupNone");
				m_rarityCupAnim.ResetTrigger("CupSilver");
				m_rarityCupAnim.ResetTrigger("CupBronze");
				m_rarityCupAnim.SetTrigger("CupGold");
				UpdateCupDescription("HUD_ENDTIMETRIAL_MEDAL3");
				break;
			case 1:
				m_rarityCupAnim.ResetTrigger("CupGold");
				m_rarityCupAnim.ResetTrigger("CupBronze");
				m_rarityCupAnim.ResetTrigger("CupNone");
				m_rarityCupAnim.SetTrigger("CupSilver");
				UpdateCupDescription("HUD_ENDTIMETRIAL_MEDAL2");
				break;
			case 2:
				m_rarityCupAnim.ResetTrigger("CupGold");
				m_rarityCupAnim.ResetTrigger("CupSilver");
				m_rarityCupAnim.ResetTrigger("CupNone");
				m_rarityCupAnim.SetTrigger("CupBronze");
				UpdateCupDescription("HUD_ENDTIMETRIAL_MEDAL1");
				break;
			}
		}
		if (rarity > -1 && rarity < 3)
		{
			m_cup.sprite = UISprites.GrandPrixRewardIcons[cup][rarity];
		}
		if (cup < 4)
		{
			m_cupSilhouette.sprite = m_spritesCupSilhouette[cup];
		}
	}

	public void UpdateCupDescription(string keyRarity)
	{
		((TMP_Text)m_rarityCupText).text = Localization.instance.Get(keyRarity);
	}
}
