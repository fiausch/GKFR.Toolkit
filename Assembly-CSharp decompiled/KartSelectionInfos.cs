using System;
using System.Collections;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KartSelectionInfos : MonoBehaviour
{
	private enum GAUGE
	{
		SPEED,
		ACCELERATION,
		HANDLING,
		BONUS_SPEED,
		BONUS_ACCELERATION,
		BONUS_HANDLING,
		MALUS_SPEED,
		MALUS_ACCELERATION,
		MALUS_HANDLING
	}

	private class FillImage
	{
		public float startAmount;

		public float targetAmount;

		public Image image;
	}

	[Serializable]
	private class RarityGauges : EnumArray<KartSelectionUnlockInfos.RARITY, Image>
	{
	}

	[Serializable]
	private class RaritySprites : EnumArray<KartSelectionUnlockInfos.RARITY, Sprite>
	{
	}

	[Serializable]
	private class RarityColors : EnumArray<KartSelectionUnlockInfos.RARITY, Color>
	{
	}

	private const float DEFAULT_STAT = 0.5f;

	[SerializeField]
	private KartSelectionUnlockInfos m_unlockInfos;

	[Header("Selected item infos")]
	[SerializeField]
	private TextMeshProUGUI m_selectedItemName;

	[SerializeField]
	private TextMeshProUGUI m_selectedItemDescription;

	[Header("Hat bonus effect")]
	[SerializeField]
	private KartSelectionHatBonus m_hatBonus;

	[Header("Main Gauges")]
	[SerializeField]
	private float m_smoothDuration = 0.1f;

	[SerializeField]
	private Image m_speedGaugeImage;

	[SerializeField]
	private Image m_accelerationGaugeImage;

	[SerializeField]
	private Image m_handlingGaugeImage;

	[Header("Secondary Gauges")]
	[SerializeField]
	private Image m_speedGaugeBonusImage;

	[SerializeField]
	private Image m_speedGaugeMalusImage;

	[SerializeField]
	private Image m_accelerationGaugeBonusImage;

	[SerializeField]
	private Image m_accelerationGaugeMalusImage;

	[SerializeField]
	private Image m_handlingGaugeBonusImage;

	[SerializeField]
	private Image m_handlingGaugeMalusImage;

	[Header("Combination")]
	[SerializeField]
	private KartSelectionCombination m_combination;

	[SerializeField]
	private RectTransform m_defaultCombinationRoot;

	[SerializeField]
	private RectTransform m_garageCombinationRoot;

	[Header("Perfect combination gauge")]
	[SerializeField]
	private Image m_speedChessImage;

	[SerializeField]
	private Image m_accelerationChessImage;

	[SerializeField]
	private Image m_handlingChessImage;

	[SerializeField]
	private Animator m_perfectCombinationSpeedAnim;

	[SerializeField]
	private Animator m_perfectCombinationAccelerationAnim;

	[SerializeField]
	private Animator m_perfectCombinationHandlingAnim;

	[Header("Sprites & colors")]
	[SerializeField]
	private RaritySprites m_bonusGaugesSprites;

	[SerializeField]
	private RarityColors m_bonusChessColors;

	private Coroutine m_gaugeFillCo;

	private EnumArray<GAUGE, FillImage> m_currentFillImages = new EnumArray<GAUGE, FillImage>();

	private MenuHDKartSelection.KartSelectionCarac m_lastCaracs;

	public void Enter()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		RectTransform component = ((Component)m_combination).GetComponent<RectTransform>();
		if (!MenuHDKartSelection.Garage)
		{
			((Component)component).transform.SetParent((Transform)(object)m_defaultCombinationRoot);
		}
		else
		{
			((Component)component).transform.SetParent((Transform)(object)m_garageCombinationRoot);
		}
		component.anchoredPosition3D = Vector3.zero;
		if (MenuHDKartSelection.Garage)
		{
			m_unlockInfos.RegisterOnChangeRelay(OnChangeRarity, register: true);
		}
	}

	public void Exit()
	{
		if (MenuHDKartSelection.Garage)
		{
			m_unlockInfos.RegisterOnChangeRelay(OnChangeRarity, register: false);
		}
	}

	public void UpdateInfos(KartSelectionItem selectedItem, MenuHDKartSelection.KartSelectionCarac selectionCaracs)
	{
		UpdateSelectedItemInfos(selectedItem);
		UpdateGauges(selectionCaracs);
		m_hatBonus.OnChangeSelectedItem(selectedItem, selectionCaracs);
		m_combination.UpdateColors(selectionCaracs);
	}

	private void Awake()
	{
		foreach (GAUGE value in Enum.GetValues(typeof(GAUGE)))
		{
			m_currentFillImages[(int)value] = new FillImage();
		}
		m_currentFillImages[0].image = m_speedGaugeImage;
		m_currentFillImages[1].image = m_accelerationGaugeImage;
		m_currentFillImages[2].image = m_handlingGaugeImage;
		m_currentFillImages[3].image = m_speedGaugeBonusImage;
		m_currentFillImages[4].image = m_accelerationGaugeBonusImage;
		m_currentFillImages[5].image = m_handlingGaugeBonusImage;
		m_currentFillImages[6].image = m_speedGaugeMalusImage;
		m_currentFillImages[7].image = m_accelerationGaugeMalusImage;
		m_currentFillImages[8].image = m_handlingGaugeMalusImage;
	}

	private void UpdateSelectedItemInfos(KartSelectionItem item)
	{
		((TMP_Text)m_selectedItemName).text = Localization.instance.Get(item.IconCarac.TitleTextId);
		((TMP_Text)m_selectedItemDescription).text = Localization.instance.Get(item.IconCarac.InfoTextId);
	}

	private void UpdateGauges(MenuHDKartSelection.KartSelectionCarac caracs)
	{
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		m_lastCaracs = caracs;
		int customRarity = GetCustomRarity(caracs.custom);
		KartCustom kartCustom = (caracs.custom.IsDefault() ? caracs.custom : PlayerGameEntities.CustomGroups[(int)caracs.custom.CustomName][GkUtils.GetRarityEnum(customRarity)]);
		KartCustom spoilerCarac = PlayerGameEntities.CustomGroups[0][ERarity.Base];
		GkUtils.ComputedStatsModifiers computedStatsModifiers = GkUtils.ComputeStatsModifiers(caracs.kart, caracs.character, spoilerCarac, caracs.hat);
		GkUtils.ComputedStatsModifiers computedStatsModifiers2 = GkUtils.ComputeStatsModifiers(caracs.kart, caracs.character, kartCustom, caracs.hat);
		float bonusStat = computedStatsModifiers2.TopSpeed - computedStatsModifiers.TopSpeed;
		float bonusStat2 = computedStatsModifiers2.Acceleration - computedStatsModifiers.Acceleration;
		float bonusStat3 = computedStatsModifiers2.Handling - computedStatsModifiers.Handling;
		if (Mathf.Abs(computedStatsModifiers2.TopSpeed) > 0.5f || Mathf.Abs(computedStatsModifiers2.Acceleration) > 0.5f || Mathf.Abs(computedStatsModifiers2.Handling) > 0.5f)
		{
			Log.Error("KartSelection: Gauge for Speed or Acceleration or Handling out of bound");
		}
		m_currentFillImages[0].targetAmount = 0.5f + computedStatsModifiers.TopSpeed;
		m_currentFillImages[1].targetAmount = 0.5f + computedStatsModifiers.Acceleration;
		m_currentFillImages[2].targetAmount = 0.5f + computedStatsModifiers.Handling;
		UpdateAdditionalGaugeFillImage(GAUGE.BONUS_SPEED, GAUGE.MALUS_SPEED, m_speedGaugeBonusImage, m_speedGaugeMalusImage, bonusStat, computedStatsModifiers2.TopSpeed);
		UpdateAdditionalGaugeFillImage(GAUGE.BONUS_ACCELERATION, GAUGE.MALUS_ACCELERATION, m_accelerationGaugeBonusImage, m_accelerationGaugeMalusImage, bonusStat2, computedStatsModifiers2.Acceleration);
		UpdateAdditionalGaugeFillImage(GAUGE.BONUS_HANDLING, GAUGE.MALUS_HANDLING, m_handlingGaugeBonusImage, m_handlingGaugeMalusImage, bonusStat3, computedStatsModifiers2.Handling);
		Sprite sprite = m_bonusGaugesSprites[customRarity];
		m_speedGaugeBonusImage.sprite = sprite;
		m_accelerationGaugeBonusImage.sprite = sprite;
		m_handlingGaugeBonusImage.sprite = sprite;
		bool flag = GkUtils.IsPerfectCombination(caracs.character, caracs.kart, caracs.hat, kartCustom);
		m_perfectCombinationSpeedAnim.SetBool("Gauge_bestCombinaison", flag);
		m_perfectCombinationAccelerationAnim.SetBool("Gauge_bestCombinaison", flag);
		m_perfectCombinationHandlingAnim.SetBool("Gauge_bestCombinaison", flag);
		((Graphic)m_speedChessImage).color = m_bonusChessColors[customRarity];
		((Graphic)m_accelerationChessImage).color = m_bonusChessColors[customRarity];
		((Graphic)m_handlingChessImage).color = m_bonusChessColors[customRarity];
		if (m_gaugeFillCo != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_gaugeFillCo);
		}
		m_gaugeFillCo = ((MonoBehaviour)this).StartCoroutine(UpdateGaugesFillAmount());
	}

	private void UpdateAdditionalGaugeFillImage(GAUGE gaugeTypeBonus, GAUGE gaugeTypeMalus, Image bonusGauge, Image malusGauge, float bonusStat, float finalStat)
	{
		if (bonusStat > 0f)
		{
			m_currentFillImages[(int)gaugeTypeMalus].targetAmount = 1f - (0.5f + finalStat - bonusStat);
			m_currentFillImages[(int)gaugeTypeBonus].targetAmount = 0.5f + finalStat;
		}
		else
		{
			m_currentFillImages[(int)gaugeTypeBonus].targetAmount = 0.5f + finalStat - bonusStat;
			m_currentFillImages[(int)gaugeTypeMalus].targetAmount = 1f - (0.5f + finalStat);
		}
	}

	private IEnumerator UpdateGaugesFillAmount()
	{
		foreach (GAUGE value in Enum.GetValues(typeof(GAUGE)))
		{
			m_currentFillImages[(int)value].startAmount = m_currentFillImages[(int)value].image.fillAmount;
		}
		float elapsedTime = 0f;
		while (elapsedTime < m_smoothDuration)
		{
			elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, m_smoothDuration);
			float num = elapsedTime / m_smoothDuration;
			foreach (GAUGE value2 in Enum.GetValues(typeof(GAUGE)))
			{
				FillImage fillImage = m_currentFillImages[(int)value2];
				fillImage.image.fillAmount = Mathf.Lerp(fillImage.startAmount, fillImage.targetAmount, num);
			}
			yield return null;
		}
		m_gaugeFillCo = null;
	}

	private int GetCustomRarity(KartCustom kartCustom)
	{
		if (MenuHDKartSelection.Garage)
		{
			return (int)m_unlockInfos.SelectedCustomRarity;
		}
		return GkUtils.GetRarityValue(kartCustom.Rarity);
	}

	private void OnChangeRarity()
	{
		UpdateGauges(m_lastCaracs);
	}
}
