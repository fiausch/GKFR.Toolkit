using System;
using Aube;
using Photon.Pun;
using UnityEngine;

public class KartBonusMgr : MonoBehaviour, IGkNetRpc
{
	public const int NB_BONUS_SLOTS = 2;

	public Action<BonusCategory, bool> OnLaunchBonus;

	private KartBonus[] m_ItemTab = new KartBonus[2];

	private BonusEffectMgr m_bonusEffectMgr;

	private Kart m_kart;

	private PlayerCustom m_pCustomMgr;

	private HUDBonusHD m_pHudBonus;

	private bool m_disableBonusUse;

	public HUDBonusHD HUDBonus
	{
		get
		{
			return m_pHudBonus;
		}
		set
		{
			if ((Object)(object)m_pHudBonus != (Object)null)
			{
				HUDBonusHD pHudBonus = m_pHudBonus;
				pHudBonus.OnAnimationFinished = (Action<int>)Delegate.Remove(pHudBonus.OnAnimationFinished, new Action<int>(OnHudAnimationFinished));
			}
			m_pHudBonus = value;
			if ((Object)(object)m_pHudBonus != (Object)null)
			{
				HUDBonusHD pHudBonus2 = m_pHudBonus;
				pHudBonus2.OnAnimationFinished = (Action<int>)Delegate.Combine(pHudBonus2.OnAnimationFinished, new Action<int>(OnHudAnimationFinished));
			}
		}
	}

	public void Awake()
	{
		for (int i = 0; i < 2; i++)
		{
			m_ItemTab[i] = new KartBonus();
		}
		if ((Object)(object)m_pHudBonus != (Object)null)
		{
			m_pHudBonus.ResetSlots();
		}
	}

	public void OnDestroy()
	{
		if ((Object)(object)m_pHudBonus != (Object)null)
		{
			HUDBonusHD pHudBonus = m_pHudBonus;
			pHudBonus.OnAnimationFinished = (Action<int>)Delegate.Remove(pHudBonus.OnAnimationFinished, new Action<int>(OnHudAnimationFinished));
		}
		if (m_bonusEffectMgr != null)
		{
			m_bonusEffectMgr.Dispose();
			m_bonusEffectMgr = null;
		}
	}

	public void Init()
	{
		m_kart = ((Component)((Component)this).transform).GetComponentInChildren<Kart>();
		m_bonusEffectMgr = new BonusEffectMgr(m_kart);
		m_bonusEffectMgr.InstantiateBonusEffects();
		m_pCustomMgr = ((Component)((Component)this).transform).GetComponentInChildren<PlayerCustom>();
	}

	public void SetBonusUseActive(bool value)
	{
		m_disableBonusUse = !value;
	}

	public void AllocateBonusEffectsViewIds()
	{
		if (GkNetMgr.Instance.IsMasterClient)
		{
			m_bonusEffectMgr.AllocateViewIds();
		}
	}

