using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingTips : MonoBehaviour
{
	[SerializeField]
	private Image m_mainImage;

	[SerializeField]
	private TextMeshProUGUI m_titleLabel;

	[SerializeField]
	private TextMeshProUGUI m_descriptionLabel;

	[SerializeField]
	private Image[] m_additionalImages;

	[SerializeField]
	private TextMeshProUGUI m_counterLabel;

	private Localization m_localization;

	public void DisplayRandomTip()
	{
		if ((Object)(object)Aube.Singleton<EntryPoint>.Instance == (Object)null)
		{
			return;
		}
		m_localization = Localization.instance;
		((Component)this).gameObject.SetActive((Object)(object)m_localization != (Object)null);
		((Component)m_counterLabel).gameObject.SetActive(false);
		for (int i = 0; i < m_additionalImages.Length; i++)
		{
			((Component)m_additionalImages[i]).gameObject.SetActive(false);
		}
		if (((Component)this).gameObject.activeSelf)
		{
			if (Random.Range(0, 2) == 0)
			{
				DisplayRandomControlsTip();
			}
			else
			{
				DisplayRandomBonusTip();
			}
		}
	}

	private void DisplayRandomControlsTip()
	{
		((Component)((Component)m_mainImage).transform.parent).gameObject.SetActive(false);
		int a_index = Random.Range(0, PlayerGameEntities.TutoControlsItems.Length);
		TutorialItem tutorialItem = PlayerGameEntities.TutoControlsItems[a_index];
		((TMP_Text)m_titleLabel).text = m_localization.Get(tutorialItem.titleLocalizationKey);
		((TMP_Text)m_descriptionLabel).text = TutorialItem.GetTextWithTextIcons(tutorialItem.secondaryLocalizationKey, tutorialItem.secondaryTextIcons);
		for (int i = 0; i < tutorialItem.additionalSprites.Length; i++)
		{
			((Component)m_additionalImages[i]).gameObject.SetActive(true);
			m_additionalImages[i].sprite = tutorialItem.additionalSprites[i];
		}
	}

	private void DisplayRandomBonusTip()
	{
		((Component)((Component)m_mainImage).transform.parent).gameObject.SetActive(true);
		int a_index = Random.Range(0, PlayerGameEntities.TutoBonusItems.Length);
		TutorialItem tutorialItem = PlayerGameEntities.TutoBonusItems[a_index];
		m_mainImage.sprite = UISprites.TutoBonusIcons[(int)tutorialItem.bonusType];
		((TMP_Text)m_titleLabel).text = m_localization.Get(tutorialItem.titleLocalizationKey);
		if (Random.Range(0, 2) == 0)
		{
			((TMP_Text)m_descriptionLabel).text = TutorialItem.GetTextWithTextIcons(tutorialItem.mainLocalizationKey, tutorialItem.mainTextIcons);
			return;
		}
		((TMP_Text)m_descriptionLabel).text = TutorialItem.GetTextWithTextIcons(tutorialItem.secondaryLocalizationKey, tutorialItem.secondaryTextIcons);
		((Component)m_counterLabel).gameObject.SetActive(true);
		((TMP_Text)m_counterLabel).text = m_localization.Get("MENU_TUTO_COUNTER_TITLE");
		for (int i = 0; i < tutorialItem.additionalSprites.Length; i++)
		{
			((Component)m_additionalImages[i]).gameObject.SetActive(true);
			m_additionalImages[i].sprite = tutorialItem.additionalSprites[i];
		}
	}
}
