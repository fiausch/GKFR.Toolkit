using UnityEngine;

public class MenuRewardsCharacters : MenuRewards
{
	private ECharacter _character;

	public override void OnEnter()
	{
		base.OnEnter();
		_character = Singleton<RewardManager>.Instance.PopCharacter();
		LbRewardName.text = Localization.instance.Get("MENU_PERSO_" + _character);
		if ((Object)(object)Sprite != (Object)null)
		{
			((Component)Sprite).GetComponent<UITexturePattern>().ChangeTexture((int)_character);
		}
		LbMessage.text = Localization.instance.Get("MENU_REWARDS_PERSONNAGE");
	}

	public override void OnGoNext()
	{
		Singleton<GameSaveManager>.Instance.SetCharacterState(_character, UnlockableItemSate.NEWUNLOCKED, save: false);
		base.OnGoNext();
	}
}
