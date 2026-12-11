using UnityEngine;

public abstract class RaceItem : MonoBehaviour
{
	public GameObject Effect;

	public LayerMask Layer;

	private GameObject _effect;

	public virtual void Awake()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_effect = Object.Instantiate<GameObject>(Effect);
		_effect.transform.parent = ((Component)this).transform;
		_effect.transform.localPosition = Vector3.zero;
	}

	public virtual void DoOnTriggerEnter(GameObject other, int otherlayer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((LayerMask.op_Implicit(Layer) & (1 << otherlayer)) != 0 && (Object)(object)other != (Object)null)
		{
			Kart componentInChildren = other.GetComponentInChildren<Kart>();
			if (componentInChildren.GetControlType() == RcVehicle.ControlType.Human)
			{
				DoTrigger(componentInChildren);
			}
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		DoOnTriggerEnter(((Component)other).gameObject, ((Component)other).gameObject.layer);
	}

	public void OnLayerTriggerEnter(int layer)
	{
		DoOnTriggerEnter(null, layer);
	}

	protected virtual void DoTrigger(RcVehicle pVehicle)
	{
		_effect.GetComponent<ParticleSystem>().Play();
		((Component)this).GetComponent<Collider>().enabled = false;
		((Component)this).GetComponent<Renderer>().enabled = false;
	}
}