	public void ResetItems()
	{
		if (GkNetMgr.Instance.IsDisconnected)
		{
			DoResetItems();
		}
		else if (GkNetMgr.Instance.IsGameObjectMine(((Component)this).gameObject))
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoResetItems", (RpcTarget)0);
		}
	}

	[PunRPC]
	public void DoResetItems()
	{
		for (int i = 0; i < 2; i++)
		{
			if (m_ItemTab[i] != null)
			{
				m_ItemTab[i].Reset();
			}
		}
		if ((Object)(object)m_pHudBonus != (Object)null)
		{
			m_pHudBonus.ResetSlots();
		}
	}

	public void Respawn()
	{
		ResetItems();
		if (m_bonusEffectMgr != null)
		{
			m_bonusEffectMgr.Reset();
		}
	}

	public BonusCategory GetItem(int _Index)
	{
		return m_ItemTab[_Index].m_eItem;
	}

	public int GetItemQuantity(int _Index)
	{
		if (_Index >= 0 && _Index < 2)
		{
			return m_ItemTab[_Index].m_iQuantity;
		}
		return 0;
	}

	public void SetItem(BonusCategory bonus, int iQuantity, int byPassSlot = -1, bool isFromCheat = false)
	{
		if (GkNetMgr.Instance.IsMasterClient || (isFromCheat && GkNetMgr.Instance.IsConnected))
		{
			bool flag = (Object)(object)m_pHudBonus != (Object)null || m_kart.GetControlType() == RcVehicle.ControlType.Net;
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoSetItem", (RpcTarget)0, m_kart.DriverId, (byte)bonus, flag, iQuantity, byPassSlot);
		}
		else if (GkNetMgr.Instance.IsDisconnected)
		{
			DoSetItem(m_kart.DriverId, (byte)bonus, (Object)(object)m_pHudBonus != (Object)null, iQuantity, byPassSlot);
		}
	}

	[PunRPC]
	public void DoSetItem(int driverId, byte byteItem, bool needToWaitAnim, int iQuantity, int byPassSlot)
	{
		m_kart.KartSound.PlaySound(10, sendToOtherClients: false);
		if (byteItem == 0)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			if (CanGetItem(i) || byPassSlot == i)
			{
				if (byteItem == 6)
				{
					Singleton<BonusMgr>.Instance.IsUfoInUse = true;
				}
				else if (m_ItemTab[i].m_eItem == BonusCategory.UFO)
				{
					Singleton<BonusMgr>.Instance.IsUfoInUse = false;
				}
				m_ItemTab[i].m_eItem = (BonusCategory)byteItem;
				BonusCategory item = (BonusCategory)byteItem;
				if (byteItem == 2)
				{
					item = BonusCategory.PIE;
				}
				m_ItemTab[i].m_iQuantity = System.Math.Max(iQuantity, (int)GetBonusValue(item, EBonusCustomEffect.QUANTITY));
				if ((Object)(object)m_pHudBonus != (Object)null)
				{
					m_pHudBonus.StartAnimation(i, (BonusCategory)byteItem);
				}
				break;
			}
		}
	}

	public void OnHudAnimationFinished(int slot)
	{
		if (HUDBonus.Slots[slot].State == BONUS_ANIM_STATE.STOPPED)
		{
			m_pHudBonus?.SetQuantity(GetItemQuantity(slot), slot);
		}
		m_kart.Driver.VibrationManager.Play(VibrationManager.Vibration.BOXPICKUP);
	}

	public BonusEffectMgr GetBonusEffectMgr()
	{
		return m_bonusEffectMgr;
	}

	public float GetBonusValue(BonusCategory _item, EBonusCustomEffect _effect)
	{
		if ((Object)(object)m_pCustomMgr == (Object)null)
		{
			return 0f;
		}
		return m_pCustomMgr.GetBonusValue(_item, _effect);
	}

	[PunRPC]
	public void AssignViewId(byte bonusEffect, int viewId, int ownerDriverId)
	{
		m_bonusEffectMgr.AssignViewId((EBonusEffect)bonusEffect, viewId, ownerDriverId);
	}

	public void ActivateBonus(bool behind)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (m_disableBonusUse || (!m_kart.IsOnGround() && !m_kart.GetState(RcVehicle.eVehicleState.S_IS_RUNNING)) || ((Object)(object)HUDBonus != (Object)null && HUDBonus.Slots[0].State != BONUS_ANIM_STATE.STOPPED))
		{
			return;
		}
		if (GkNetMgr.Instance.IsDisconnected)
		{
			DoActivateBonus(behind, 0, m_kart.LaunchHorizontalDirection, -1.0);
			return;
		}
		int num = 0;
		if (IsViewNeeded(behind))
		{
			num = Singleton<BonusMgr>.Instance.AcquireViewId();
		}
		GkNetMgr.Instance.Rpc((MonoBehaviour)(object)this, "DoActivateBonus", (RpcTarget)0, behind, num, m_kart.LaunchHorizontalDirection, GkNetMgr.Instance.GetNetworkTime());
	}

	[PunRPC]
	public void DoActivateBonus(bool behind, int viewId, Vector3 direction, double launchTime)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		BonusCategory eItem = m_ItemTab[0].m_eItem;
		if (m_ItemTab[0].m_iQuantity < 2)
		{
			bool flag = false;
			for (int i = 1; i < 2; i++)
			{
				BonusCategory eItem2 = m_ItemTab[i].m_eItem;
				if (m_ItemTab[i].m_eItem != BonusCategory.NONE)
				{
					m_ItemTab[i - 1].Affect(m_ItemTab[i]);
					if ((Object)(object)m_pHudBonus != (Object)null)
					{
						m_pHudBonus.AffectSlot(i - 1, i, behind);
					}
					m_ItemTab[i].Reset();
					if (eItem2 == BonusCategory.UFO)
					{
						Singleton<BonusMgr>.Instance.IsUfoInUse = true;
					}
					flag = true;
				}
			}
			if (!flag)
			{
				m_ItemTab[0].Reset();
				if (eItem == BonusCategory.UFO)
				{
					Singleton<BonusMgr>.Instance.IsUfoInUse = true;
				}
				if ((Object)(object)m_pHudBonus != (Object)null)
				{
					m_pHudBonus.Launch(0, behind);
				}
			}
		}
		else
		{
			m_ItemTab[0].m_iQuantity--;
		}
		Vector3 deltaPos = Vector3.zero;
		if (launchTime > 0.0 && !behind)
		{
			deltaPos = direction * (float)(GkNetMgr.Instance.GetNetworkTime() - launchTime + (double)GkNetMgr.Instance.BackInTimeDelay);
		}
		Singleton<BonusMgr>.Instance.LaunchBonus(eItem, m_kart, behind, viewId, direction, deltaPos);
		if (OnLaunchBonus != null)
		{
			OnLaunchBonus(eItem, behind);
		}
		if ((Object)(object)m_pHudBonus != (Object)null)
		{
			m_pHudBonus.SetQuantity(GetItemQuantity(0), 0);
		}
	}

	public bool CanGetItem()
	{
		for (int i = 0; i < 2; i++)
		{
			if (m_ItemTab[i].m_eItem == BonusCategory.NONE)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanGetItem(int slot)
	{
		if (m_ItemTab[slot].m_eItem == BonusCategory.NONE)
		{
			return true;
		}
		return false;
	}

	public void StartRace()
	{
		switch (m_kart.BoostStartType)
		{
		case Kart.BoostType.REGULAR:
			m_bonusEffectMgr?.ActivateBonusEffect(EBonusEffect.BONUSEFFECT_BOOST);
			break;
		case Kart.BoostType.SUPER:
			m_bonusEffectMgr?.ActivateBonusEffect(EBonusEffect.BONUSEFFECT_SUPERBOOST);
			if (Aube.Singleton<GkAchievementChecker>.Instance.CheckUnlock(AllAchievements.ACHIEVEMENT06))
			{
				Singleton<GameSaveManager>.Instance.Save();
			}
			break;
		}
	}

	public bool OnRpc(byte rpcId, object[] p)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (rpcId == GkNetRpc.GetRpcId("DoActivateBonus"))
		{
			DoActivateBonus((bool)p[0], (int)p[1], (Vector3)p[2], (double)p[3]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoSetItem"))
		{
			DoSetItem((int)p[0], (byte)p[1], (bool)p[2], (int)p[3], (int)p[4]);
		}
		else if (rpcId == GkNetRpc.GetRpcId("DoResetItems"))
		{
			DoResetItems();
		}
		else
		{
			if (rpcId != GkNetRpc.GetRpcId("AssignViewId"))
			{
				return false;
			}
			AssignViewId((byte)p[0], (int)p[1], (int)p[2]);
		}
		return true;
	}

	private bool IsViewNeeded(bool behind)
	{
		switch (m_ItemTab[0].m_eItem)
		{
		case BonusCategory.PIE:
		case BonusCategory.AUTOLOCK_PIE:
		case BonusCategory.DIAMOND:
		case BonusCategory.UFO:
		case BonusCategory.MAGIC:
			return true;
		case BonusCategory.SPRING:
			return behind;
		case BonusCategory.LASAGNA:
		case BonusCategory.NAP:
		case BonusCategory.PARFUME:
			return false;
		case BonusCategory.NONE:
			return false;
		default:
			Log.Error("Unknown Bonus!", LogTag.Net);
			return false;
		}
	}
}
