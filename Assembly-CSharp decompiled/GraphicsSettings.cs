using System;
using System.Collections.Generic;
using UnityEngine;

public class GraphicsSettings : MonoBehaviour
{
	[Serializable]
	private class ShaderPair
	{
		public Shader defaultShader;

		public Shader splitShader;
	}

	[SerializeField]
	private List<ShaderPair> m_shaderPairs;

	public Dictionary<Shader, Shader> SplitShader { get; private set; }

	public void Init()
	{
		SplitShader = new Dictionary<Shader, Shader>();
		for (int i = 0; i < m_shaderPairs.Count; i++)
		{
			SplitShader.Add(m_shaderPairs[i].defaultShader, m_shaderPairs[i].splitShader);
		}
	}
}
