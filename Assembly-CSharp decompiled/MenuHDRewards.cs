using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDRewards : AbstractMenuHD
{
	public struct RewardUIElement
	{
		public string name;

		public string description;

		public string congratsMessage;

		public Sprite sprite;

		public Sprite raritySprite;
	}

	[SerializeField]
	private CommonMenuHeaderInfos m_trackTitle;

	[SerializeField]
	private TextMeshProUGUI m_congratulationText;

	[SerializeField]
	private TextMeshProUGUI m_rewardNameLabel;

	[SerializeField]
	private TextMeshProUGUI m_rewardCommentLabel;

	[SerializeField]
	private TextMeshProUGUI m_rewardCongratsMessage;

	[SerializeField]
	private Image m_rewardImage;

	[SerializeField]
	private Image m_rewardRarityImage;

	private RewardManager m_rewardManager;

	private AudioSource m_audioSrc;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		m_audioSrc = ((Component)this).GetComponent<AudioSource>();
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_trackTitle.InitHeaderInfos();
		m_trackTitle.SetTitleText(GetTrackTitleText());
		((TMP_Text)m_congratulationText).text = Localization.instance.Get("HUD_SUCCESS");
		m_rewardManager = Singleton<RewardManager>.Instance;
		Next();
	}

	public override void OnSubmitAction()
	{
		Next();
	}

	private void Next()
	{
		if (m_rewardManager.NextRewardToShow(out var reward))
		{
			m_audioSrc.Play();
			((TMP_Text)m_rewardNameLabel).text = reward.name;
			((TMP_Text)m_rewardCommentLabel).text = reward.description;
			((TMP_Text)m_rewardCongratsMessage).text = reward.congratsMessage;
			m_rewardImage.sprite = reward.sprite;
			((Component)m_rewardRarityImage).gameObject.SetActive((Object)(object)reward.raritySprite != (Object)null);
			m_rewardRarityImage.sprite = reward.raritySprite;
		}
		else
		{
			AskNextMenu(PAGE.PAUSE, this);
		}
	}

	private string GetTrackTitleText()
	{
		return Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
	}
}
