using UnityEngine;

public class EditorUnitAttribute : PropertyAttribute
{
	private string m_unit = "";

	public string Unit
	{
		get
		{
			return m_unit;
		}
		set
		{
			m_unit = value;
		}
	}

	public EditorUnitAttribute(string unit)
	{
		m_unit = unit;
	}
}
