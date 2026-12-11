using System;
using UnityEngine;

public class PanelKartIcon : MonoBehaviour
{
	public UISprite m_oCharacterIcon;

	public UISprite m_oKartIcon;

	public UISprite m_oCustomIcon;

	public UISprite m_oHatIcon;

	public Color NoneColor;

	[HideInInspector]
	public Color[] CharacterColor = new Color[Enum.GetValues(typeof(ECharacter)).Length - 1];

	private MenuSelectKart m_pMenuSelectKart;

	public void Start()
	{
		Transform parent = ((Component)this).transform.parent;
		m_pMenuSelectKart = ((Component)parent).GetComponent<MenuSelectKart>();
		while ((Object)(object)m_pMenuSelectKart == (Object)null)
		{
			parent = parent.parent;
			if (!Object.op_Implicit((Object)(object)parent))
			{
				break;
			}
			m_pMenuSelectKart = ((Component)parent).GetComponent<MenuSelectKart>();
		}
	}

	public void OnUpdatePanel()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)m_oCharacterIcon) && Object.op_Implicit((Object)(object)m_oHatIcon) && Object.op_Implicit((Object)(object)m_oKartIcon) && Object.op_Implicit((Object)(object)m_oCustomIcon))
		{
			PlayerConfigPrefabs playerConfigPrefabs = Singleton<GameConfigurator>.Instance.PlayerConfigPrefabs;
			PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(m_pMenuSelectKart.LocalPlayerIndex);
			KartCarac component = PlayerGameEntities.GetKartObject(playerConfigPrefabs.KartPrefab[(int)playerConfig.Kart]).GetComponent<KartCarac>();
			if (((Object)playerConfig.m_oHat).name.Contains("_Def"))
			{
				m_oHatIcon.color = NoneColor;
			}
			else
			{
				m_oHatIcon.color = CharacterColor[(int)playerConfig.m_oHat.Character];
			}
			if (((Object)playerConfig.m_oKartCustom).name.Contains("_Def"))
			{
				m_oCustomIcon.color = NoneColor;
			}
			else
			{
				m_oCustomIcon.color = CharacterColor[(int)playerConfig.m_oKartCustom.Owner];
			}
			m_oKartIcon.color = CharacterColor[(int)component.Owner];
			m_oCharacterIcon.color = CharacterColor[(int)playerConfig.Character];
		}
	}
}
