using System;
using System.Collections.Generic;
using Aube;
using Rewired;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
	private Dictionary<int, Dictionary<EAction, InputData>> m_Actions = new Dictionary<int, Dictionary<EAction, InputData>>();

	private bool[] m_playerInputsEnabled = new bool[4];

	private bool m_needToResetButtonDown;

	public InputManager()
	{
		for (int i = 0; i < 4; i++)
		{
			Dictionary<EAction, InputData> dictionary = new Dictionary<EAction, InputData>();
			for (int j = 0; j < Enum.GetValues(typeof(EAction)).Length; j++)
			{
				dictionary.Add((EAction)j, new InputData());
			}
			m_Actions.Add(i, dictionary);
		}
	}

	public void Init()
	{
		for (int i = 0; i < m_playerInputsEnabled.Length; i++)
		{
			m_playerInputsEnabled[i] = true;
		}
		if ((Object)(object)Aube.Singleton<ControllerManager>.Instance != (Object)null)
		{
			ReInput.ControllerDisconnectedEvent += Aube.Singleton<ControllerManager>.Instance.OnControllerDisconnected;
		}
	}

	public static void ResetPlayerInput()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		Controller val = null;
		foreach (Controller controller in ReInput.players.GetPlayer(0).controllers.Controllers)
		{
			if ((int)controller.type == 2)
			{
				val = controller;
			}
		}
		foreach (Player allPlayer in ReInput.players.AllPlayers)
		{
			allPlayer.controllers.hasKeyboard = false;
			allPlayer.controllers.ClearAllControllers();
		}
		ReInput.controllers.AutoAssignJoysticks();
		if (val != null)
		{
			ReInput.players.GetPlayer(0).controllers.AddController(val, true);
		}
		else
		{
			foreach (Controller controller2 in ReInput.controllers.Controllers)
			{
				if ((int)controller2.type == 2)
				{
					ReInput.players.GetPlayer(0).controllers.AddController(controller2, true);
					break;
				}
			}
		}
		ReInput.players.GetPlayer(0).controllers.hasKeyboard = true;
	}

	public void Term()
	{
	}

	public void Update()
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Player player = ReInput.players.GetPlayer(i);
			SetAction(i, EAction.Accelerate, player.GetAxis("Accelerate"));
			SetAction(i, EAction.Steer, player.GetAxis("Turn"));
			SetAction(i, EAction.Drift, Convert.ToSingle(player.GetButton("Jump")));
			SetAction(i, EAction.DriftJump, Convert.ToSingle(player.GetButtonDown("Jump")));
			SetAction(i, EAction.LaunchBonus, Convert.ToSingle(player.GetButtonDown("LaunchBonus")));
			SetAction(i, EAction.DropBonus, Convert.ToSingle(player.GetButtonDown("DropBonus")));
			SetAction(i, EAction.RearView, Convert.ToSingle(player.GetButton("RearView")));
			SetAction(i, EAction.Pause, Convert.ToSingle(player.GetButtonDown("Pause")));
			if (m_needToResetButtonDown)
			{
				ResetButtonDown(i);
			}
		}
		m_needToResetButtonDown = false;
	}

	public void SetAction(int localHumanPlayerId, EAction _Action, float _Value)
	{
		SetAction(localHumanPlayerId, _Action, _Value, 1);
	}

	public void SetAction(int localHumanPlayerId, EAction _Action, float _Value, int _LifeTime)
	{
		if (m_Actions[localHumanPlayerId].TryGetValue(_Action, out var value))
		{
			value.Value = _Value;
		}
	}

	public void SetVibration(int playerIndex, float motorLevel, float duration, bool stopOtherMotors = false)
	{
		Player player = ReInput.players.GetPlayer(playerIndex);
		for (int i = 0; i < GetMotorQuantity(playerIndex); i++)
		{
			Controller lastActiveController = player.controllers.GetLastActiveController();
			Controller obj = ((lastActiveController is Joystick) ? lastActiveController : null);
			if (obj != null)
			{
				((Joystick)obj).SetVibration(i, motorLevel, duration, stopOtherMotors);
			}
		}
	}

	public void SetPlayerInputsEnabled(int localHumanPlayerId, bool enabled)
	{
		m_playerInputsEnabled[localHumanPlayerId] = enabled;
		m_needToResetButtonDown = true;
	}

	public float GetAction(int localHumanPlayerId, EAction _Action)
	{
		if (m_Actions.ContainsKey(localHumanPlayerId) && m_playerInputsEnabled[localHumanPlayerId] && m_Actions[localHumanPlayerId].TryGetValue(_Action, out var value))
		{
			return value.Value;
		}
		return 0f;
	}

	public int GetMotorQuantity(int playerId)
	{
		int num = 0;
		if (ReInput.players.GetPlayer(playerId).controllers.joystickCount != 0)
		{
			for (int i = 0; i < ReInput.players.GetPlayer(playerId).controllers.joystickCount; i++)
			{
				num += ReInput.players.GetPlayer(playerId).controllers.Joysticks[i].vibrationMotorCount;
			}
		}
		return num;
	}

	public void SetPreviousState(int player)
	{
	}

	private void ResetButtonDown(int localHumanDriverId)
	{
		SetAction(localHumanDriverId, EAction.DriftJump, 0f);
		SetAction(localHumanDriverId, EAction.LaunchBonus, 0f);
		SetAction(localHumanDriverId, EAction.DropBonus, 0f);
	}

	private void CheckSwitchControllerDisconnection()
	{
	}

	private void ShowApplet(int id)
	{
	}
}
