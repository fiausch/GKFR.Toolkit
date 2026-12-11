using System.Collections.Generic;
using UnityEngine;

public class MenuRewards : AbstractMenu
{
	public UILabel LbRewardName;

	public UILabel LbMessage;

	public UISprite Sprite;

	public UITexturePattern SpriteRarity;

	private AudioSource m_pAudioSource;

	public List<Animation> Animations = new List<Animation>();

	private bool m_bPlayedAnim;

	public override void Awake()
	{
		base.Awake();
		m_pAudioSource = ((Component)this).GetComponent<AudioSource>();
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public virtual void OnGoNext()
	{
		m_pMenuEntryPoint.SetStateDelay(Singleton<RewardManager>.Instance.GetState(), 0.1f);
	}

	public override void Update()
	{
		if (!m_bPlayedAnim && !LoadingManager.IsLoading())
		{
			m_bPlayedAnim = true;
			if (Object.op_Implicit((Object)(object)m_pAudioSource))
			{
				m_pAudioSource.Play();
			}
			foreach (Animation animation in Animations)
			{
				if (((Component)animation).gameObject.activeSelf)
				{
					animation.Play();
				}
			}
		}
		base.Update();
	}

	public Tuple<string, UIAtlas, string, ERarity> GetInfos(string Name, E_RewardType Type)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Object val = null;
		Tuple<string, UIAtlas, string, ERarity> tuple = new Tuple<string, UIAtlas, string, ERarity>();
		switch (Type)
		{
		case E_RewardType.Custom:
			val = (Object)(object)PlayerGameEntities.GetKartCustomObject(Name);
			if (val != (Object)null)
			{
				KartCustom component2 = ((GameObject)val).GetComponent<KartCustom>();
				tuple.Item1 = Localization.instance.Get(component2.TitleTextId);
				tuple.Item3 = component2.SpriteName;
				tuple.Item4 = component2.Rarity;
			}
			break;
		case E_RewardType.Hat:
			val = (Object)(object)PlayerGameEntities.GetHatObject(Name);
			if (val != (Object)null)
			{
				BonusCustom component3 = ((GameObject)val).GetComponent<BonusCustom>();
				tuple.Item1 = Localization.instance.Get(component3.TitleTextId);
				tuple.Item3 = component3.SpriteName;
				tuple.Item4 = component3.Rarity;
			}
			break;
		case E_RewardType.Kart:
			val = (Object)(object)PlayerGameEntities.GetKartObject("K" + Name[0] + "_body");
			if (val != (Object)null)
			{
				KartCarac component = ((GameObject)val).GetComponent<KartCarac>();
				tuple.Item1 = Localization.instance.Get(component.TitleTextId);
				tuple.Item3 = component.SpriteName;
				tuple.Item4 = ERarity.Unique;
			}
			break;
		}
		return tuple;
	}
}
