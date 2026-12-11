using System.Collections.Generic;
using UnityEngine;

public class IGTutorialState : MonoBehaviour
{
	public ETutorialState ID;

	public ETutorialState ENextState;

	public List<GameObject> PCSpecificObjects;

	public List<GameObject> MobileSpecificObjects;

	public float AfterSuccessDelay = 5f;

	public float MaxStateTime = 30f;

	public bool DisablePanelOnTouch = true;

	public float DisablePanelOnTouchTimer = 2f;

	private float m_fDisablePanelOnTouchTimer;

	[HideInInspector]
	public TutorialGameMode GameMode;

	public virtual ETutorialState NextState => ENextState;

	public virtual bool CanBeDisabled()
	{
		if (Time.realtimeSinceStartup >= m_fDisablePanelOnTouchTimer + DisablePanelOnTouchTimer)
		{
			return DisablePanelOnTouch;
		}
		return false;
	}

	public virtual void OnEnable()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (!Object.op_Implicit((Object)(object)GameMode))
		{
			GameMode = (TutorialGameMode)(object)Object.FindObjectOfType(typeof(TutorialGameMode));
		}
		if ((int)Application.platform == 8 || (int)Application.platform == 11)
		{
			foreach (GameObject pCSpecificObject in PCSpecificObjects)
			{
				pCSpecificObject.SetActive(false);
			}
		}
		else
		{
			foreach (GameObject mobileSpecificObject in MobileSpecificObjects)
			{
				mobileSpecificObject.SetActive(false);
			}
		}
		m_fDisablePanelOnTouchTimer = Time.realtimeSinceStartup;
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnExit()
	{
	}

	public virtual void OnDisable()
	{
	}
}
