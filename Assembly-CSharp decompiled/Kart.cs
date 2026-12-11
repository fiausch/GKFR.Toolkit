using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

public class Kart : RcVehicle
{
	public enum BoostType
	{
		NONE,
		REGULAR,
		SUPER
	}

	public enum JumpState
	{
		NONE,
		LANDING,
		ASCENDING,
		DESCENDING
	}

	public enum DRIFT_STATE
	{
		NONE,
		NO_BOOST,
		FIRST_THRESHOLD,
		SECOND_THRESHOLD
	}

	[Header("Kart attributes")]
	public float DriftRatio = 0.5f;

	public float m_DriftMaxFlyingTime = 0.5f;

	public float m_fJumpHeight = 0.5f;

	public int DriverId;

	public Driver Driver;

	public float FirstBoostThreshold = 1f;

	public float FirstBoostSpeed = 0.2f;

	public float FirstBoostDuration = 1f;

	public float FirstBoostAcceleration = 2f;

	public float SecondBoostThreshold = 3f;

	public float SecondBoostSpeed = 0.2f;

	public float SecondBoostDuration = 1f;

	public float SecondBoostAcceleration = 2f;

	public Action OnHit;

	public Action<Kart> OnUfoCatchMe;

	public float WrongWayTimer = 1.5f;

	public float DraftMinimalSpeed = 30f;

	public float DraftDistance = 5f;

	public float DraftCapsuleRadius = 1f;

	public float DraftTimer = 1.5f;

	private float m_FlyingTimer;

	[Header("Boost Start")]
	[Range(0f, 3f)]
	public float BoostStart_StartTime = 1.5f;

	[Range(0f, 3f)]
	public float BoostStart_MidTime = 0.8f;

	[Range(0f, 3f)]
	public float BoostStart_EndTime = 0.7f;

	public Action<Kart> OnMagicEffect;

	public Action OnBoost;

	public Action OnJump;

	public Action OnSpringJump;

	private const float BOOST_AMOUNT_REST_STATE = -0.1f;

	private float m_tmpJumpHeight;

	private float m_tmpJumpForward;

	private float m_napEffectTime;

	private float m_napEffectFactor;

	private float m_boostAmountCharged;

	private float m_fWrongWayTimer;

	private float m_fBoost;

	private float m_fBoostTime;

	private bool m_hasSpringActivated;

	private bool m_isSpringTrap;

	private KartAnim m_pKartAnim;

	private KartBonusMgr m_pKartBonusMgr;

	private KartFxMgr m_pKartFxMgr;

	private KartSound m_pKartSound;

	private HUDBonusHD m_pHudBonus;

	private JumpState m_JumpState;

	private bool m_DriftLeft;

	private bool m_DriftRight;

	private bool m_flyingDrift;

	private bool m_finishedAscending;

	public DRIFT_STATE m_driftState;

	public bool IsSpringTrap
	{
		get
		{
			return m_isSpringTrap;
		}
		set
		{
			m_isSpringTrap = value;
		}
	}

	public bool IsInShortCut { get; set; }

	public bool HasDiamondAttached { get; set; }

	public bool isDriftHold { get; set; }

	public BoostType BoostStartType { get; set; }

	public KartSound KartSound => m_pKartSound;

	public JumpState CurrentJumpState
	{
		get
		{
			return m_JumpState;
		}
		set
		{
			m_JumpState = value;
		}
	}

	public KartAnim Anim => m_pKartAnim;

	public KartBonusMgr BonusMgr => m_pKartBonusMgr;

	public MenuHDPlayerRaceHUD Hud => Driver?.Hud;

	public HUDBonusHD HUDBonus
	{
		get
		{
			return m_pHudBonus;
		}
		set
		{
			m_pHudBonus = value;
			if ((Object)(object)m_pKartBonusMgr != (Object)null)
			{
				m_pKartBonusMgr.HUDBonus = m_pHudBonus;
			}
		}
	}

	public KartFxMgr FxMgr => m_pKartFxMgr;

