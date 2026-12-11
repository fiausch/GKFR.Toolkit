using UnityEngine;

public class HUDResultsChampionship : MonoBehaviour
{
	public UILabel ChampionshipName;

	public UILabel Summary;

	public UITexturePattern Cup;

	public GameObject Halo;

	public UITexturePattern DifficultyIcon;

	public UITexturePattern ChampionshipIcon;

	public UITexturePattern Position;

	public GameObject FacebookButton;

	public void Start()
	{
		int num = 0;
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.RankingManager.RaceScoreCount(); i++)
		{
			ChampionShipScoreData championshipScoreData = Singleton<GameConfigurator>.Instance.RankingManager.GetChampionshipScoreData(i);
			if (!championshipScoreData.IsAI)
			{
				num = championshipScoreData.ChampionshipPosition;
				break;
			}
		}
		if ((Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			ChampionshipName.text = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
		}
		ChampionshipIcon.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
		DifficultyIcon.ChangeTexture((int)Singleton<GameConfigurator>.Instance.Difficulty);
		Position.ChangeTexture(num);
		if (num < 3)
		{
			Cup.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index * 3 + num);
			Halo.SetActive(true);
		}
		else
		{
			((Component)Cup).gameObject.SetActive(false);
			Halo.SetActive(false);
		}
		UILabel summary = Summary;
		Localization instance = Localization.instance;
		string key;
		if (num >= 3)
		{
			key = "HUD_RESULTS_FAILED";
		}
		else
		{
			key = ((num == 0) ? "HUD_FINISHRACE_FINISHFIRST" : "HUD_RESULTS_CONGRATS");
		}
		summary.text = instance.Get(key);
		FacebookButton.SetActive(false);
	}

	public void OnFacebook()
	{
	}
}
