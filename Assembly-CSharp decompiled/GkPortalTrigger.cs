using Aube;
using UnityEngine;

public class GkPortalTrigger : RcPortalTrigger
{
	public override void OnTriggerExit(Collider other)
	{
		base.OnTriggerExit(other);
		if (!((Behaviour)this).enabled)
		{
			return;
		}
		if (m_eTriggerSide == PortalSide.None)
		{
			Log.Warning("portal not configured?", (Object)(object)this);
			return;
		}
		TimeTrialUFO componentInChildren = ((Component)other).gameObject.GetComponentInChildren<TimeTrialUFO>();
		if ((Object)(object)componentInChildren != (Object)null && m_eActionType == PortalAction.StartLine)
		{
			componentInChildren.CrossStartLine();
		}
	}
}
