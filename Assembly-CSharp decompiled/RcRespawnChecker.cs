using UnityEngine;

public class RcRespawnChecker : MonoBehaviour
{
	private const float COS_85 = 0.0871f;

	private const float MIN_MOVE_FACTOR = 0.2f;

	private const float MAX_SPEED_MAGNITUDE = 0.1f;

	private const float MAX_STUCK_DURATION = 1.6f;

	private bool m_bKillingCollOn = true;

	private bool m_bUnderwaterKillOn = true;

	private bool m_bUpsideDownKillOn = true;

	private bool m_bHyperspaceKillOn = true;

	private float m_fHyperspaceHeight = 1000f;

	private float m_fSeaLevel = -100f;

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)Singleton<GameManager>.Instance.GameMode))
		{
			return;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			if (value.IsLocal)
			{
				Kart kart = value.Kart;
				if (kart.GetState(RcVehicle.eVehicleState.S_IS_RUNNING) && !kart.GetState(RcVehicle.eVehicleState.S_IS_TELEPORTING) && !kart.IsLocked() && CheckRespawn(kart, out var respawnDelay))
				{
					kart.Kill(respawnDelay);
				}
			}
		}
	}

	private bool CheckRespawn(RcVehicle pVehicle, out float respawnDelay)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		respawnDelay = 0.75f;
		if (m_bKillingCollOn && pVehicle.GetVehiclePhysic().BTouchedDeath)
		{
			pVehicle.GetVehiclePhysic().ResetTouchedDeath();
			respawnDelay = pVehicle.GetVehiclePhysic().FDeathDelay;
			if (pVehicle.GetControlType() == RcVehicle.ControlType.Human)
			{
				((Component)pVehicle.AttachedCamera).GetComponent<CameraBase>().SwitchCamera(ECamState.Kill, ECamState.TransCut);
			}
			return true;
		}
		if (pVehicle.GetVehiclePhysic().GetVehicleBody().isKinematic)
		{
			return false;
		}
		if (m_bUpsideDownKillOn && ((Component)pVehicle.GetVehiclePhysic()).transform.up.y < 0.0871f && !pVehicle.IsOnGround())
		{
			return true;
		}
		if (m_bUnderwaterKillOn && Vector3.Dot(pVehicle.GetPosition(), Vector3.up) < m_fSeaLevel)
		{
			return true;
		}
		if (m_bHyperspaceKillOn && Vector3.Dot(pVehicle.GetPosition(), Vector3.up) > m_fHyperspaceHeight)
		{
			return true;
		}
		if (IsStuck(pVehicle))
		{
			return true;
		}
		return false;
	}

	private bool IsStuck(RcVehicle vehicle)
	{
		float num = Mathf.Abs(vehicle.GetMoveFactor());
		float num2 = Mathf.Abs(vehicle.GetLocalSpeed());
		bool isControlActive = ((Kart)vehicle).Driver.IsControlActive;
		if (((num > 0.2f || !vehicle.IsOnGround()) && num2 < 0.1f) & isControlActive)
		{
			vehicle.StuckDuration += Time.deltaTime;
			if (vehicle.StuckDuration > 1.6f)
			{
				vehicle.StuckDuration = 0f;
				return true;
			}
			return false;
		}
		vehicle.StuckDuration = 0f;
		return false;
	}
}
