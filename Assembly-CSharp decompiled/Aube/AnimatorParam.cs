using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class AnimatorParam
{
	[SerializeField]
	private string m_name = "";

	[NonSerialized]
	private int m_hash;

	public string Name => m_name;

	public int Hash
	{
		get
		{
			if (m_hash == 0 && !string.IsNullOrEmpty(m_name))
			{
				m_hash = Animator.StringToHash(m_name);
			}
			return m_hash;
		}
	}

	public AnimatorParam(string name = null)
	{
		m_name = name;
	}
}
