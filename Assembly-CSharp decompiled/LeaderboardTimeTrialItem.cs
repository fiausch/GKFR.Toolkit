using System;
using Aube;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardTimeTrialItem : MonoBehaviour
{
	private enum COMBINATION_CATEGORY
	{
		CHARACTER,
		KART,
		HAT,
		CUSTOM
	}

	[Serializable]
	private class ConfigImages : EnumArray<COMBINATION_CATEGORY, Image>
	{
	}

	[SerializeField]
	private Image m_rankLaurels;

	[SerializeField]
	private Image m_rankImage;

	[SerializeField]
	private TextMeshProUGUI m_rankText;

	[SerializeField]
	private TextMeshProUGUI m_nicknameText;

	[SerializeField]
	private ConfigImages m_combinationImages;

	[SerializeField]
	private TextMeshProUGUI m_bestTimeText;

	private LeaderboardTimeTrialItemCommonParameters m_commonParameters;

	private Image m_backgroundImage;

	private ConfigImages m_combinationBackgroundImages = new ConfigImages();

	public LeaderboardTimeTrialInfo Info { get; private set; }

	public void UpdateInfo(LeaderboardTimeTrialInfo newInfo)
	{
		((Component)this).gameObject.SetActive(true);
		Info = newInfo;
		((TMP_Text)m_nicknameText).text = newInfo.nickname;
		UpdateRank(newInfo.rank);
		UpdateCombination(newInfo.character, newInfo.kart, newInfo.hat, newInfo.custom);
		UpdateBestTime(newInfo.bestTime);
		UpdateColors(newInfo.rowIndex, newInfo.isPlayer, newInfo.isPlayer);
	}

	public void ShowNormal()
	{
		UpdateColors(Info.rowIndex, Info.isPlayer, isSelected: false);
	}

	public void ShowSelected()
	{
		UpdateColors(Info.rowIndex, Info.isPlayer, isSelected: true);
	}

	public void Reset()
	{
		((Component)this).gameObject.SetActive(false);
	}

	private void Awake()
	{
		m_commonParameters = ((Component)((Component)this).transform.parent).GetComponent<LeaderboardTimeTrialItemCommonParameters>();
		m_backgroundImage = ((Component)this).GetComponent<Image>();
		for (int i = 0; i < m_combinationImages.Length; i++)
		{
			m_combinationBackgroundImages[i] = ((Component)((Component)m_combinationImages[i]).transform.parent).GetComponent<Image>();
		}
	}

	private void UpdateRank(int rank)
	{
		bool flag = rank < 3;
		((Component)m_rankImage).gameObject.SetActive(flag);
		((Component)m_rankText).gameObject.SetActive(!flag);
		if (flag)
		{
			Image rankLaurels = m_rankLaurels;
			if (rankLaurels != null)
			{
				((Component)rankLaurels).gameObject.SetActive(rank == 0);
			}
			m_rankImage.sprite = UISprites.RankIcons[rank];
		}
		else
		{
			((TMP_Text)m_rankText).text = (rank + 1).ToString();
		}
	}

	private void UpdateCombination(CharacterCarac character, KartCarac kart, BonusCustom hat, KartCustom custom)
	{
		m_combinationImages[0].sprite = UISprites.CharactersFaces[(int)character.Owner];
		m_combinationImages[1].sprite = UISprites.KartIcons[(int)kart.Owner];
		m_combinationImages[2].sprite = UISprites.HatIcons[((Object)hat).name];
		m_combinationImages[3].sprite = UISprites.KartCustomIcons[((Object)custom).name];
	}

	private void UpdateBestTime(int bestTime)
	{
		if (bestTime < 0)
		{
			bestTime = 0;
		}
		((TMP_Text)m_bestTimeText).text = TimeSpan.FromMilliseconds((double)bestTime).FormatRaceTime();
	}

	private void UpdateColors(int rowIndex, bool isPlayer, bool isSelected)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Color backgroundColor;
		Sprite slotBackground;
		if (isSelected)
		{
			m_commonParameters.GetSelectedSprites(out backgroundColor, out slotBackground);
		}
		else if (isPlayer)
		{
			m_commonParameters.GetPlayerSprites(out backgroundColor, out slotBackground);
		}
		else if ((rowIndex + 1) % 2 == 0)
		{
			m_commonParameters.GetEvenSprites(out backgroundColor, out slotBackground);
		}
		else
		{
			m_commonParameters.GetOddSprites(out backgroundColor, out slotBackground);
		}
		((Graphic)m_backgroundImage).color = backgroundColor;
		for (int i = 0; i < m_combinationBackgroundImages.Length; i++)
		{
			m_combinationBackgroundImages[i].sprite = slotBackground;
		}
	}
}
