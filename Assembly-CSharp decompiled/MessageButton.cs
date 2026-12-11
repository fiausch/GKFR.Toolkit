using UnityEngine;

public class MessageButton : UIButtonMessage
{
	public enum EnumParamType
	{
		TypeInt,
		TypeFloat,
		TypeVector2,
		TypeVector3,
		TypeString,
		TypeGameObject,
		TypeEMenus
	}

	public int m_iParamInt;

	public float m_fParamFloat;

	public Vector2 m_oParamVector2;

	public Vector3 m_oParamVector3;

	public string m_sParamString;

	public GameObject m_oParamGameObject;

	private MenuEntryPoint m_oMenuEntryPoint;

	public int m_iParamType;

	public override void Start()
	{
		base.Start();
		GameObject val = GameObject.Find("MenuEntryPoint");
		if (Object.op_Implicit((Object)(object)val))
		{
			m_oMenuEntryPoint = val.GetComponent<MenuEntryPoint>();
		}
	}

	public override void Send()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(functionName))
		{
			return;
		}
		if ((Object)(object)target == (Object)null)
		{
			target = ((Component)this).gameObject;
		}
		object obj = m_iParamType switch
		{
			1 => (object)m_fParamFloat, 
			2 => m_oParamVector2, 
			3 => m_oParamVector3, 
			4 => m_sParamString, 
			5 => m_oParamGameObject, 
			6 => m_iParamInt, 
			_ => m_iParamInt, 
		};
		if (includeChildren)
		{
			Transform[] componentsInChildren = target.GetComponentsInChildren<Transform>();
			int i = 0;
			for (int num = componentsInChildren.Length; i < num; i++)
			{
				((Component)componentsInChildren[i]).gameObject.SendMessage(functionName, obj, (SendMessageOptions)1);
			}
		}
		else
		{
			target.SendMessage(functionName, obj, (SendMessageOptions)1);
		}
	}

	public override void OnHover(bool isOver)
	{
		base.OnHover(isOver);
		if ((((Behaviour)this).enabled & isOver) && Object.op_Implicit((Object)(object)m_oMenuEntryPoint))
		{
			m_oMenuEntryPoint.PlayHoverSound();
		}
	}

	public override void OnClick()
	{
		base.OnClick();
		if (((Behaviour)this).enabled && Object.op_Implicit((Object)(object)m_oMenuEntryPoint))
		{
			if (((Object)((Component)this).gameObject).name == "ButtonPrev")
			{
				m_oMenuEntryPoint.PlayBackSound();
			}
			else if (((Object)((Component)this).gameObject).name == "ButtonGo")
			{
				m_oMenuEntryPoint.PlayGoSound();
			}
			else if (((Object)((Component)this).gameObject).name.Contains("ButtonArrow"))
			{
				m_oMenuEntryPoint.PlaySwitchPageSound();
			}
			else
			{
				m_oMenuEntryPoint.PlayValidSound();
			}
		}
	}
}
