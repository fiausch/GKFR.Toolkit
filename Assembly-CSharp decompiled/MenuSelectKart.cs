using System;
using System.Collections.Generic;
using Aube;
using Rewired;
using UnityEngine;

public class MenuSelectKart : AbstractMenu
{
	public GameObject m_oScrollPanel;

	public GameObject m_oButtonItemTemplate;

	public GameObject m_oKartPreview;

	public UILabel m_oItemTitle;

	public UILabel m_oItemDescription;

	public GameObject m_oBuyItemButton;

	private int m_iCurrentTab;

	private Transform m_oGrid;

	private bool m_bNeedSelectTabAtUpdate;

	private bool m_bNeedGoBuyCoins;

	private bool m_bBackToPreviousState;

	private IconCarac m_pIconSelected;

	private Transform m_oBtnItemSelected;

	public GameObject m_oPanelDataKart;

	public GameObject m_oPanelDataIcon;

	public GameObject m_oButtonCoins;

	public GameObject m_oButtonNext;

	public GameObject m_oButtonPersonage;

	public GameObject NetworkReady;

	public UIPanel m_oPanelText;

	public GameObject m_oPanelInApp;

	public UILabel m_oInAppTitle;

	public UILabel m_oInAppDescription;

	public UILabel m_oInAppPrice;

	public UIAtlas m_oAdvAtlas;

	private ECharacter m_eLastValidCharacter;

	private ECharacter m_eLastValidKart;

	private BonusCustom m_oLastValidHat;

	private KartCustom m_oLastValidKartCustom;

	public int m_iTimeLimit = 25;

	public int m_iStartDisplaying = 10;

	public UILabel m_oTimerLabel;

	private float m_elapsedTime;

	private bool m_bLimitTime;

	private float m_fElapsedTime;

	private bool m_bTrackInfoLoadingDone;

	public AudioSource CustomSound;

	public AudioSource HatSound;

	public AudioSource CoinsSound;

	public UILabel TrackName;

	public UITexturePattern ChampionshipIcon;

	public UITexturePattern GameModeIcon;

	public UITexturePattern DifficultyIcon;

	public List<UITexturePattern> ClientState;

	public GameObject ClientStateGO;

	public GameObject AnchorTopLeft;

	public Camera m_oCameraShop;

	public bool ShowShop;

	private bool CameraZoomOnKart;

	private List<InAppCarac> m_oCoinsCaracList = new List<InAppCarac>();

	public int LocalPlayerIndex { get; set; }

	private PlayerConfig CurrentPlayerConfig => Singleton<GameConfigurator>.Instance.GetPlayerConfig(LocalPlayerIndex);

	public GameObject ButtonPersonage
	{
		get
		{
			if (!Object.op_Implicit((Object)(object)m_oButtonPersonage))
			{
				m_oButtonPersonage = GameObject.Find("ButtonPersonage");
			}
			return m_oButtonPersonage;
		}
	}

	public override void Awake()
	{
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Invalid comparison between Unknown and I4
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Invalid comparison between Unknown and I4
		base.Awake();
		InAppManager instance = Singleton<InAppManager>.Instance;
		instance.OnPurchaseSucceed = (AInAppService.PurchaseDelegate)Delegate.Combine(instance.OnPurchaseSucceed, new AInAppService.PurchaseDelegate(PurchaseSucceed));
		InAppManager instance2 = Singleton<InAppManager>.Instance;
		instance2.OnPurchaseFailed = (AInAppService.PurchaseDelegate)Delegate.Combine(instance2.OnPurchaseFailed, new AInAppService.PurchaseDelegate(PurchaseFailed));
		InAppManager instance3 = Singleton<InAppManager>.Instance;
		instance3.OnPurchaseCancelled = (AInAppService.PurchaseDelegate)Delegate.Combine(instance3.OnPurchaseCancelled, new AInAppService.PurchaseDelegate(PurchaseFailed));
		m_oGrid = m_oScrollPanel.transform.GetChild(0);
		m_bNeedSelectTabAtUpdate = true;
		m_bNeedGoBuyCoins = false;
		string custom = "";
		string hat = "";
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(LocalPlayerIndex);
		Singleton<GameSaveManager>.Instance.GetPlayerConfig(out var character, out var kart, out custom, out hat);
		playerConfig.Character = character;
		playerConfig.Kart = kart;
		if (playerConfig.Character == ECharacter.NONE)
		{
			playerConfig.Character = ECharacter.GARFIELD;
		}
		else
		{
			UnlockableItemSate characterState = Singleton<GameSaveManager>.Instance.GetCharacterState(playerConfig.Character);
			if (characterState == UnlockableItemSate.NEWUNLOCKED || characterState == UnlockableItemSate.UNLOCKED)
			{
				m_eLastValidCharacter = playerConfig.Character;
			}
			else
			{
				m_eLastValidCharacter = ECharacter.GARFIELD;
			}
		}
		if (playerConfig.Kart == ECharacter.NONE)
		{
			playerConfig.Kart = ECharacter.JON;
		}
		else
		{
			UnlockableItemSate characterState = Singleton<GameSaveManager>.Instance.GetKartState(playerConfig.Kart);
			if (characterState == UnlockableItemSate.NEWUNLOCKED || characterState == UnlockableItemSate.UNLOCKED)
			{
				m_eLastValidKart = playerConfig.Kart;
			}
			else
			{
				m_eLastValidKart = ECharacter.JON;
			}
		}
		if (hat == "None")
		{
			hat = playerConfig.Character.ToString()[0] + "_DefaultHat";
		}
		else
		{
			UnlockableItemSate characterState = Singleton<GameSaveManager>.Instance.GetHatState(hat);
			if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
			{
				hat = playerConfig.Character.ToString()[0] + "_DefaultHat";
			}
		}
		foreach (BonusCustom hat2 in PlayerGameEntities.HatList)
		{
			if (((Object)hat2).name == hat)
			{
				m_oLastValidHat = hat2;
				playerConfig.m_oHat = hat2;
			}
		}
		if (custom == "None")
		{
			custom = "K" + playerConfig.Kart.ToString()[0] + "C_Default";
		}
		else
		{
			UnlockableItemSate characterState = Singleton<GameSaveManager>.Instance.GetCustomState(custom);
			if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
			{
				custom = "K" + playerConfig.Kart.ToString()[0] + "C_Default";
			}
		}
		foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
		{
			if (((Object)kartCustom).name == custom)
			{
				m_oLastValidKartCustom = kartCustom;
				playerConfig.m_oKartCustom = kartCustom;
			}
		}
		if ((int)Application.platform == 11 || (int)Application.platform == 8)
		{
			ShowShop = true;
		}
	}

