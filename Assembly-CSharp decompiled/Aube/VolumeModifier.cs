using System;
using System.Reflection;
using UnityEngine;

namespace Aube;

public class VolumeModifier : MonoBehaviour
{
	[Serializable]
	private class InitRequest
	{
		[SerializeField]
		public string propertyName;

		[SerializeField]
		public Object target;
	}

	public static BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy;

	[SerializeField]
	private AudioSourceCategory m_category;

	[SerializeField]
	private InitRequest[] m_initRequests;

	public void OnVolumeChange(float a_volume)
	{
		AudioSourceManager.SetVolume(m_category, a_volume);
	}

	private void Start()
	{
		if (m_initRequests == null)
		{
			return;
		}
		InitRequest[] initRequests = m_initRequests;
		foreach (InitRequest initRequest in initRequests)
		{
			if (initRequest.target != (Object)null)
			{
				PropertyInfo property = ((object)initRequest.target).GetType().GetProperty(initRequest.propertyName, bindingFlags, null, typeof(float), new Type[0], null);
				if (property != null)
				{
					property.SetValue(initRequest.target, AudioSourceManager.GetVolume(m_category), new object[0]);
				}
			}
		}
	}
}
