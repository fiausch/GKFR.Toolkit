using System;
using UnityEngine;

[Serializable]
public class Achievement
{
	[SerializeField]
	private int m_id;

	[SerializeField]
	private int m_totalProgression = 1;

	public int Id => m_id;

	public int TotalProgression => m_totalProgression;
}
