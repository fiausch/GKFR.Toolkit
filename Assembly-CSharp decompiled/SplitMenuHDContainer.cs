using System.Collections.Generic;
using UnityEngine;

public abstract class SplitMenuHDContainer : MenuHDContainer
{
	[SerializeField]
	protected List<AbstractMenuHD> m_playersMenus = new List<AbstractMenuHD>();

	public int NbPlayers { get; set; }

	public override void Init()
	{
		base.Init();
		m_mainMenu.Init(0, MenuHDContainer.s_mainCamera);
		for (int i = 0; i < m_playersMenus.Count; i++)
		{
			m_playersMenus[i].Init(i, MenuHDContainer.s_cameras[i]);
		}
	}

	public override void Enter(bool previous = false)
	{
		if (NbPlayers == 4)
		{
			((Component)m_playersMenus[3]).gameObject.SetActive(true);
		}
		else if (NbPlayers == 3)
		{
			((Component)m_playersMenus[3]).gameObject.SetActive(false);
		}
		Show(value: true);
		m_mainMenu.Enter(previous && UseLastSelections);
		for (int i = 0; i < NbPlayers; i++)
		{
			m_playersMenus[i].Enter(previous && UseLastSelections);
		}
		UpdateCameras(m_playersMenus.Count, MenuHDContainer.s_cameras);
	}

	public override void Exit()
	{
		m_mainMenu.Exit();
		for (int i = 0; i < NbPlayers; i++)
		{
			m_playersMenus[i].Exit();
		}
		for (int j = 0; j < MenuHDContainer.s_cameras.Length; j++)
		{
			((Component)MenuHDContainer.s_cameras[j]).gameObject.SetActive(false);
		}
		Show(value: false);
	}

	protected void UpdateCameras(int nbSplits, Camera[] cameras)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (nbSplits == 1)
		{
			((Component)cameras[0]).gameObject.SetActive(true);
			cameras[0].rect = new Rect(0f, 0f, 1f, 1f);
		}
		else if (nbSplits == 2)
		{
			((Component)cameras[0]).gameObject.SetActive(true);
			((Component)cameras[1]).gameObject.SetActive(true);
			cameras[0].rect = new Rect(0f, 0f, 0.5f, 1f);
			cameras[1].rect = new Rect(0.5f, 0f, 0.5f, 1f);
		}
		else if (nbSplits >= 3)
		{
			for (int i = 0; i < 4; i++)
			{
				((Component)cameras[i]).gameObject.SetActive(true);
			}
			cameras[0].rect = new Rect(0f, 0.5f, 0.5f, 0.5f);
			cameras[1].rect = new Rect(0.5f, 0.5f, 0.5f, 0.5f);
			cameras[2].rect = new Rect(0f, 0f, 0.5f, 0.5f);
			cameras[3].rect = new Rect(0.5f, 0f, 0.5f, 0.5f);
		}
	}
}
