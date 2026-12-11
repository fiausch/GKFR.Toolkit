using System;
using UnityEngine;

public class HUDTutorial : MonoBehaviour
{
	public Action<bool> Next;

	private bool m_bShowAgain;

	public void Awake()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)Application.platform != 11 && (int)Application.platform != 8)
		{
			OnNext();
		}
	}

	public void OnEnter()
	{
	}

	public void OnExit()
	{
	}

	public void OnNext()
	{
		if (Next != null)
		{
			Next(m_bShowAgain);
		}
	}

	public void OnActivate(bool Checked)
	{
		m_bShowAgain = !Checked;
	}
}
