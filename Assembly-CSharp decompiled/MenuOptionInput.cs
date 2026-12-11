using UnityEngine;

public class MenuOptionInput : AbstractMenu
{
	public UICheckbox m_pBtnGyro;

	public UICheckbox m_pBtnTouched;

	public UISlider m_pGyroSlider;

	private float m_fGyroSensibility;

	public override void OnEnter()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		base.OnEnter();
		m_fGyroSensibility = Singleton<GameOptionManager>.Instance.GetGyroSensibility();
		E_InputType inputType = Singleton<GameOptionManager>.Instance.GetInputType();
		if ((int)Application.platform == 11 || (int)Application.platform == 8)
		{
			if (inputType == E_InputType.Gyroscopic)
			{
				m_pBtnGyro.isChecked = true;
				m_pBtnTouched.isChecked = false;
			}
			else
			{
				m_pBtnTouched.isChecked = true;
				m_pBtnGyro.isChecked = false;
			}
			if (Object.op_Implicit((Object)(object)m_pGyroSlider))
			{
				m_pGyroSlider.sliderValue = m_fGyroSensibility;
			}
		}
	}

	public void OnSelectInput(int iInput)
	{
		Singleton<GameOptionManager>.Instance.SetInputType((E_InputType)iInput, pSave: true);
	}

	public void OnChangeSensibility(float fValue)
	{
		m_fGyroSensibility = fValue;
		Singleton<GameOptionManager>.Instance.SetGyroSensibility(m_fGyroSensibility, pSave: false);
	}

	public override void OnExit()
	{
		Singleton<GameOptionManager>.Instance.SetGyroSensibility(m_fGyroSensibility, pSave: true);
		base.OnExit();
	}
}
