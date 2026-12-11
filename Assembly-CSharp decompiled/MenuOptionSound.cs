using UnityEngine;

public class MenuOptionSound : AbstractMenu
{
	private float m_fVolumeSfx;

	private bool m_bIsMute;

	public UISlider m_pSfxSlider;

	public UISprite m_pMuteIcon;

	public override void OnEnter()
	{
		base.OnEnter();
		m_fVolumeSfx = Singleton<GameOptionManager>.Instance.GetSfxVolume();
		if (Object.op_Implicit((Object)(object)m_pSfxSlider))
		{
			m_pSfxSlider.sliderValue = m_fVolumeSfx;
		}
		m_bIsMute = m_fVolumeSfx == 0f;
		((Behaviour)m_pMuteIcon).enabled = m_bIsMute;
	}

	public override void OnExit()
	{
		base.OnExit();
		Singleton<GameOptionManager>.Instance.SetSfxVolume(m_bIsMute ? 0f : m_fVolumeSfx, pSave: true);
		Singleton<GameOptionManager>.Instance.SetMusicVolume(m_bIsMute ? 0f : m_fVolumeSfx, pSave: true);
	}

	public void OnMute()
	{
		m_bIsMute = !m_bIsMute;
		Singleton<GameOptionManager>.Instance.SetSfxVolume(m_bIsMute ? 0f : m_fVolumeSfx, pSave: false);
		Singleton<GameOptionManager>.Instance.SetMusicVolume(m_bIsMute ? 0f : m_fVolumeSfx, pSave: false);
		m_pSfxSlider.sliderValue = (m_bIsMute ? 0f : m_fVolumeSfx);
		((Behaviour)m_pMuteIcon).enabled = m_bIsMute;
	}

	public void OnChangeVolumeSfx(float fValue)
	{
		if (fValue > 0f)
		{
			m_fVolumeSfx = fValue;
		}
		Singleton<GameOptionManager>.Instance.SetSfxVolume(fValue, pSave: false);
		Singleton<GameOptionManager>.Instance.SetMusicVolume(fValue, pSave: false);
		m_bIsMute = fValue == 0f;
		((Behaviour)m_pMuteIcon).enabled = m_bIsMute;
	}

	public void OnPressSfx(bool isPressed)
	{
	}

	public override void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)Application.platform == 11 && Input.GetKeyDown((KeyCode)27))
		{
			ActSwapMenu(EMenus.MENU_OPTIONS);
		}
	}
}
