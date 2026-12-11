using UnityEngine;

public class LodRemote : MonoBehaviour
{
	public LODGroup[] m_pLodGroupReceiver = new LODGroup[3];

	public void SetCurrentLod(int iLodId)
	{
		LODGroup[] pLodGroupReceiver = m_pLodGroupReceiver;
		foreach (LODGroup val in pLodGroupReceiver)
		{
			if (Object.op_Implicit((Object)(object)val) && val.enabled)
			{
				val.ForceLOD(iLodId);
				Animator component = ((Component)val).GetComponent<Animator>();
				if (Object.op_Implicit((Object)(object)component))
				{
					((Behaviour)component).enabled = iLodId == 0;
				}
			}
		}
	}
}
