using UnityEngine;

namespace Aube;

[ExecuteInEditMode]
public class ConstantID : MonoBehaviour
{
	[HideInInspector]
	public int m_ID = -1;

	private void Start()
	{
		((Object)((Component)this).gameObject.GetComponent<ConstantID>()).hideFlags = (HideFlags)2;
	}
}
