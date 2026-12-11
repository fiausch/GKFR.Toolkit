using System;
using UnityEngine;

[Serializable]
public class RacingAIManager
{
	public const int MAX_NB_AI = 8;

	private AIForecaster _forecaster;

	protected AIPathHandler _pathModule;

	public RacingAI[] AIs = new RacingAI[8];

	private int _nbAI;

	private bool _forceMode;

	private int _forcedMode;

	private float m_fMinRatioIdealFromMaxSpeed => Singleton<GameConfigurator>.Instance.AISettings.BehaviourSettings.m_fMinRatioIdealFromMaxSpeed;

	public AIPathHandler PathHandler => _pathModule;

	public int GetNbAI()
	{
		return _nbAI;
	}

	public virtual void Init(AIPathHandler pPathModule)
	{
		_pathModule = pPathModule;
		for (int i = 0; i < 8; i++)
		{
			AIs[i] = null;
		}
	}

	public void Reset()
	{
		if (Object.op_Implicit((Object)(object)_forecaster))
		{
			_forecaster.Reset();
		}
		for (int i = 0; i < _nbAI; i++)
		{
			AIs[i].Reset();
		}
	}

	public virtual RacingAI CreateAI()
	{
		return new RacingAI();
	}

	public void RegisterVirtualController(RcVirtualController pVirtualController, E_AILevel pLevel)
	{
		AIs[_nbAI] = CreateAI();
		AIs[_nbAI].Level = pLevel;
		AIs[_nbAI].VirtualController = pVirtualController;
		AIs[_nbAI].VirtualController.AIIndex = _nbAI;
		AIs[_nbAI].Init();
		if ((Object)(object)_forecaster != (Object)null)
		{
			_forecaster.RegisterClient(pVirtualController.GetVehicle(), _pathModule.GetLeftBorder(_nbAI), _pathModule.GetRightBorder(_nbAI));
			_forecaster.UnableObserver(pVirtualController.GetVehicle().GetVehicleId(), pEnable: true);
		}
		_pathModule.InitIdealPaths(AIs[_nbAI], _nbAI);
		_nbAI++;
	}

	public void RegisterHumanControllerForForecasterTests(RcController pController)
	{
		if ((Object)(object)_forecaster != (Object)null)
		{
			_forecaster.RegisterClient(pController.GetVehicle(), _pathModule.GetLeftBorder(0), _pathModule.GetRightBorder(0));
			_forecaster.UnableObserver(pController.GetVehicle().GetVehicleId(), pEnable: true);
		}
	}

	public void UnregisterVirtualController(RcVirtualController pVirtualController)
	{
		for (int i = 0; i < _nbAI; i++)
		{
			if ((Object)(object)AIs[i].VirtualController == (Object)(object)pVirtualController)
			{
				AIs[i].Term();
				AIs[i] = AIs[_nbAI - 1];
				AIs[_nbAI - 1] = null;
				_nbAI--;
				break;
			}
		}
		if (Object.op_Implicit((Object)(object)_forecaster))
		{
			_forecaster.UnRegisterClient(pVirtualController.GetVehicle());
		}
	}

	public RacingAI GetControllerAI(RcVirtualController pVirtualController)
	{
		for (int i = 0; i < _nbAI; i++)
		{
			if ((Object)(object)AIs[i].VirtualController == (Object)(object)pVirtualController)
			{
				return AIs[i];
			}
		}
		return null;
	}

	public void Update()
	{
		DispatchModes();
		if (Object.op_Implicit((Object)(object)_forecaster) && (!_forceMode || _forcedMode != 0))
		{
			_forecaster.Update();
		}
		for (int i = 0; i < _nbAI; i++)
		{
			UpdateAI(AIs[i]);
		}
	}

