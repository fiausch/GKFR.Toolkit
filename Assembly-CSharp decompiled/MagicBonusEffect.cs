using UnityEngine;

public class MagicBonusEffect : BonusEffect
{
	[SerializeField]
	private LayerMask m_layerMask = LayerMask.op_Implicit(0);

	private Kart firstKart;

	private Kart secondKart;

	public Kart FirstKart
	{
		get
		{
			return firstKart;
		}
		set
		{
			firstKart = value;
		}
	}

	public Kart SecondKart
	{
		get
		{
			return secondKart;
		}
		set
		{
			secondKart = value;
		}
	}

	public override void Start()
	{
		m_bStoppedByAnim = false;
		base.Start();
	}

	public override bool CanActivate()
	{
		if (firstKart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_LEVITATE)
			.Activated || secondKart.GetBonusMgr().GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_LEVITATE)
			.Activated)
		{
			return false;
		}
		return true;
	}

	public override void DoActivate()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		base.DoActivate();
		Transform transform = ((Component)firstKart).transform;
		Transform transform2 = ((Component)secondKart).transform;
		Vector3 position = transform.position;
		Vector3 position2 = transform2.position;
		Vector3 val = position2 - position;
		RaycastHit[] hits = Physics.RaycastAll(position, val, val.magnitude, LayerMask.op_Implicit(m_layerMask));
		TriggerExitOrEnterPortal(transform, transform2, hits, isExit: false);
		Quaternion rotation = transform.rotation;
		Quaternion rotation2 = transform2.rotation;
		firstKart.KartSound.PlaySound(14, sendToOtherClients: false);
		firstKart.Driver.VibrationManager.Play(VibrationManager.Vibration.COLLISION);
		secondKart.KartSound.PlaySound(14, sendToOtherClients: false);
		secondKart.Driver.VibrationManager.Play(VibrationManager.Vibration.COLLISION);
		firstKart.Teleport(position2, rotation2, secondKart.GetVehiclePhysic().GetLinearVelocity());
		secondKart.Teleport(position, rotation, firstKart.GetVehiclePhysic().GetLinearVelocity());
		GkNetMgr.Instance.ForceTeleport(((Component)firstKart).gameObject);
		GkNetMgr.Instance.ForceTeleport(((Component)secondKart).gameObject);
		TriggerExitOrEnterPortal(transform, transform2, hits, isExit: true);
		firstKart.KartSound.PlayVoice(KartSound.EVoices.Good);
		secondKart.KartSound.PlayVoice(KartSound.EVoices.Bad);
		if (firstKart.OnMagicEffect != null)
		{
			firstKart.OnMagicEffect(secondKart);
		}
		if (secondKart.OnMagicEffect != null)
		{
			secondKart.OnMagicEffect(firstKart);
		}
		firstKart.RaceStats.ForceRefreshRespawn();
		secondKart.RaceStats.ForceRefreshRespawn();
		Deactivate();
	}

	private void TriggerExitOrEnterPortal(Transform firstTransform, Transform secondTransform, RaycastHit[] hits, bool isExit)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (!GkNetMgr.Instance.IsDisconnectedOrMasterClient)
		{
			return;
		}
		for (int i = 0; i < hits.Length; i++)
		{
			RaycastHit val = hits[i];
			RcPortalTrigger component = ((Component)val.collider).GetComponent<RcPortalTrigger>();
			if (!((Object)(object)component != (Object)null))
			{
				continue;
			}
			Collider component2 = ((Component)firstTransform.parent).GetComponent<Collider>();
			Collider component3 = ((Component)secondTransform.parent).GetComponent<Collider>();
			bool flag = CollisionUtils.CheckCollision(component2, val.collider);
			bool flag2 = CollisionUtils.CheckCollision(component3, val.collider);
			if (!isExit)
			{
				if (flag)
				{
					component.OverrideTriggerEnterCoordinates(((Component)secondTransform).GetComponent<Kart>().DriverId, secondTransform.position);
				}
				if (flag2)
				{
					component.OverrideTriggerEnterCoordinates(((Component)firstTransform).GetComponent<Kart>().DriverId, firstTransform.position);
				}
			}
			if (!flag && !flag2)
			{
				if (isExit)
				{
					component.OnTriggerExit(component2);
					component.OnTriggerExit(component3);
				}
				else
				{
					component.OnTriggerEnter(component2);
					component.OnTriggerEnter(component3);
				}
			}
		}
	}

	private void ResetCameraMovementRecorder(Kart kart)
	{
		Camera attachedCamera = kart.AttachedCamera;
		if ((Object)(object)attachedCamera != (Object)null)
		{
			((Component)attachedCamera).GetComponent<CamStateFollow>().ResetMovementRecord();
		}
	}

	public MagicBonusEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
	}
}
