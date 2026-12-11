using System;
using System.Xml.Serialization;

namespace Aube;

[Serializable]
[XmlRoot("LightMapsParameters")]
public class LightMapsParameters
{
	public int m_hdBakeResolution;

	public float m_hdResolution;

	public int m_sdBakeResolution;

	public float m_sdResolution;

	public LightMapsParameters()
	{
		m_hdResolution = 0f;
		m_sdResolution = 0f;
		m_hdBakeResolution = 0;
		m_sdBakeResolution = 0;
	}

	public LightMapsParameters(float a, int b, float c, int d)
	{
		m_hdResolution = a;
		m_hdBakeResolution = b;
		m_sdResolution = c;
		m_sdBakeResolution = d;
	}
}
