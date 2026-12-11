using UnityEngine;

public class MenuBestOfGarfield : AbstractMenu
{
	public UISprite m_oSpriteBg;

	public GameObject[] m_oPuzzles = new GameObject[3];

	public UILocalize m_oTrackName;

	public string[] Atlases = new string[4];

	private int m_iCurrentPuzzle;

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnEnter()
	{
		base.OnEnter();
		UpdatePanel();
	}

	public void OnButtonLeft()
	{
		m_iCurrentPuzzle = (m_iCurrentPuzzle + 15) & 0xF;
		UpdatePanel();
	}

	public void OnButtonRight()
	{
		m_iCurrentPuzzle = (m_iCurrentPuzzle + 1) & 0xF;
		UpdatePanel();
	}

	private void UpdatePanel()
	{
		int num = m_iCurrentPuzzle >> 2;
		int num2 = m_iCurrentPuzzle & 3;
		GameSaveManager instance = Singleton<GameSaveManager>.Instance;
		for (int i = 0; i < 3; i++)
		{
			bool flag = instance.IsPuzzlePieceUnlocked($"E{num2 + 1}C{num + 1}_{i}");
			m_oPuzzles[i].SetActive(!flag);
		}
		if (Object.op_Implicit((Object)(object)m_oSpriteBg))
		{
			if ((Object)(object)m_oSpriteBg.atlas != (Object)null)
			{
				Resources.UnloadAsset((Object)(object)m_oSpriteBg.atlas.spriteMaterial.mainTexture);
			}
			m_oSpriteBg.spriteName = "Puzzle_" + ((m_iCurrentPuzzle + 1 < 10) ? "0" : "") + (m_iCurrentPuzzle + 1);
		}
		m_oTrackName.key = $"TRACK_NAME_E{num2 + 1}C{num + 1}";
		m_oTrackName.Localize();
	}

	public override void ActSwapMenu(EMenus NextMenu)
	{
		if (NextMenu == EMenus.MENU_WELCOME)
		{
			m_pMenuEntryPoint.SetState(EMenus.MENU_NONE);
			MenuManager.OrderPreviousMenu(PAGE.MAIN_MENU);
		}
		else
		{
			base.ActSwapMenu(NextMenu);
		}
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
