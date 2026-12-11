using UnityEngine;

public class PopupInput : AbstractPopup
{
	public int LengthLimit = 8;

	public int LengthMinimum = 1;

	public UIInput Input;

	public GameObject ButtonOn;

	public GameObject ButtonOff;

	public GameObject PlayerPseudo;

	public GameObject PlayerFilter;

	private bool m_bValid;

	private bool m_bPlayerPseudo;

	public override void Awake()
	{
		base.Awake();
		if ((Object)(object)Input != (Object)null)
		{
			Input.text = "";
			Input.defaultText = "";
			Input.maxChars = LengthLimit;
			Input.selected = false;
		}
		m_bValid = false;
		ButtonOff.SetActive(true);
		ButtonOn.SetActive(false);
	}

	public void Update()
	{
		if (m_bPlayerPseudo && (Object)(object)Input != (Object)null)
		{
			string text = NGUITools.StripSymbols(Input.text).Trim();
			if (string.IsNullOrEmpty(text) || text.Length < LengthMinimum)
			{
				ButtonOff.SetActive(true);
				ButtonOn.SetActive(false);
				m_bValid = false;
			}
			else
			{
				ButtonOff.SetActive(false);
				ButtonOn.SetActive(true);
				m_bValid = true;
			}
		}
	}

	public override void OnQuit()
	{
		if ((Object)(object)Input != (Object)null && m_bValid)
		{
			string text = NGUITools.StripSymbols(Input.text).Trim();
			if (!string.IsNullOrEmpty(text) && text != Localization.instance.Get("MENU_PLAYER"))
			{
				Singleton<GameSaveManager>.Instance.SetPseudo(text, save: true);
			}
			else if (Input.text.Equals(""))
			{
				Singleton<GameSaveManager>.Instance.SetPseudo("", save: true);
			}
			Input.selected = false;
			base.OnQuit();
		}
	}

	public void Show(string _TextId, bool _PlayerPseudo)
	{
		base.Show(_TextId);
		m_bPlayerPseudo = _PlayerPseudo;
		PlayerPseudo.SetActive(_PlayerPseudo);
		PlayerFilter.SetActive(!_PlayerPseudo);
	}

	public void OnOk()
	{
		if (!((Object)(object)Input != (Object)null))
		{
			return;
		}
		string text = NGUITools.StripSymbols(Input.text).Trim();
		if (!string.IsNullOrEmpty(text) && text != Localization.instance.Get("MENU_PLAYER"))
		{
			MenuMultiJoin menuMultiJoin = Object.FindObjectOfType(typeof(MenuMultiJoin)) as MenuMultiJoin;
			if (Object.op_Implicit((Object)(object)menuMultiJoin))
			{
				menuMultiJoin.NameFilter = text;
			}
		}
		Input.selected = false;
		base.OnQuit();
	}

	public void OnCancel()
	{
		Input.selected = false;
		base.OnQuit();
	}
}
