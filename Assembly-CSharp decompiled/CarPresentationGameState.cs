using System;
using Photon.Pun;
using UnityEngine;
using UnityEngine.EventSystems;

public class CarPresentationGameState : GameState, IGkNetRpc
{
	private float m_presentationTimer = 3f;

	private bool m_endingPresentation;

	public override void Enter()
	{
		MenuManager.OrderNextMenu(PAGE.NONE);
		GkInputModule instance = GkInputModule.Instance;
		instance.SubmitAction = (GkInputModule.ActionEvent)Delegate.Combine(instance.SubmitAction, new GkInputModule.ActionEvent(OnSubmitAction));
		m_endingPresentation = false;
		((InGameGameMode)Singleton<GameManager>.Instance.GameMode).SetupDriversAndPortalsForRaceStart();
		Singleton<GameManager>.Instance.SoundManager.StopMusic();
		foreach (Driver value in m_pGameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			kart.KartSound.StartMotorSound();
			if (kart.GetControlType() == RcVehicle.ControlType.Human)
			{
				((Component)kart.AttachedCamera).GetComponent<CameraBase>().SwitchCamera(ECamState.CarPres, ECamState.TransCut);
			}
		}
		Singleton<GameManager>.Instance.SoundManager.PlaySound(ERaceSounds.JingleCountdown);
		if (Singleton<GameConfigurator>.Instance.GameModeType == E_GameModeType.TIME_TRIAL)
		{
			m_presentationTimer = 0f;
		}
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
	}

	public override void Exit()
	{
		GkInputModule instance = GkInputModule.Instance;
		instance.SubmitAction = (GkInputModule.ActionEvent)Delegate.Remove(instance.SubmitAction, new GkInputModule.ActionEvent(OnSubmitAction));
		GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: false);
	}

	public override void Update()
	{
		m_presentationTimer -= Time.deltaTime;
		if (m_presentationTimer < 0f)
		{
			EndPresentation();
		}
	}

	[PunRPC]
	public void CountDown(double timeToStartCountdown)
	{
		((Component)GameMode).gameObject.GetComponent<StartGameState>().TimeToStartCountdown = timeToStartCountdown;
		GameMode.SetGameState(E_GameState.Start);
	}

	public bool OnRpc(byte rpcId, object[] p)
	{
		if (rpcId == GkNetRpc.GetRpcId("CountDown"))
		{
			CountDown((double)p[0]);
			return true;
		}
		return false;
	}

	private void OnSubmitAction(int playerId, BaseEventData eventData)
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			EndPresentation();
		}
	}

	private void EndPresentation()
	{
		if (!m_endingPresentation)
		{
			m_endingPresentation = true;
			double num = GkNetMgr.Instance.GetNetworkTime() + 1.0;
			if (GkNetMgr.Instance.IsMasterClient)
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "CountDown", (RpcTarget)0, num);
			}
			else if (GkNetMgr.Instance.IsDisconnected)
			{
				CountDown(num);
			}
		}
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		if (evt == GkNetMgr.Event.MASTER_CLIENT_SWITCHED && GkNetMgr.Instance.IsMasterClient && m_endingPresentation)
		{
			m_endingPresentation = false;
			EndPresentation();
		}
	}
}
