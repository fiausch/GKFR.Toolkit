using UnityEngine;

public class GkPathControlPoint : MonoBehaviour
{
	[Range(10f, 100f)]
	public int m_MaxSpeedFactor = 100;

	[Range(0f, 100f)]
	public float m_LeftWidth = 100f;

	[Range(0f, 100f)]
	public float m_RightWidth = 100f;

	public bool LeftSideIsWall { get; set; }

	public bool RightSideIsWall { get; set; }

	public void OnValidate()
	{
		RcFastPathComp component = ((Component)((Component)this).transform.parent).GetComponent<RcFastPathComp>();
		if (component.Path != null)
		{
			int siblingIndex = ((Component)this).transform.GetSiblingIndex();
			component.Path.SetMaxSpeedFactor(siblingIndex, m_MaxSpeedFactor);
			component.Path.SetLeftWidth(siblingIndex, m_LeftWidth);
			component.Path.SetRightWidth(siblingIndex, m_RightWidth);
		}
	}
}
