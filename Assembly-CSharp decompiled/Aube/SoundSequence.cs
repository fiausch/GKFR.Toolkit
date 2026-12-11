using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class SoundSequence
{
	[Serializable]
	public class Sound : ISerializationCallbackReceiver
	{
		public enum GarbagePolicy
		{
			Default,
			OnSequenceFinished,
			OnSoundFinished
		}

		[SerializeField]
		private SoundResource m_audioClipResource = new SoundResource();

		[SerializeField]
		private GarbagePolicy m_garbagePolicy;

		[SerializeField]
		[Obsolete("Version")]
		private string m_key;

		public AudioClip clip => m_audioClipResource.Resource;

		public GarbagePolicy garbagePolicy
		{
			get
			{
				return m_garbagePolicy;
			}
			set
			{
				m_garbagePolicy = value;
			}
		}

		[Obsolete("Version")]
		public void OnAfterDeserialize()
		{
			if (!string.IsNullOrEmpty(m_key))
			{
				SetClip(m_key);
				m_key = "";
			}
		}

		[Obsolete("Version")]
		public void OnBeforeSerialize()
		{
		}

		public void SetClip(string a_clipPath)
		{
		}
	}

	[Serializable]
	public class SoundResource : ResourcePointerGeneric<AudioClip>
	{
		public SoundResource()
			: base((string)null, (string)null)
		{
		}
	}

	[SerializeField]
	private Sound m_defaultElement = new Sound();

	[SerializeField]
	private float m_delayBegin;

	[SerializeField]
	private float m_delayEnd;

	[SerializeField]
	private float m_fadeInDuration;

	[SerializeField]
	private float m_fadeOutDuration;

	[SerializeField]
	private Sound[] m_nextElements = new Sound[0];

	[SerializeField]
	private float[] m_offsets = new float[0];

	[SerializeField]
	private Vector2 m_randomPitchBoundaries = Vector2.one;

	[SerializeField]
	private bool m_useRandomPitch;

	public float delayBegin
	{
		get
		{
			return m_delayBegin;
		}
		set
		{
			m_delayBegin = value;
		}
	}

	public float delayEnd
	{
		get
		{
			return m_delayEnd;
		}
		set
		{
			m_delayEnd = value;
		}
	}

	public float fadeInDuration
	{
		get
		{
			return m_fadeInDuration;
		}
		set
		{
			m_fadeInDuration = value;
		}
	}

	public float fadeOutDuration
	{
		get
		{
			return m_fadeOutDuration;
		}
		set
		{
			m_fadeOutDuration = value;
		}
	}

	public int length => m_nextElements.Length + 1;

	public float maxRandomPitch => m_randomPitchBoundaries.y;

	public float minRandomPitch => m_randomPitchBoundaries.x;

	public bool useRandomPitch => m_useRandomPitch;

	public Sound AddElement()
	{
		Array.Resize(ref m_nextElements, m_nextElements.Length + 1);
		Array.Resize(ref m_offsets, m_offsets.Length + 1);
		m_nextElements[m_nextElements.Length - 1] = new Sound();
		return m_nextElements[m_nextElements.Length - 1];
	}

	public Sound GetElement(int a_index)
	{
		if (a_index == 0)
		{
			return m_defaultElement;
		}
		return m_nextElements[a_index - 1];
	}

	public float GetTransitionOffsetBefore(int a_index)
	{
		if (a_index != 0)
		{
			return m_offsets[a_index - 1];
		}
		return 0f;
	}

	public void UseRandomPitch(float a_minPitch, float a_maxPitch)
	{
		m_useRandomPitch = true;
		m_randomPitchBoundaries.y = Mathf.Clamp(a_maxPitch, 1E-06f, 3f);
		m_randomPitchBoundaries.x = Mathf.Clamp(a_minPitch, 1E-06f, m_randomPitchBoundaries.y);
	}

	public SoundSequence()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
	}
}