	private void UpdateAI(RacingAI pAi)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		_pathModule.UpdatePositionOnPath(pAi);
		pAi.UpdatePositionInfo();
		if (!pAi.VirtualController.IsDrivingEnabled())
		{
			return;
		}
		float rpWantedSteer = pAi.Steer;
		float rpSpeedBehaviour = pAi.SpeedBehaviour;
		int vehicleId = pAi.Vehicle.GetVehicleId();
		switch (pAi.Mode)
		{
		case E_AIMode.IDLE_MODE:
			rpWantedSteer = 0f;
			rpSpeedBehaviour = ((!(pAi.Vehicle.GetSpeedKPH() > 0f)) ? 0f : (-1f));
			break;
		case E_AIMode.START_MODE:
		case E_AIMode.DRIVEN_MODE:
			if (Object.op_Implicit((Object)(object)_forecaster) && pAi.PreviousMode != E_AIMode.DRIVEN_MODE && pAi.PreviousMode != E_AIMode.START_MODE)
			{
				_forecaster.UnableForecast(vehicleId, pEnable: true);
				_forecaster.UnableObserver(vehicleId, pEnable: true);
			}
			ComputeDriveParameters(pAi, ref rpWantedSteer, ref rpSpeedBehaviour);
			pAi.UpdateTargetInfo();
			pAi.UpdateAvoidance(AIs, _nbAI, _pathModule.m_AiSettings);
			pAi.ComputeControls(_pathModule.m_AiSettings, ref rpWantedSteer, ref rpSpeedBehaviour);
			break;
		case E_AIMode.GO_BACK_MODE:
		case E_AIMode.HALF_TURN_MODE:
			rpSpeedBehaviour = -1f;
			rpWantedSteer = 0f;
			if (pAi.Vehicle.GetSpeedKPH() <= 10f)
			{
				_pathModule.UpdatePositionOnPath(pAi);
				RcFastPath currentPath = pAi.CurrentPath;
				int currentPathIndex = pAi.CurrentPathIndex;
				if (currentPathIndex != -1)
				{
					rpWantedSteer = ((!(Vector3.Dot(Vector3.Cross(pAi.Vehicle.GetCameraUp(), currentPath.GetSegment(currentPathIndex)), pAi.Vehicle.GetCameraAt()) < 0f)) ? (-1f) : 1f);
				}
			}
			break;
		default:
			rpWantedSteer = 0f;
			rpSpeedBehaviour = 0f;
			break;
		}
		pAi.SetDriveParameters(rpWantedSteer, rpSpeedBehaviour);
		pAi.Update();
	}

	private void DispatchModes()
	{
		for (int i = 0; i < _nbAI; i++)
		{
			RacingAI racingAI = AIs[i];
			RcVehicle vehicle = racingAI.Vehicle;
			if (_forceMode)
			{
				racingAI.Mode = (E_AIMode)_forcedMode;
			}
			else if (vehicle.IsLocked())
			{
				racingAI.Mode = E_AIMode.IDLE_MODE;
			}
			else if (racingAI.Mode == E_AIMode.IDLE_MODE)
			{
				racingAI.Mode = E_AIMode.START_MODE;
				racingAI.StartStartMode();
			}
			else if (racingAI.Mode == E_AIMode.START_MODE && racingAI.StartModeTime > 0f)
			{
				racingAI.Mode = E_AIMode.START_MODE;
			}
			else if (racingAI.AntiReverseRemainingTime > 0f)
			{
				racingAI.Mode = E_AIMode.HALF_TURN_MODE;
			}
			else if (racingAI.AntiJamRemainingTime > 0f)
			{
				racingAI.Mode = E_AIMode.GO_BACK_MODE;
			}
			else
			{
				racingAI.Mode = E_AIMode.DRIVEN_MODE;
			}
		}
	}

	private bool IsOnRight(Vector3 pSegBegin, Vector3 pSegEnd, Vector3 pPt, Vector3 pUp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = pSegEnd - pSegBegin;
		Vector3 val2 = pPt - pSegBegin;
		return Vector3.Dot(Vector3.Cross(val, val2), pUp) <= 0f;
	}

	protected virtual void CheckPositionOnPath(RacingAI pAi)
	{
	}

	public void ComputeDriveParameters(RacingAI pAi, ref float rpWantedSteer, ref float rpSpeedBehaviour)
	{
		float drift = ((pAi.Vehicle.GetArcadeDriftFactor() != 0f) ? 1f : 0f);
		(pAi.Vehicle as Kart).UpdateDriftJump(pAi.Vehicle.GetArcadeDriftFactor(), 0f, drift);
		if (pAi.CurrentPathIndex == -1)
		{
			rpSpeedBehaviour = 0f;
			rpWantedSteer = 0f;
		}
	}

	public void RegisterVehicle(RcVehicle pVehicle)
	{
		RegisterEntity((MonoBehaviour)(object)pVehicle, 4);
	}

	public void RegisterEntity(MonoBehaviour pEntity, int pType)
	{
		_forecaster.RegisterEntity(pEntity, pType);
	}

	public void UnregisterVehicle(RcVehicle pVehicle)
	{
		_forecaster.UnRegisterEntity((MonoBehaviour)(object)pVehicle);
	}

	public float ComputeMaxSpeed(RcVehicle pVehicle, float pRadius)
	{
		float num = 0f;
		if (pRadius == 0f)
		{
			return pVehicle.GetMaxSpeed();
		}
		return Mathf.Max(pVehicle.GetMaxSpeed() * m_fMinRatioIdealFromMaxSpeed, pVehicle.GetCarac().ComputeMaxSpeedForRadius(Mathf.Abs(pRadius)));
	}

	public float ComputeIdealRadius(RcVehicle pVehicle, ref Vector3 targetPoint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = targetPoint - pVehicle.GetPosition();
		Vector3 cameraUp = pVehicle.GetCameraUp();
		Vector3 cameraAt = pVehicle.GetCameraAt();
		Vector3 val2 = -1f * Vector3.Cross(cameraUp, cameraAt);
		float num = Vector3.Dot(val, val2);
		if (Mathf.Abs(num) == 0f)
		{
			return 0f;
		}
		float num2 = Vector3.Dot(val, pVehicle.GetCameraAt());
		return (num2 * num2 + num * num) / (2f * num);
	}
}
