using Aube;
using UnityEngine;

public class RacePuzzlePiece : RaceItem
{
	public int Index;

	public bool m_bAlreadyTaken;

	public Material TransparentMaterial;

	public override void Awake()
	{
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL || Singleton<GameConfigurator>.Instance.IsNetworkGame)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		base.Awake();
		string piece = Singleton<GameConfigurator>.Instance.StartScene + "_" + Index;
		m_bAlreadyTaken = Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece);
		if (m_bAlreadyTaken)
		{
			Material[] materials = ((Component)this).GetComponent<Renderer>().materials;
			if (materials.Length == 1)
			{
				materials[0] = TransparentMaterial;
			}
			((Component)this).GetComponent<Renderer>().materials = materials;
		}
	}

	protected override void DoTrigger(RcVehicle pVehicle)
	{
		if (m_bAlreadyTaken)
		{
			return;
		}
		base.DoTrigger(pVehicle);
		if (Object.op_Implicit((Object)(object)pVehicle) && pVehicle.GetControlType() == RcVehicle.ControlType.Human)
		{
			Kart kart = (Kart)pVehicle;
			kart.TakePuzzlePiece(Index);
			kart.Driver.VibrationManager.Play(VibrationManager.Vibration.PUZZLEPICKUP);
		}
		bool flag = true;
		for (int i = 0; i < 2; i++)
		{
			if (i != Index)
			{
				string piece = Singleton<GameConfigurator>.Instance.StartScene + "_" + i;
				if (!Singleton<GameSaveManager>.Instance.IsPuzzlePieceUnlocked(piece))
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.FullPuzzle);
		}
		else
		{
			Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.TakePuzzle);
		}
		string piece2 = Singleton<GameConfigurator>.Instance.StartScene + "_" + Index;
		Singleton<RewardManager>.Instance.UnlockPuzzlePiece(Index);
		Singleton<GameSaveManager>.Instance.UnlockPuzzlePiece(piece2, save: false);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT12);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT03);
		Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT09);
		Singleton<GameSaveManager>.Instance.Save();
	}
}