	public void OnDestroy()
	{
		InAppManager instance = Singleton<InAppManager>.Instance;
		instance.OnPurchaseSucceed = (AInAppService.PurchaseDelegate)Delegate.Remove(instance.OnPurchaseSucceed, new AInAppService.PurchaseDelegate(PurchaseSucceed));
		InAppManager instance2 = Singleton<InAppManager>.Instance;
		instance2.OnPurchaseFailed = (AInAppService.PurchaseDelegate)Delegate.Remove(instance2.OnPurchaseFailed, new AInAppService.PurchaseDelegate(PurchaseFailed));
		InAppManager instance3 = Singleton<InAppManager>.Instance;
		instance3.OnPurchaseCancelled = (AInAppService.PurchaseDelegate)Delegate.Remove(instance3.OnPurchaseCancelled, new AInAppService.PurchaseDelegate(PurchaseFailed));
		m_oCoinsCaracList.Clear();
	}

	public override void OnEnter()
	{
		OnEnter(0);
	}

	public override void OnEnter(int iEntryPoint)
	{
		base.OnEnter();
		NetworkReady.SetActive(false);
		if (ShowShop)
		{
			m_oButtonCoins.SetActive(true);
		}
		else
		{
			m_oButtonCoins.SetActive(false);
		}
		if (GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.SetTrack((int)Singleton<GameConfigurator>.Instance.GameModeType, Singleton<GameConfigurator>.Instance.ChampionShipData.Index, Singleton<GameConfigurator>.Instance.CurrentTrackIndex, (int)Singleton<GameConfigurator>.Instance.Difficulty);
		}
		if (iEntryPoint == 1)
		{
			((Component)m_oPanelText).gameObject.SetActive(false);
			m_oPanelInApp.SetActive(true);
			m_oBuyItemButton.SetActive(false);
			AnchorTopLeft.SetActive(false);
			ClientStateGO.SetActive(false);
		}
		else
		{
			((Component)m_oPanelText).gameObject.SetActive(true);
			m_oPanelInApp.SetActive(false);
			AnchorTopLeft.SetActive(true);
			DifficultyIcon.ChangeTexture((int)Singleton<GameConfigurator>.Instance.Difficulty);
			if ((GkNetMgr.Instance.IsDisconnected || GkNetMgr.Instance.TrackChoiceReceived) && (Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
			{
				UpdateTrackInfo();
			}
			else
			{
				m_bTrackInfoLoadingDone = false;
			}
			ClientStateGO.SetActive(GkNetMgr.Instance.IsConnected);
		}
		m_oButtonNext.SetActive(GkNetMgr.Instance.IsDisconnected);
		if (Object.op_Implicit((Object)(object)m_oKartPreview))
		{
			m_oKartPreview.SendMessage("Init");
		}
		if (!m_bNeedSelectTabAtUpdate)
		{
			int iCurrentTab = m_iCurrentTab;
			m_iCurrentTab = -1;
			OnSelectTab(iCurrentTab);
			UpdatePreviewKart();
		}
		if (iEntryPoint == 1)
		{
			if (!m_bNeedSelectTabAtUpdate)
			{
				OpenBuyCoinsTab(false);
			}
			else
			{
				m_bNeedGoBuyCoins = true;
			}
		}
		m_bBackToPreviousState = iEntryPoint != 0;
		if (GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnEndSynchronization, register: true);
		}
		if ((Object)(object)m_oTimerLabel != (Object)null)
		{
			((Behaviour)m_oTimerLabel).enabled = false;
		}
		m_elapsedTime = 0f;
		ReInput.players.GetPlayer(0).AddInputEventDelegate((Action<InputActionEventData>)OnToggleZoomKart, (UpdateLoopType)0, (InputActionEventType)3, "Tertiary");
	}

	private void UpdateTrackInfo()
	{
		ChampionshipIcon.ChangeTexture(Singleton<GameConfigurator>.Instance.ChampionShipData.Index);
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.CHAMPIONSHIP)
		{
			TrackName.text = Singleton<GameConfigurator>.Instance.ChampionShipData.ChampionShipName;
			GameModeIcon.ChangeTexture(0);
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.SINGLE)
		{
			GameModeIcon.ChangeTexture(1);
			TrackName.text = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
		}
		else if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			GameModeIcon.ChangeTexture(2);
			TrackName.text = Singleton<GameConfigurator>.Instance.ChampionShipData.TracksName[Singleton<GameConfigurator>.Instance.CurrentTrackIndex];
		}
		m_bTrackInfoLoadingDone = true;
	}

	public override void OnExit()
	{
		GkNetMgr.Instance.RegisterSynchronizationEndedListener(OnEndSynchronization, register: false);
		ReInput.players.GetPlayer(0).RemoveInputEventDelegate((Action<InputActionEventData>)OnToggleZoomKart);
		if (Object.op_Implicit((Object)(object)m_oKartPreview))
		{
			m_oKartPreview.SendMessage("DestroyKartPreview");
		}
		base.OnExit();
	}

	public void LateUpdate()
	{
		if (m_bNeedSelectTabAtUpdate)
		{
			int iCurrentTab = m_iCurrentTab;
			m_iCurrentTab = -1;
			OnSelectTab(iCurrentTab);
			UpdatePreviewKart();
			if (m_bNeedGoBuyCoins)
			{
				OpenBuyCoinsTab(false);
				m_bNeedGoBuyCoins = false;
			}
			m_bNeedSelectTabAtUpdate = false;
		}
		if (m_bLimitTime)
		{
			m_fElapsedTime += Time.deltaTime;
			if (m_fElapsedTime > (float)(m_iTimeLimit - m_iStartDisplaying))
			{
				((Behaviour)m_oTimerLabel).enabled = true;
				m_oTimerLabel.text = ((int)((float)m_iTimeLimit - m_fElapsedTime)).ToString();
				if (m_fElapsedTime >= (float)m_iTimeLimit)
				{
					((Behaviour)m_oTimerLabel).enabled = false;
					m_bLimitTime = false;
					RevertToLastValidState();
					Go();
				}
			}
		}
		m_elapsedTime += Time.deltaTime;
	}

	public override void Update()
	{
		if (!GkNetMgr.Instance.IsConnected)
		{
			return;
		}
		int num = 0;
		foreach (KeyValuePair<int, GkNetMgr.Player> player in GkNetMgr.Instance.Players)
		{
			_ = player;
			num++;
		}
		if (!m_bTrackInfoLoadingDone && GkNetMgr.Instance.TrackChoiceReceived && (Object)(object)Singleton<GameConfigurator>.Instance.ChampionShipData != (Object)null)
		{
			UpdateTrackInfo();
		}
	}

	public void OnButtonGo()
	{
		if (IsNextButtonValid(out var sItemTypeInvalidTextId))
		{
			Go();
			return;
		}
		PopupDialog popupDialog = (PopupDialog)m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, bSound: true);
		((Component)popupDialog).gameObject.SetActive(true);
		UILabel component = ((Component)popupDialog.Text).gameObject.GetComponent<UILabel>();
		if (Object.op_Implicit((Object)(object)component))
		{
			component.text = string.Format(Localization.instance.Get("MENU_SHOP_OBJECT_UNAVAILABLE"), Localization.instance.Get(sItemTypeInvalidTextId));
		}
	}

	private void RevertToLastValidState()
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		_ = Singleton<GameConfigurator>.Instance.PlayerConfigPrefabs;
		PlayerConfig currentPlayerConfig = CurrentPlayerConfig;
		UnlockableItemSate characterState = instance.GetCharacterState(currentPlayerConfig.Character);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			currentPlayerConfig.Character = m_eLastValidCharacter;
			if (currentPlayerConfig.m_oHat.Owner != ECharacter.NONE && currentPlayerConfig.m_oHat.Owner != m_eLastValidCharacter)
			{
				if (m_oLastValidHat.Owner == ECharacter.NONE || m_oLastValidHat.Owner == m_eLastValidCharacter)
				{
					currentPlayerConfig.m_oHat = m_oLastValidHat;
				}
				else
				{
					foreach (BonusCustom hat in PlayerGameEntities.HatList)
					{
						if (hat.Owner == m_eLastValidCharacter)
						{
							currentPlayerConfig.m_oHat = hat;
							break;
						}
					}
				}
			}
		}
		characterState = instance.GetKartState(currentPlayerConfig.Kart);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			currentPlayerConfig.Kart = m_eLastValidKart;
			if (currentPlayerConfig.m_oKartCustom.Character != ECharacter.NONE && currentPlayerConfig.m_oKartCustom.Character != m_eLastValidKart)
			{
				if (m_oLastValidKartCustom.Character == ECharacter.NONE || m_oLastValidKartCustom.Character == m_eLastValidKart)
				{
					currentPlayerConfig.m_oKartCustom = m_oLastValidKartCustom;
				}
				else
				{
					foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
					{
						if (kartCustom.Owner == m_eLastValidKart)
						{
							currentPlayerConfig.m_oKartCustom = kartCustom;
							break;
						}
					}
				}
			}
		}
		characterState = instance.GetHatState(((Object)currentPlayerConfig.m_oHat).name);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			currentPlayerConfig.m_oHat = m_oLastValidHat;
		}
		characterState = instance.GetCustomState(((Object)currentPlayerConfig.m_oKartCustom).name);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			currentPlayerConfig.m_oKartCustom = m_oLastValidKartCustom;
		}
	}

	public void OnButtonBack()
	{
		RevertToLastValidState();
		if (LocalPlayerIndex == 0)
		{
			PlayerConfig currentPlayerConfig = CurrentPlayerConfig;
			Singleton<GameSaveManager>.Instance.SetPlayerConfig(currentPlayerConfig.Character, currentPlayerConfig.Kart, ((Object)currentPlayerConfig.m_oKartCustom).name, ((Object)currentPlayerConfig.m_oHat).name, save: true);
		}
		_ = LogManager.Instance;
		if (m_bBackToPreviousState)
		{
			m_pMenuEntryPoint.SetState(EMenus.MENU_NONE);
			MenuManager.OrderPreviousMenu(PAGE.MAIN_MENU);
		}
		else
		{
			ActSwapMenu(GkNetMgr.Instance.IsConnected ? EMenus.MENU_MULTI_JOIN : EMenus.MENU_SELECT_TRACK);
		}
	}

	public void Go()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		PlayerConfig currentPlayerConfig = CurrentPlayerConfig;
		if (LocalPlayerIndex == 0)
		{
			Singleton<GameSaveManager>.Instance.SetPlayerConfig(currentPlayerConfig.Character, currentPlayerConfig.Kart, ((Object)currentPlayerConfig.m_oKartCustom).name, ((Object)currentPlayerConfig.m_oHat).name, save: true);
		}
		if (LogManager.Instance != null && ((int)Application.platform == 11 || (int)Application.platform == 8))
		{
			Singleton<GameOptionManager>.Instance.GetInputType();
			_ = 3;
		}
		if (GkNetMgr.Instance.IsConnected)
		{
			m_oButtonNext.SetActive(false);
			NetworkReady.SetActive(true);
			GkNetMgr.Instance.StartSynchronization(GkNetMgr.SynchroPoint.READY_TO_GO);
		}
		else
		{
			DoGoToRace();
		}
	}

	private void DoGoToRace()
	{
		LoadLevel(Singleton<GameConfigurator>.Instance.StartScene);
	}

	public void RemoveAllItems()
	{
		if (Object.op_Implicit((Object)(object)m_oScrollPanel) && Object.op_Implicit((Object)(object)m_oGrid))
		{
			for (int num = m_oGrid.childCount; num > 0; num--)
			{
				Object.Destroy((Object)(object)((Component)m_oGrid.GetChild(num - 1)).gameObject);
			}
		}
	}

	public void OnSelectTab(int iTab)
	{
		if (iTab != m_iCurrentTab)
		{
			bool active = true;
			m_iCurrentTab = iTab;
			RemoveAllItems();
			((Component)m_oPanelText).gameObject.SetActive(true);
			m_oPanelInApp.SetActive(false);
			switch (m_iCurrentTab)
			{
			case 0:
				InitCharacters();
				break;
			case 1:
				InitKarts();
				break;
			case 2:
				InitHats();
				break;
			case 3:
				InitKartCustoms();
				break;
			case 4:
			case 5:
				((Component)m_oPanelText).gameObject.SetActive(false);
				m_oPanelInApp.SetActive(true);
				m_oBuyItemButton.SetActive(false);
				active = false;
				InitCoins();
				break;
			}
			if (Object.op_Implicit((Object)(object)m_oPanelDataKart))
			{
				m_oPanelDataKart.SetActive(active);
			}
			if (Object.op_Implicit((Object)(object)m_oPanelDataIcon))
			{
				m_oPanelDataIcon.SetActive(active);
			}
		}
	}

	private BtnItem AddItem()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(m_oButtonItemTemplate);
		if (!Object.op_Implicit((Object)(object)val))
		{
			return null;
		}
		Vector3 position = val.transform.position;
		position.z = 0f;
		val.transform.position = position;
		val.transform.parent = ((Component)m_oGrid).transform;
		return val.GetComponent<BtnItem>();
	}

	public void InitCharacters()
	{
		if (!Object.op_Implicit((Object)(object)m_oScrollPanel) || !Object.op_Implicit((Object)(object)m_oButtonItemTemplate) || !Object.op_Implicit((Object)(object)m_oGrid))
		{
			return;
		}
		bool flag = false;
		Transform oBtn = null;
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		ECharacter character = CurrentPlayerConfig.Character;
		foreach (CharacterCarac character2 in PlayerGameEntities.CharacterList)
		{
			UnlockableItemSate characterState = instance.GetCharacterState(character2.Owner);
			BtnItem btnItem = AddItem();
			flag = ((character2.Owner == character) ? true : false);
			btnItem.Init(((Component)this).gameObject, m_oScrollPanel, character2.SpriteName, ERarity.Base, 0, (Object)(object)character2, characterState, flag);
			if (flag)
			{
				oBtn = ((Component)btnItem).gameObject.transform;
				UpdateTextPanel(character2, characterState);
			}
		}
		UpdatePanel(oBtn);
	}

	public void InitKarts()
	{
		if (!Object.op_Implicit((Object)(object)m_oScrollPanel) || !Object.op_Implicit((Object)(object)m_oButtonItemTemplate) || !Object.op_Implicit((Object)(object)m_oGrid))
		{
			return;
		}
		bool flag = true;
		Transform oBtn = null;
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		ECharacter kart = CurrentPlayerConfig.Kart;
		foreach (KartCarac kart2 in PlayerGameEntities.KartList)
		{
			UnlockableItemSate kartState = instance.GetKartState(kart2.Owner);
			BtnItem btnItem = AddItem();
			flag = ((kart2.Owner == kart) ? true : false);
			btnItem.Init(((Component)this).gameObject, m_oScrollPanel, kart2.SpriteName, ERarity.Base, Singleton<GameConfigurator>.Instance.PriceConfig.GetKartPrice(), (Object)(object)kart2, kartState, flag);
			if (flag)
			{
				oBtn = ((Component)btnItem).gameObject.transform;
				UpdateTextPanel(kart2, kartState);
			}
		}
		UpdatePanel(oBtn);
	}

	public void InitHats()
	{
		if (!Object.op_Implicit((Object)(object)m_oScrollPanel) || !Object.op_Implicit((Object)(object)m_oButtonItemTemplate) || !Object.op_Implicit((Object)(object)m_oGrid))
		{
			return;
		}
		bool flag = true;
		Transform oBtn = null;
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		ECharacter character = CurrentPlayerConfig.Character;
		string name = ((Object)CurrentPlayerConfig.m_oHat).name;
		foreach (BonusCustom hat in PlayerGameEntities.HatList)
		{
			if (hat.Owner != ECharacter.NONE && hat.Owner != character)
			{
				continue;
			}
			UnlockableItemSate hatState = instance.GetHatState(((Object)hat).name);
			if (hatState != UnlockableItemSate.HIDDEN || (hatState == UnlockableItemSate.HIDDEN && hat.Rarity == ERarity.Base))
			{
				BtnItem btnItem = AddItem();
				flag = ((((Object)hat).name == name) ? true : false);
				btnItem.Init(((Component)this).gameObject, m_oScrollPanel, hat.SpriteName, hat.Rarity, Singleton<GameConfigurator>.Instance.PriceConfig.GetHatPrice(hat.Rarity, hat.Owner == ECharacter.NONE), (Object)(object)hat, hatState, flag);
				if (flag)
				{
					oBtn = ((Component)btnItem).gameObject.transform;
					UpdateTextPanel(hat, hatState);
				}
			}
		}
		UpdatePanel(oBtn);
	}

	public void InitKartCustoms()
	{
		if (!Object.op_Implicit((Object)(object)m_oScrollPanel) || !Object.op_Implicit((Object)(object)m_oButtonItemTemplate))
		{
			return;
		}
		bool flag = true;
		Transform oBtn = null;
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		ECharacter kart = CurrentPlayerConfig.Kart;
		string name = ((Object)CurrentPlayerConfig.m_oKartCustom).name;
		foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
		{
			if (kartCustom.Character != ECharacter.NONE && kartCustom.Character != kart)
			{
				continue;
			}
			UnlockableItemSate customState = instance.GetCustomState(((Object)kartCustom).name);
			if (customState != UnlockableItemSate.HIDDEN || (customState == UnlockableItemSate.HIDDEN && kartCustom.Rarity == ERarity.Base))
			{
				BtnItem btnItem = AddItem();
				flag = ((((Object)kartCustom).name == name) ? true : false);
				btnItem.Init(((Component)this).gameObject, m_oScrollPanel, kartCustom.SpriteName, kartCustom.Rarity, Singleton<GameConfigurator>.Instance.PriceConfig.GetCustoPrice(kartCustom.Rarity), (Object)(object)kartCustom, customState, flag);
				if (flag)
				{
					oBtn = ((Component)btnItem).gameObject.transform;
					UpdateTextPanel(kartCustom, customState);
				}
			}
		}
		UpdatePanel(oBtn);
	}

	public void InitCoins()
	{
		if (!Object.op_Implicit((Object)(object)m_oScrollPanel) || !Object.op_Implicit((Object)(object)m_oButtonItemTemplate))
		{
			return;
		}
		bool flag = true;
		Transform oBtn = null;
		foreach (InAppCarac oCoinsCarac in m_oCoinsCaracList)
		{
			BtnItem btnItem = AddItem();
			btnItem.Init(((Component)this).gameObject, m_oScrollPanel, oCoinsCarac.SpriteName, ERarity.Base, 0, (Object)(object)oCoinsCarac, UnlockableItemSate.LOCKED, flag);
			if (flag)
			{
				flag = false;
				oBtn = ((Component)btnItem).gameObject.transform;
				UpdateInAppPanel(oCoinsCarac);
			}
		}
		UpdatePanel(oBtn);
	}

	public void OnClickItem(Object oData)
	{
		UnlockableItemSate unlockableItemSate = UnlockableItemSate.HIDDEN;
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		PlayerConfig currentPlayerConfig = CurrentPlayerConfig;
		switch (m_iCurrentTab)
		{
		case 0:
			currentPlayerConfig.Character = ((CharacterCarac)(object)oData).Owner;
			if (currentPlayerConfig.m_oHat.Owner != ECharacter.NONE && currentPlayerConfig.m_oHat.Owner != currentPlayerConfig.Character)
			{
				foreach (BonusCustom hat in PlayerGameEntities.HatList)
				{
					if (hat.Owner == currentPlayerConfig.Character)
					{
						currentPlayerConfig.m_oHat = hat;
						break;
					}
				}
			}
			unlockableItemSate = instance.GetCharacterState(((CharacterCarac)(object)oData).Owner);
			if (unlockableItemSate == UnlockableItemSate.NEWUNLOCKED || unlockableItemSate == UnlockableItemSate.UNLOCKED)
			{
				m_eLastValidCharacter = ((CharacterCarac)(object)oData).Owner;
				UnlockableItemSate hatState = instance.GetHatState(((Object)currentPlayerConfig.m_oHat).name);
				if (hatState == UnlockableItemSate.NEWUNLOCKED || hatState == UnlockableItemSate.UNLOCKED)
				{
					m_oLastValidHat = currentPlayerConfig.m_oHat;
				}
			}
			if (unlockableItemSate == UnlockableItemSate.NEWLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.LOCKED;
				instance.SetCharacterState(((CharacterCarac)(object)oData).Owner, UnlockableItemSate.LOCKED, save: true);
			}
			if (unlockableItemSate == UnlockableItemSate.NEWUNLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.UNLOCKED;
				instance.SetCharacterState(((CharacterCarac)(object)oData).Owner, UnlockableItemSate.UNLOCKED, save: true);
			}
			break;
		case 1:
			currentPlayerConfig.Kart = ((KartCarac)(object)oData).Owner;
			if (currentPlayerConfig.m_oKartCustom.Character != ECharacter.NONE && currentPlayerConfig.m_oKartCustom.Character != currentPlayerConfig.Kart)
			{
				foreach (KartCustom kartCustom in PlayerGameEntities.KartCustomList)
				{
					if (kartCustom.Character == currentPlayerConfig.Kart)
					{
						currentPlayerConfig.m_oKartCustom = kartCustom;
						break;
					}
				}
			}
			unlockableItemSate = instance.GetKartState(((KartCarac)(object)oData).Owner);
			if (unlockableItemSate == UnlockableItemSate.NEWLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.LOCKED;
				instance.SetKartState(((KartCarac)(object)oData).Owner, UnlockableItemSate.LOCKED, save: true);
			}
			if (unlockableItemSate == UnlockableItemSate.NEWUNLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.UNLOCKED;
				instance.SetKartState(((KartCarac)(object)oData).Owner, UnlockableItemSate.UNLOCKED, save: true);
			}
			if (unlockableItemSate == UnlockableItemSate.UNLOCKED)
			{
				m_eLastValidKart = ((KartCarac)(object)oData).Owner;
				UnlockableItemSate customState = instance.GetCustomState(((Object)currentPlayerConfig.m_oKartCustom).name);
				if (customState == UnlockableItemSate.NEWUNLOCKED || customState == UnlockableItemSate.UNLOCKED)
				{
					m_oLastValidKartCustom = currentPlayerConfig.m_oKartCustom;
				}
			}
			break;
		case 2:
			currentPlayerConfig.m_oHat = (BonusCustom)(object)oData;
			unlockableItemSate = instance.GetHatState(((Object)(BonusCustom)(object)oData).name);
			if (unlockableItemSate == UnlockableItemSate.NEWLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.LOCKED;
				instance.SetHatState(((Object)(BonusCustom)(object)oData).name, UnlockableItemSate.LOCKED, save: true);
			}
			if (unlockableItemSate == UnlockableItemSate.NEWUNLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.UNLOCKED;
				instance.SetHatState(((Object)(BonusCustom)(object)oData).name, UnlockableItemSate.UNLOCKED, save: true);
			}
			if (unlockableItemSate == UnlockableItemSate.UNLOCKED)
			{
				m_oLastValidHat = (BonusCustom)(object)oData;
			}
			if (Object.op_Implicit((Object)(object)HatSound))
			{
				HatSound.Play();
			}
			break;
		case 3:
			currentPlayerConfig.m_oKartCustom = (KartCustom)(object)oData;
			unlockableItemSate = instance.GetCustomState(((Object)(KartCustom)(object)oData).name);
			if (unlockableItemSate == UnlockableItemSate.NEWLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.LOCKED;
				instance.SetCustomState(((Object)(KartCustom)(object)oData).name, UnlockableItemSate.LOCKED, save: true);
			}
			if (unlockableItemSate == UnlockableItemSate.NEWUNLOCKED)
			{
				unlockableItemSate = UnlockableItemSate.UNLOCKED;
				instance.SetCustomState(((Object)(KartCustom)(object)oData).name, UnlockableItemSate.UNLOCKED, save: true);
			}
			if (Object.op_Implicit((Object)(object)CustomSound))
			{
				CustomSound.Play();
			}
			if (unlockableItemSate == UnlockableItemSate.UNLOCKED)
			{
				m_oLastValidKartCustom = (KartCustom)(object)oData;
			}
			break;
		case 4:
		case 5:
			unlockableItemSate = UnlockableItemSate.LOCKED;
			if (Object.op_Implicit((Object)(object)CoinsSound))
			{
				CoinsSound.Play();
			}
			break;
		}
		RefreshItem((Object)(object)(IconCarac)(object)oData, unlockableItemSate);
		UpdatePreviewKart();
		if (m_iCurrentTab == 5)
		{
			UpdateInAppPanel((IconCarac)(object)oData);
		}
		else
		{
			UpdateTextPanel((IconCarac)(object)oData, unlockableItemSate);
		}
	}

	private void UpdatePanel(Transform oBtn)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		((Component)m_oGrid).gameObject.SendMessage("Reposition");
		if (!Object.op_Implicit((Object)(object)oBtn))
		{
			return;
		}
		UIDraggablePanel component = m_oScrollPanel.GetComponent<UIDraggablePanel>();
		if (Object.op_Implicit((Object)(object)component))
		{
			UIPanel component2 = ((Component)component).GetComponent<UIPanel>();
			Bounds val = NGUIMath.CalculateRelativeWidgetBounds(((Component)component).transform, oBtn);
			Vector3 relative = new Vector3(component2.clipRange.x - (val.max.x + val.min.x) * 0.5f, 0f, 0f);
			SpringPanel component3 = ((Component)component2).gameObject.GetComponent<SpringPanel>();
			if (Object.op_Implicit((Object)(object)component3))
			{
				((Behaviour)component3).enabled = false;
			}
			component.MoveRelative(relative);
		}
	}

	private void UpdateTextPanel(IconCarac oCarac, UnlockableItemSate eState)
	{
		((Component)this).BroadcastMessage("OnUpdatePanel", (object)null, (SendMessageOptions)1);
		if (!Object.op_Implicit((Object)(object)oCarac) || !Object.op_Implicit((Object)(object)m_oItemTitle) || !Object.op_Implicit((Object)(object)m_oItemDescription))
		{
			return;
		}
		m_oItemTitle.text = Localization.instance.Get(oCarac.TitleTextId);
		if (m_oItemTitle.text.Length == 0)
		{
			m_oItemTitle.text = ((Object)oCarac).name;
		}
		m_oItemDescription.text = Localization.instance.Get(oCarac.InfoTextId);
		if (Object.op_Implicit((Object)(object)m_oBuyItemButton))
		{
			if (eState == UnlockableItemSate.LOCKED || eState == UnlockableItemSate.NEWLOCKED)
			{
				m_oBuyItemButton.SetActive(true);
			}
			else
			{
				m_oBuyItemButton.SetActive(false);
			}
			m_pIconSelected = oCarac;
		}
	}

	private void UpdateInAppPanel(IconCarac oCarac)
	{
		((Component)this).BroadcastMessage("OnUpdatePanel", (object)null, (SendMessageOptions)1);
		if (Object.op_Implicit((Object)(object)oCarac) && Object.op_Implicit((Object)(object)m_oItemTitle) && Object.op_Implicit((Object)(object)m_oItemDescription) && !((Object)(object)Aube.Singleton<EntryPoint>.Instance == (Object)null))
		{
			InAppProductData inAppData = Aube.Singleton<EntryPoint>.Instance.GetInAppData(((InAppCarac)oCarac).ProdutId);
			if (inAppData != null)
			{
				m_oInAppTitle.text = Localization.instance.Get(oCarac.TitleTextId);
				m_oInAppDescription.text = $"{((InAppCarac)oCarac).CoinsEarn:# ### ### ###}";
				m_oInAppPrice.text = inAppData.Price;
				m_oBuyItemButton.SetActive(false);
				m_pIconSelected = oCarac;
			}
		}
	}

	private bool IsNextButtonValid(out string sItemTypeInvalidTextId)
	{
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		sItemTypeInvalidTextId = "";
		UnlockableItemSate characterState = instance.GetCharacterState(CurrentPlayerConfig.Character);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			return false;
		}
		sItemTypeInvalidTextId = "MENU_SHOP_OBJECT_KART";
		characterState = instance.GetKartState(CurrentPlayerConfig.Kart);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			return false;
		}
		sItemTypeInvalidTextId = "MENU_SHOP_OBJECT_HAT";
		characterState = instance.GetHatState(((Object)CurrentPlayerConfig.m_oHat).name);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			return false;
		}
		sItemTypeInvalidTextId = "MENU_SHOP_OBJECT_CUSTO";
		characterState = instance.GetCustomState(((Object)CurrentPlayerConfig.m_oKartCustom).name);
		if (characterState != UnlockableItemSate.NEWUNLOCKED && characterState != UnlockableItemSate.UNLOCKED)
		{
			return false;
		}
		return true;
	}

	private void UpdatePreviewKart()
	{
		if (Object.op_Implicit((Object)(object)m_oKartPreview))
		{
			KartPreviewBuilder component = m_oKartPreview.GetComponent<KartPreviewBuilder>();
			PlayerConfig currentPlayerConfig = CurrentPlayerConfig;
			component.Build(currentPlayerConfig.Character, currentPlayerConfig.Kart, ((Object)currentPlayerConfig.m_oKartCustom).name, ((Object)currentPlayerConfig.m_oHat).name);
		}
	}

	private void RefreshItem(Object oItemData, UnlockableItemSate eState)
	{
		BtnItem[] componentsInChildren = ((Component)m_oGrid).GetComponentsInChildren<BtnItem>();
		foreach (BtnItem btnItem in componentsInChildren)
		{
			if (btnItem.IsDataEqual(oItemData))
			{
				btnItem.RefreshState(eState);
				break;
			}
		}
	}

	private void OpenBuyCoinsTab(object oActiveNextButton)
	{
		bool active = (bool)oActiveNextButton;
		if (Object.op_Implicit((Object)(object)m_oButtonCoins) && m_oButtonCoins.activeSelf)
		{
			m_oButtonCoins.SendMessage("OnClick");
		}
		else
		{
			ButtonPersonage.SendMessage("OnClick");
		}
		if (Object.op_Implicit((Object)(object)m_oButtonNext))
		{
			m_oButtonNext.SetActive(active);
		}
	}

	public void SetPanelTextAlpha(float fAlpha)
	{
		if (Object.op_Implicit((Object)(object)m_oPanelText))
		{
			m_oPanelText.alpha = Tricks.ComputeInertia(m_oPanelText.alpha, fAlpha, 0.15f, Time.deltaTime);
		}
	}

	private void OnEndSynchronization(GkNetMgr.SynchroPoint point)
	{
		if (point == GkNetMgr.SynchroPoint.READY_TO_GO && GkNetMgr.Instance.IsMasterClient)
		{
			GkNetMgr.Instance.GoToRace();
		}
	}

	protected override void OnNetworkEvent(GkNetMgr.Event evt)
	{
		switch (evt)
		{
		case GkNetMgr.Event.CONNECTION_LOST:
			ActSwapMenu(EMenus.MENU_WELCOME);
			m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_ERROR_NO_CONNECTION", bSound: false);
			break;
		case GkNetMgr.Event.MUST_GO_TO_RACE:
			DoGoToRace();
			break;
		}
	}

	private void OnToggleZoomKart(InputActionEventData data)
	{
		CameraZoomOnKart = !CameraZoomOnKart;
		((Component)m_oCamera).GetComponent<Animator>().SetBool("Show", CameraZoomOnKart);
		((Component)m_oMenuCamera).gameObject.SetActive(!CameraZoomOnKart);
	}

	public void OnPurchase()
	{
		int num = 0;
		switch (m_iCurrentTab)
		{
		case 0:
			return;
		case 1:
			num = Singleton<GameConfigurator>.Instance.PriceConfig.GetKartPrice();
			break;
		case 2:
			num = Singleton<GameConfigurator>.Instance.PriceConfig.GetHatPrice(((BonusCustom)m_pIconSelected).Rarity, ((BonusCustom)m_pIconSelected).Owner == ECharacter.NONE);
			break;
		case 3:
			num = Singleton<GameConfigurator>.Instance.PriceConfig.GetCustoPrice(((KartCustom)m_pIconSelected).Rarity);
			break;
		case 4:
		case 5:
			OnPopupShow();
			Singleton<InAppManager>.Instance.PurchaseProduct(((InAppCarac)m_pIconSelected).ProdutId);
			return;
		}
		m_pMenuEntryPoint.ShowPurchasePopup(string.Format(Localization.instance.Get("MENU_POPUP_BUY_ITEM_CONFIRMATION"), Localization.instance.Get(m_pIconSelected.TitleTextId), num), num, PurchaseItem, OpenBuyCoinsTab, true);
	}

	public void PurchaseItem(object oParam)
	{
		switch (m_iCurrentTab)
		{
		case 0:
			return;
		case 1:
			Singleton<GameSaveManager>.Instance.SetKartState(((KartCarac)m_pIconSelected).Owner, UnlockableItemSate.UNLOCKED, save: true);
			break;
		case 2:
			Singleton<GameSaveManager>.Instance.SetHatState(((Object)(BonusCustom)m_pIconSelected).name, UnlockableItemSate.UNLOCKED, save: true);
			break;
		case 3:
			Singleton<GameSaveManager>.Instance.SetCustomState(((Object)(KartCustom)m_pIconSelected).name, UnlockableItemSate.UNLOCKED, save: true);
			break;
		case 4:
		case 5:
			return;
		}
		int iCurrentTab = m_iCurrentTab;
		m_iCurrentTab = -1;
		OnSelectTab(iCurrentTab);
	}

	private bool SpendCoins(int iPrice)
	{
		bool flag = false;
		flag = ((Singleton<GameSaveManager>.Instance.GetCoins() >= iPrice) ? true : false);
		if (flag)
		{
			Singleton<GameSaveManager>.Instance.SpendCoins(iPrice, save: true);
		}
		return flag;
	}

	private void PurchaseSucceed(string pProductId)
	{
		m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_BUY_OK", bSound: true);
		foreach (InAppCarac oCoinsCarac in m_oCoinsCaracList)
		{
			if (oCoinsCarac.ProdutId == pProductId)
			{
				Singleton<GameSaveManager>.Instance.EarnCoins(oCoinsCarac.CoinsEarn, collectCoins: false, save: true);
				break;
			}
		}
	}

	private void PurchaseFailed(string pError)
	{
		m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_BUY_FAILED", bSound: true);
	}

	private void PurchaseCancelled(string pError)
	{
		m_pMenuEntryPoint.ShowPopup(EPopUps.POPUP_DIALOG, "MENU_POPUP_BUY_CANCELLED", bSound: true);
	}
}