	public Vector3 LaunchHorizontalDirection
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Vector3 forward = ((Component)this).transform.forward;
			forward.y = 0f;
			return forward.normalized;
		}
	}

	public bool IsSleeping()
	{
		return m_napEffectTime > 0f;
	}

	public override void Awake()
	{
		base.Awake();
		m_pTransform = ((Component)this).gameObject.transform;
		m_pKartAnim = ((Component)m_pTransform.parent).GetComponentInChildren<KartAnim>();
		m_pKartBonusMgr = ((Component)m_pTransform.parent).GetComponent<KartBonusMgr>();
		m_pKartFxMgr = ((Component)m_pTransform.parent).GetComponentInChildren<KartFxMgr>();
		m_pKartSound = ((Component)m_pTransform.parent).GetComponentInChildren<KartSound>();
	}

	public override void Start()
	{
		base.Start();
		SetDefaultValues();
		m_boostAmountCharged = -0.1f;
		if (m_eControlType == ControlType.Human && (Object)(object)Hud != (Object)null)
		{
			Hud.Position.WrongWay = false;
		}
	}

	public void CancelDrift()
	{
		isDriftHold = false;
		SetDriftState(DRIFT_STATE.NONE);
		m_JumpState = JumpState.NONE;
		Anim.KartAnimator.Animator.SetBool("DriftRight", false);
		Anim.KartAnimator.Animator.SetBool("DriftLeft", false);
		m_DriftRight = (m_DriftLeft = false);
		m_finishedAscending = false;
		m_boostAmountCharged = -0.1f;
	}

	public bool HasAttackBoost()
	{
		BonusEffectMgr bonusEffectMgr = m_pKartBonusMgr.GetBonusEffectMgr();
		BoostBonusEffect boostBonusEffect = (BoostBonusEffect)bonusEffectMgr.GetBonusEffect(EBonusEffect.BONUSEFFECT_BOOST);
		BoostBonusEffect boostBonusEffect2 = (BoostBonusEffect)bonusEffectMgr.GetBonusEffect(EBonusEffect.BONUSEFFECT_SUPERBOOST);
		if (!((Object)(object)boostBonusEffect != (Object)null) || !boostBonusEffect.Activated)
		{
			if ((Object)(object)boostBonusEffect2 != (Object)null)
			{
				return boostBonusEffect2.Activated;
			}
			return false;
		}
		return true;
	}

	public bool HasPerfume()
	{
		ParfumeBonusEffect parfumeBonusEffect = (ParfumeBonusEffect)m_pKartBonusMgr.GetBonusEffectMgr().GetBonusEffect(EBonusEffect.BONUSEFFECT_ATTRACTED);
		if ((Object)(object)parfumeBonusEffect == (Object)null)
		{
			return false;
		}
		if (parfumeBonusEffect.Activated)
		{
			return true;
		}
		return false;
	}

	public void Update()
	{
		UpdateBoostAmountCharged();
	}

	public new virtual void FixedUpdate()
	{
		base.FixedUpdate();
		float fixedDeltaTime = Time.fixedDeltaTime;
		if (IsAllWheelsOnGround())
		{
			m_FlyingTimer = 0f;
		}
		else
		{
			m_FlyingTimer += Time.fixedDeltaTime;
		}
		m_pVehiclePhysic.EnableSpeedLimiter(!m_pVehiclePhysic.IsBoosting());
		if (m_napEffectTime > 0f)
		{
			m_napEffectTime -= fixedDeltaTime;
			if (m_napEffectTime <= 0f)
			{
				m_napEffectTime = 0f;
				GetCarac().m_fResetSteeringNoInput -= m_napEffectFactor;
				GetCarac().m_fDriftResetSteeringNoInput -= m_napEffectFactor;
				GetCarac().m_fTimeToMaxSteering -= m_napEffectFactor;
				GetCarac().m_fResetSteeringOppositeInput -= m_napEffectFactor / 2f;
				m_napEffectFactor = 0f;
			}
		}
		else
		{
			UpdateDriftState();
		}
		if (m_eControlType == ControlType.Human && Singleton<GameManager>.Instance.GameMode.GameState == E_GameState.Race)
		{
			if (m_pRaceStats.IsReverse())
			{
				m_fWrongWayTimer += Time.deltaTime;
				if (m_fWrongWayTimer > WrongWayTimer)
				{
					Hud.Position.WrongWay = true;
				}
			}
			else if (m_fWrongWayTimer > 0f)
			{
				Hud.Position.WrongWay = false;
				m_fWrongWayTimer = 0f;
			}
		}
		if (m_hasSpringActivated && IsOnGround())
		{
			Jump(m_tmpJumpHeight, m_tmpJumpForward);
			m_hasSpringActivated = false;
		}
		if (m_fBoostTime > 0f)
		{
			m_fBoostTime -= fixedDeltaTime;
		}
		else
		{
			m_fBoost = 1f;
		}
		m_pVehiclePhysic.SetPowerBoost(m_fBoost);
		KartArcadeGearBox kartArcadeGearBox = (KartArcadeGearBox)m_pGearBox;
		if (kartArcadeGearBox.m_SlowedDownTimer <= 0f)
		{
			m_pVehiclePhysic.SetSpeedLimiter(1000f);
			m_pVehiclePhysic.SetPowerLimiterFactor(0f);
		}
		else
		{
			m_pVehiclePhysic.SetSpeedLimiter(kartArcadeGearBox.m_SlowedDownMaxSpeed);
			m_pVehiclePhysic.SetPowerLimiterFactor(kartArcadeGearBox.m_SlowedDownAcceleration);
		}
		if (!IsBoosting())
		{
			Driver.VibrationManager.Stop(VibrationManager.Vibration.BOOST);
		}
	}

	public IEnumerator DoSpringJump()
	{
		yield return (object)new WaitForSeconds(0.05f);
		Jump(m_tmpJumpHeight, m_tmpJumpForward);
	}

	public void StartSleepMode(float pIntertiaFactor, float pDuration)
	{
		if (m_napEffectTime == 0f && m_napEffectFactor == 0f)
		{
			GetCarac().m_fResetSteeringNoInput += m_napEffectFactor;
			GetCarac().m_fDriftResetSteeringNoInput += m_napEffectFactor;
			GetCarac().m_fTimeToMaxSteering += m_napEffectFactor;
			GetCarac().m_fResetSteeringOppositeInput += m_napEffectFactor / 2f;
		}
		m_napEffectTime = pDuration;
	}

	public void SetDefaultValues()
	{
		((KartArcadeGearBox)m_pGearBox).SetDefaultValues();
		m_fBoost = 1f;
		m_fBoostTime = 0f;
	}

	public KartBonusMgr GetBonusMgr()
	{
		return m_pKartBonusMgr;
	}

	public override void Respawn()
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			DoRespawn();
		}
		else if (Driver.IsLocal)
		{
			GkNetMgr.Instance.RespawnKart(DriverId);
		}
	}

	public void DoRespawn()
	{
		((KartArcadeGearBox)m_pGearBox)?.SetDefaultValues();
		m_pKartBonusMgr?.Respawn();
		m_pKartAnim?.ForceStopBonusAnimAll();
		Driver?.VibrationManager?.StopAll();
		base.Respawn();
		Driver?.ActivateBlinkingInvulnerability();
		ColliderToIgnore = null;
	}

	public override bool IsBoosting()
	{
		return ((KartArcadeGearBox)m_pGearBox).IsBoosting();
	}

	public int GetBoostLevel()
	{
		return ((KartArcadeGearBox)m_pGearBox).GetBoostLevel();
	}

	public void Boost(float _speedUpMs, float _boostDelay, float _BoostAcceleration, int boostLevel, bool bWithEffect, bool sendToOtherClients)
	{
		if ((Object)(object)Driver != (Object)null && (Object)(object)Driver.VibrationManager != (Object)null)
		{
			Driver.VibrationManager.Play(VibrationManager.Vibration.BOOST);
		}
		((KartArcadeGearBox)m_pGearBox).Boost(_speedUpMs, _boostDelay, _BoostAcceleration, boostLevel, bWithEffect);
		m_fBoost = 1f + _BoostAcceleration * 0.1f;
		m_fBoostTime = Mathf.Max(m_fBoostTime, _boostDelay);
		if ((Object)(object)KartSound != (Object)null)
		{
			KartSound.PlaySound(6, sendToOtherClients);
		}
	}

	public void ParfumeBoost(float _speedUpMs, float _boostDelay)
	{
		((KartArcadeGearBox)m_pGearBox).ParfumeBoost(_speedUpMs, _boostDelay);
	}

	public void SlowDown(float _SlowedDownMaxSpeed, float _SlowedDownDelay, float _SlowedDownDownMs)
	{
		((KartArcadeGearBox)m_pGearBox).SlowDown(_SlowedDownMaxSpeed, _SlowedDownDelay, _SlowedDownDownMs);
	}

	public bool SpringJump(float _JumpHeight, float _JumpForward, bool _Backward, float _BonusCustomEffectPercent)
	{
		if (Jump(_JumpHeight, _Backward ? (0f - _JumpForward) : _JumpForward, _BonusCustomEffectPercent))
		{
			if (OnSpringJump != null)
			{
				OnSpringJump();
			}
			return true;
		}
		return false;
	}

	public void UpdateDriftJump(float steering, float driftJump, float drift, float driftTriggerThreshold = 0f)
	{
		Anim.KartAnimator.Animator.SetFloat("JoystickDirection", steering);
		if (driftJump == 1f && OnJump != null)
		{
			OnJump();
		}
		switch (m_JumpState)
		{
		case JumpState.NONE:
			if (IsOnGround() && driftJump == 1f && !IsSleeping())
			{
				if (GkNetMgr.Instance.IsConnected)
				{
					GkNetMgr.Instance.Rpc((MonoBehaviour)(object)Driver, "DoDriftJump", (RpcTarget)0);
				}
				else
				{
					DriftJump();
				}
			}
			else if (!IsOnGround() && drift == 1f && !IsSleeping() && !m_DriftRight && !m_DriftLeft)
			{
				if (GkNetMgr.Instance.IsConnected)
				{
					GkNetMgr.Instance.Rpc((MonoBehaviour)(object)Driver, "DoDriftInTheAir", (RpcTarget)0, steering, driftTriggerThreshold);
				}
				else
				{
					DriftInTheAir(steering, driftTriggerThreshold);
				}
			}
			break;
		case JumpState.ASCENDING:
			m_finishedAscending = false;
			break;
		case JumpState.DESCENDING:
			if (!m_finishedAscending)
			{
				m_finishedAscending = true;
				if (GkNetMgr.Instance.IsConnected)
				{
					GkNetMgr.Instance.Rpc((MonoBehaviour)(object)Driver, "DoDriftStartDescending", (RpcTarget)0, drift, steering, driftTriggerThreshold);
				}
				else
				{
					DriftStartDescending(drift, steering, driftTriggerThreshold);
				}
			}
			break;
		case JumpState.LANDING:
			if (GkNetMgr.Instance.IsConnected)
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)Driver, "DoDriftLanding", (RpcTarget)0, steering, driftTriggerThreshold);
			}
			else
			{
				DriftLanding(steering, driftTriggerThreshold);
			}
			break;
		}
		if (drift == 0f)
		{
			StopDriftAndBoost();
		}
	}

	public bool Jump(float _JumpHeight, float _JumpForward, float _BonusCustomEffectPercent = 0f)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		RcKinematicPhysic rcKinematicPhysic = (RcKinematicPhysic)m_pVehiclePhysic;
		if (!(_JumpForward >= 0f) || IsOnGround())
		{
			float num = ((_JumpHeight == 0f) ? m_fJumpHeight : _JumpHeight);
			float num2 = 11f + Vector3.Dot(Physics.gravity, Vector3.down);
			float num3 = Mathf.Sqrt(2f * num * num2);
			float num4 = 2f * num3 / num2;
			if (m_isSpringTrap)
			{
				Vector3 impulse = new Vector3(rcKinematicPhysic.SpringTrapImpulseVec.x, rcKinematicPhysic.SpringTrapImpulseVec.y, (0f - rcKinematicPhysic.GetLocalVelocity().z) * rcKinematicPhysic.SpringTrapImpulseVec.z);
				rcKinematicPhysic.SwitchToInertiaMode(num4 * 0.5f, impulse, rcKinematicPhysic.SpringTrapImpulse, allowAirControl: false, cumulative: true);
				CameraShaker?.Shake(CameraShaker.SHAKE_TYPE.BONUS);
			}
			else
			{
				float jumpImpulse = rcKinematicPhysic.SpringImpulse * Mathf.Sqrt(1f + _BonusCustomEffectPercent);
				rcKinematicPhysic.SwitchToInertiaMode(num4 * 0.5f, Vector3.up, jumpImpulse, allowAirControl: true, cumulative: true);
			}
			m_isSpringTrap = false;
			return true;
		}
		m_hasSpringActivated = true;
		m_tmpJumpHeight = _JumpHeight;
		m_tmpJumpForward = _JumpForward;
		return false;
	}

	public void UpdateDriftState()
	{
		UpdateFlyingDrift();
		if (GetArcadeDriftFactor() != 0f)
		{
			if (m_boostAmountCharged < FirstBoostThreshold)
			{
				SetDriftState(DRIFT_STATE.NO_BOOST);
			}
			else if (m_boostAmountCharged < SecondBoostThreshold)
			{
				SetDriftState(DRIFT_STATE.FIRST_THRESHOLD);
			}
			else
			{
				SetDriftState(DRIFT_STATE.SECOND_THRESHOLD);
			}
		}
	}

	public void LaunchMiniBoost(bool sendToOtherClients)
	{
		float speedUpMs = 0f;
		float boostDelay = 0f;
		float boostAcceleration = 0f;
		int boostLevel = -1;
		RcVehiclePhysic vehiclePhysic = GetVehiclePhysic();
		if (m_driftState == DRIFT_STATE.SECOND_THRESHOLD)
		{
			speedUpMs = vehiclePhysic.ModifiedSpeed * (1f + SecondBoostSpeed);
			boostDelay = SecondBoostDuration;
			boostAcceleration = SecondBoostAcceleration;
			boostLevel = 1;
		}
		else if (m_driftState == DRIFT_STATE.FIRST_THRESHOLD)
		{
			speedUpMs = vehiclePhysic.ModifiedSpeed * (1f + FirstBoostSpeed);
			boostDelay = FirstBoostDuration;
			boostAcceleration = FirstBoostAcceleration;
			boostLevel = 0;
		}
		if (Singleton<RandomManager>.Instance.Next(0, 4) < 3)
		{
			KartSound.PlayVoice(KartSound.EVoices.Good);
		}
		Boost(speedUpMs, boostDelay, boostAcceleration, boostLevel, bWithEffect: true, sendToOtherClients);
	}

	public void StartRace()
	{
		if ((Object)(object)m_pKartBonusMgr != (Object)null)
		{
			m_pKartBonusMgr.StartRace();
		}
	}

	public void TakePuzzlePiece(int iIndex)
	{
		Hud?.Position?.TakePuzzlePiece(iIndex);
	}

	public bool HasNapEffect()
	{
		if (m_napEffectTime > 0f)
		{
			return true;
		}
		return false;
	}

	public void StartBonusEffectCountdown(float duration)
	{
		((MonoBehaviour)this).StartCoroutine(BonusEffectCountdown(duration));
	}

	public void DriftJump()
	{
		Anim.LaunchJumpAnim(pLaunch: true);
		m_JumpState = JumpState.ASCENDING;
	}

	public void DriftInTheAir(float steering, float driftTriggerThreshold)
	{
		m_DriftRight = steering > driftTriggerThreshold;
		m_DriftLeft = steering < 0f - driftTriggerThreshold;
		if (m_DriftRight || m_DriftLeft)
		{
			m_finishedAscending = true;
			m_JumpState = JumpState.DESCENDING;
			Anim.KartAnimator.Animator.SetBool("DriftRight", m_DriftRight);
			Anim.KartAnimator.Animator.SetBool("DriftLeft", m_DriftLeft);
		}
	}

	public void DriftStartDescending(float driftInputHeld, float steering, float driftTriggerThreshold)
	{
		if (driftInputHeld == 1f)
		{
			m_DriftRight = steering > driftTriggerThreshold;
			m_DriftLeft = steering < 0f - driftTriggerThreshold;
			if (m_DriftRight)
			{
				Anim.KartAnimator.Animator.SetBool("DriftRight", true);
			}
			else if (m_DriftLeft)
			{
				Anim.KartAnimator.Animator.SetBool("DriftLeft", true);
			}
		}
		else
		{
			m_DriftRight = false;
			m_DriftLeft = false;
		}
	}

	public void DriftLanding(float steering, float driftTriggerThreshold)
	{
		Driver.VibrationManager.Play(VibrationManager.Vibration.LANDING);
		if (GetSpeedKPH() > m_fDriftMinSpeedKph)
		{
			if (!m_DriftLeft && !m_DriftRight)
			{
				m_DriftRight = steering > driftTriggerThreshold;
				m_DriftLeft = steering < 0f - driftTriggerThreshold;
				Anim.KartAnimator.Animator.SetBool("DriftRight", m_DriftRight);
				Anim.KartAnimator.Animator.SetBool("DriftLeft", m_DriftLeft);
			}
			if (m_DriftRight)
			{
				SetArcadeDriftFactor(1f);
			}
			else if (m_DriftLeft)
			{
				SetArcadeDriftFactor(-1f);
			}
			else
			{
				CancelDrift();
			}
		}
		else
		{
			CancelDrift();
		}
		m_JumpState = JumpState.NONE;
	}

	private void UpdateBoostAmountCharged()
	{
		if (m_driftState == DRIFT_STATE.NONE)
		{
			return;
		}
		if (isDriftHold && GetSpeedKPH() > m_fDriftMinSpeedKph)
		{
			if (IsOnGround())
			{
				m_boostAmountCharged += Time.deltaTime;
			}
		}
		else
		{
			CancelDrift();
		}
	}

	private void UpdateFlyingDrift()
	{
		if (!IsOnGround() && m_driftState > DRIFT_STATE.NONE && !m_flyingDrift)
		{
			m_flyingDrift = true;
			FxMgr.StopDriftFx(sendToOtherClients: true);
		}
		else if (m_flyingDrift && IsOnGround())
		{
			m_flyingDrift = false;
			SetActiveDriftFx(m_driftState);
		}
	}

	private void SetDriftState(DRIFT_STATE state)
	{
		if (m_driftState != state)
		{
			if (state == DRIFT_STATE.NONE)
			{
				SetArcadeDriftFactor(0f);
			}
			SetActiveDriftFx(state);
			SetDriftVibration(state);
			PlayDriftThresholdSound(state);
			m_driftState = state;
		}
	}

	private void SetActiveDriftFx(DRIFT_STATE state)
	{
		if (!IsOnGround())
		{
			FxMgr.StopDriftFx(sendToOtherClients: true);
			return;
		}
		switch (state)
		{
		case DRIFT_STATE.NONE:
			FxMgr.StopDriftFx(sendToOtherClients: true);
			break;
		case DRIFT_STATE.NO_BOOST:
			FxMgr.StopKartFx(eKartFx.FirstThreshold, sendToOtherClients: true);
			FxMgr.StopKartFx(eKartFx.SecondThreshold, sendToOtherClients: true);
			FxMgr.PlayKartFx(eKartFx.NoBoost, sendToOtherClients: true);
			break;
		case DRIFT_STATE.FIRST_THRESHOLD:
			FxMgr.PlayKartFx(eKartFx.FirstThreshold, sendToOtherClients: true);
			FxMgr.StopKartFx(eKartFx.SecondThreshold, sendToOtherClients: true);
			FxMgr.StopKartFx(eKartFx.NoBoost, sendToOtherClients: true);
			break;
		case DRIFT_STATE.SECOND_THRESHOLD:
			FxMgr.PlayKartFx(eKartFx.SecondThreshold, sendToOtherClients: true);
			FxMgr.StopKartFx(eKartFx.FirstThreshold, sendToOtherClients: true);
			FxMgr.StopKartFx(eKartFx.NoBoost, sendToOtherClients: true);
			break;
		}
	}

	private void PlayDriftThresholdSound(DRIFT_STATE state)
	{
		switch (state)
		{
		case DRIFT_STATE.FIRST_THRESHOLD:
			m_pKartSound.PlaySound(7, sendToOtherClients: true);
			break;
		case DRIFT_STATE.SECOND_THRESHOLD:
			m_pKartSound.PlaySound(7, sendToOtherClients: true);
			break;
		}
	}

	private void SetDriftVibration(DRIFT_STATE state)
	{
		switch (state)
		{
		case DRIFT_STATE.NONE:
			Driver.VibrationManager.Stop(VibrationManager.Vibration.DRIFT);
			break;
		case DRIFT_STATE.NO_BOOST:
		case DRIFT_STATE.FIRST_THRESHOLD:
		case DRIFT_STATE.SECOND_THRESHOLD:
			Driver.VibrationManager.Play(VibrationManager.Vibration.DRIFT);
			break;
		}
	}

	private void StopDriftAndBoost()
	{
		if (m_driftState > DRIFT_STATE.NO_BOOST)
		{
			LaunchMiniBoost(sendToOtherClients: true);
		}
		CancelDrift();
	}

	private IEnumerator BonusEffectCountdown(float duration)
	{
		while (duration > 0f)
		{
			duration -= Time.deltaTime;
			yield return null;
		}
		SetState(eVehicleState.S_IS_RUNNING, _Active: true);
	}
}
