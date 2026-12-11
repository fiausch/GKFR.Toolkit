using UnityEngine;
using UnityEngine.Serialization;

public class BonusEffectEntity : BonusEntity
{
	[FormerlySerializedAs("layer")]
	public LayerMask m_layerMask;

	public EBonusEffect BonusEffect;

	protected override void Awake()
	{
		base.Awake();
		if ((Object)(object)((Component)this).GetComponent<Renderer>() != (Object)null)
		{
			((Component)this).GetComponent<Renderer>().enabled = true;
		}
		m_collider.enabled = true;
	}

	protected override void DoOnTriggerEnter(GameObject other, int otherlayer, Vector3 bonusPosition)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (((1 << otherlayer) & LayerMask.op_Implicit(m_layerMask)) != 0)
		{
			OnGoodLayerCollision(other);
		}
	}

	protected virtual void OnGoodLayerCollision(GameObject other)
	{
		Kart componentInChildren = other.GetComponentInChildren<Kart>();
		if (Object.op_Implicit((Object)(object)componentInChildren))
		{
			componentInChildren.GetBonusMgr().GetBonusEffectMgr().ActivateBonusEffect(BonusEffect);
		}
	}
}
