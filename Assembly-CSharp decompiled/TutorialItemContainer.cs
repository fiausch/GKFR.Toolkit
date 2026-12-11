using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialItemContainer : MonoBehaviour
{
	[SerializeField]
	private Image m_mainImage;

	[SerializeField]
	private TextMeshProUGUI m_titleLabel;

	[SerializeField]
	private TextMeshProUGUI m_mainSubTitleLabel;

	[SerializeField]
	private TextMeshProUGUI m_mainDescriptionLabel;

	[SerializeField]
	private TextMeshProUGUI m_secondarySubTitleLabel;

	[SerializeField]
	private TextMeshProUGUI m_secondaryDescriptionLabel;

	[SerializeField]
	private Image[] m_additionalImages;

	private MenuHDTutorial m_menu;

	private Animator m_anim;

	public TutorialItem.TUTORIAL_TYPE TutoType { get; private set; }

	public TutorialItem.CONTROLS_TYPE ControlsType { get; private set; }

	public TutorialItem.BONUS_TYPE BonusType { get; private set; }

	public void Init(MenuHDTutorial menu)
	{
		m_menu = menu;
		m_anim = ((Component)this).GetComponent<Animator>();
	}

	public void Show(TutorialItem item)
	{
		TutoType = item.tutoType;
		ControlsType = item.controlsType;
		BonusType = item.bonusType;
		ShowTitle(item);
		ShowMainLabel(item);
		ShowSecondaryLabel(item);
		ShowAdditionalImages(item);
	}

	public void Hide()
	{
		m_anim.SetTrigger("TutorialDetail_out");
	}

	public void OnFinishHiding()
	{
		m_menu.OnFinishHidingDetails();
	}

	private void ShowTitle(TutorialItem item)
	{
		bool flag = TutoType == TutorialItem.TUTORIAL_TYPE.BONUS;
		((Component)((Component)m_mainImage).transform.parent).gameObject.SetActive(flag);
		if (flag)
		{
			m_mainImage.sprite = UISprites.TutoBonusIcons[(int)BonusType];
		}
		((TMP_Text)m_titleLabel).text = Localization.instance.Get(item.titleLocalizationKey);
	}

	private void ShowMainLabel(TutorialItem item)
	{
		if (TutoType == TutorialItem.TUTORIAL_TYPE.CONTROLS)
		{
			((TMP_Text)m_mainSubTitleLabel).text = Localization.instance.Get("MENU_TUTO_DESCRIPTION_TITLE");
		}
		else
		{
			((TMP_Text)m_mainSubTitleLabel).text = Localization.instance.Get("MENU_TUTO_EFFECT_TITLE");
		}
		((TMP_Text)m_mainDescriptionLabel).text = TutorialItem.GetTextWithTextIcons(item.mainLocalizationKey, item.mainTextIcons);
	}

	private void ShowSecondaryLabel(TutorialItem item)
	{
		if (TutoType == TutorialItem.TUTORIAL_TYPE.CONTROLS)
		{
			((TMP_Text)m_secondarySubTitleLabel).text = Localization.instance.Get("MENU_TUTO_USE_TITLE");
		}
		else
		{
			((TMP_Text)m_secondarySubTitleLabel).text = Localization.instance.Get("MENU_TUTO_COUNTER_TITLE");
		}
		((TMP_Text)m_secondaryDescriptionLabel).text = TutorialItem.GetTextWithTextIcons(item.secondaryLocalizationKey, item.secondaryTextIcons);
	}

	private void ShowAdditionalImages(TutorialItem item)
	{
		for (int i = 0; i < item.additionalSprites.Length; i++)
		{
			((Component)m_additionalImages[i]).gameObject.SetActive(true);
			m_additionalImages[i].sprite = item.additionalSprites[i];
		}
		for (int j = item.additionalSprites.Length; j < m_additionalImages.Length; j++)
		{
			((Component)m_additionalImages[j]).gameObject.SetActive(false);
		}
	}
}
