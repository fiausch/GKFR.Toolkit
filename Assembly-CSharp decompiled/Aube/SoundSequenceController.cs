using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Aube;

[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("Scripts/Sound/Sound Sequence Controller")]
public class SoundSequenceController : MonoBehaviour
{
	public enum LastSequencePolicy
	{
		None,
		Exclude,
		ExcludePermanent
	}

	public enum LoopPolicy
	{
		None,
		Repeat,
		RepeatSamePick
	}

	private AudioSource m_audioSource;

	private float m_audioSourcePitch;

	private float m_audioSourceVolume;

	private List<AudioClip> m_clipToUnload_onSequenceFinished;

	private AudioClip m_clipToUnload_onSoundFinished;

	private bool m_isPlaying;

	private int m_lastSequenceIndex;

	[SerializeField]
	private LastSequencePolicy m_lastSequencePolicy;

	[SerializeField]
	private LoopPolicy m_loopPolicy;

	[SerializeField]
	private UnityEvent[] m_onSequenceBeginEvents = new UnityEvent[0];

	[SerializeField]
	private UnityEvent[] m_onSequenceEndEvents = new UnityEvent[0];

	[SerializeField]
	private bool m_playOnStart;

	[SerializeField]
	private bool m_resumeOnEnable;

	[SerializeField]
	private SoundSequence[] m_sequences;

	private AudioSourceSpecifier m_specifier;

	[SerializeField]
	[Range(0f, 1f)]
	private float[] m_weigths;

	public bool isPlaying => m_isPlaying;

	public LastSequencePolicy lastSequencePolicy
	{
		get
		{
			return m_lastSequencePolicy;
		}
		set
		{
			m_lastSequencePolicy = value;
		}
	}

	public LoopPolicy loopPolicy
	{
		get
		{
			return m_loopPolicy;
		}
		set
		{
			m_loopPolicy = value;
		}
	}

	public bool playOnStart
	{
		get
		{
			return m_playOnStart;
		}
		set
		{
			m_playOnStart = value;
		}
	}

	public bool resumeOnEnable
	{
		get
		{
			return m_resumeOnEnable;
		}
		set
		{
			m_resumeOnEnable = value;
		}
	}

	public SoundSequence AddSequence(float a_weight)
	{
		if (m_sequences == null)
		{
			m_sequences = new SoundSequence[1];
			m_weigths = new float[1];
		}
		else
		{
			Array.Resize(ref m_sequences, m_sequences.Length + 1);
			Array.Resize(ref m_weigths, m_weigths.Length + 1);
		}
		m_weigths[m_weigths.Length - 1] = Mathf.Clamp(a_weight, 0f, 1f);
		m_sequences[m_sequences.Length - 1] = new SoundSequence();
		return m_sequences[m_sequences.Length - 1];
	}

	public float GetAudioTime()
	{
		return m_audioSource.time;
	}

	public void Play()
	{
		PlayRandomSequence();
	}

	public void Stop()
	{
		m_isPlaying = false;
		m_audioSource.Stop();
		((MonoBehaviour)this).StopAllCoroutines();
		m_audioSource.volume = m_audioSourceVolume;
		NotifyEvent(m_onSequenceEndEvents);
	}

	private void Awake()
	{
		m_audioSource = ((Component)this).GetComponent<AudioSource>();
		m_audioSourceVolume = m_audioSource.volume;
		m_audioSourcePitch = m_audioSource.pitch;
		m_isPlaying = false;
		m_lastSequenceIndex = -1;
		m_clipToUnload_onSoundFinished = null;
		m_clipToUnload_onSequenceFinished = new List<AudioClip>();
		m_specifier = ((Component)this).GetComponent<AudioSourceSpecifier>();
		if ((Object)(object)m_specifier != (Object)null)
		{
			m_specifier.RegisterCallback(OnVolumeChange);
		}
	}

	private IEnumerator FadeIn(float a_duration)
	{
		m_audioSource.volume = 0f;
		float timeElapsed = 0f;
		while (timeElapsed < a_duration)
		{
			yield return null;
			timeElapsed += Time.deltaTime;
			m_audioSource.volume = Mathf.Clamp(m_audioSourceVolume * timeElapsed / a_duration, 0f, 1f);
		}
		m_audioSource.volume = m_audioSourceVolume;
	}

	private IEnumerator FadeOut(float clipDuration, float a_duration)
	{
		m_audioSource.volume = m_audioSourceVolume;
		float timeElapsed = clipDuration;
		while (timeElapsed > 0f)
		{
			yield return null;
			timeElapsed -= Time.deltaTime;
			float num = timeElapsed - clipDuration + a_duration;
			m_audioSource.volume = Mathf.Clamp(m_audioSourceVolume * num / a_duration, 0f, 1f);
		}
		m_audioSource.volume = 0f;
	}

	private void NotifyEvent(UnityEvent[] a_notifiers)
	{
		for (int i = 0; i < a_notifiers.Length; i++)
		{
			a_notifiers[i].Invoke();
		}
	}

	private void OnDestroy()
	{
		if ((Object)(object)m_specifier != (Object)null)
		{
			m_specifier.UnregisterCallback(OnVolumeChange);
		}
	}

	private void OnEnable()
	{
		if (m_resumeOnEnable && m_isPlaying)
		{
			PlayRandomSequence();
		}
	}

	private void OnVolumeChange(float a_volume)
	{
		m_audioSourceVolume = a_volume;
	}

	private int PickRandomSequence()
	{
		float num = 0f;
		int num2 = 0;
		for (num2 = 0; num2 < m_weigths.Length; num2++)
		{
			if (num2 != m_lastSequenceIndex || m_lastSequencePolicy != LastSequencePolicy.Exclude)
			{
				num += m_weigths[num2];
			}
		}
		if (num <= 0f)
		{
			return -1;
		}
		float num3 = Random.Range(0f, num);
		num2 = 0;
		for (float num4 = 0f; num3 > num4 + m_weigths[num2] || (m_lastSequencePolicy == LastSequencePolicy.Exclude && num2 == m_lastSequenceIndex); num2++)
		{
			if (num2 != m_lastSequenceIndex || m_lastSequencePolicy != LastSequencePolicy.Exclude)
			{
				num4 += m_weigths[num2];
			}
		}
		return num2;
	}

	private void PlayRandomSequence()
	{
		int a_sequenceIndex = PickRandomSequence();
		((MonoBehaviour)this).StartCoroutine(PlaySequence(a_sequenceIndex));
	}

	private IEnumerator PlaySequence(int a_sequenceIndex)
	{
		m_isPlaying = true;
		NotifyEvent(m_onSequenceBeginEvents);
		if (a_sequenceIndex >= 0 && a_sequenceIndex < m_sequences.Length)
		{
			SoundSequence currentSequence = m_sequences[a_sequenceIndex];
			m_lastSequenceIndex = a_sequenceIndex;
			if (currentSequence.useRandomPitch)
			{
				m_audioSource.pitch = Random.Range(currentSequence.minRandomPitch, currentSequence.maxRandomPitch);
			}
			else
			{
				m_audioSource.pitch = m_audioSourcePitch;
			}
			if (currentSequence.delayBegin > 0f)
			{
				yield return (object)new WaitForSeconds(currentSequence.delayBegin);
			}
			if (currentSequence.fadeInDuration > 0f)
			{
				((MonoBehaviour)this).StartCoroutine(FadeIn(currentSequence.fadeInDuration));
			}
			else
			{
				m_audioSource.volume = m_audioSourceVolume;
			}
			int currentSoundIndex = -1;
			while (currentSoundIndex < currentSequence.length)
			{
				if (m_audioSource.isPlaying)
				{
					yield return (object)new WaitForFixedUpdate();
					continue;
				}
				if ((Object)(object)m_clipToUnload_onSoundFinished != (Object)null)
				{
					Resources.UnloadAsset((Object)(object)m_audioSource.clip);
					m_clipToUnload_onSoundFinished = null;
				}
				m_audioSource.clip = null;
				int num = currentSoundIndex + 1;
				currentSoundIndex = num;
				if (currentSoundIndex < currentSequence.length)
				{
					float transitionOffsetBefore = currentSequence.GetTransitionOffsetBefore(currentSoundIndex);
					if (transitionOffsetBefore > 0f)
					{
						yield return (object)new WaitForSeconds(transitionOffsetBefore);
					}
					SoundStart(currentSequence.GetElement(currentSoundIndex));
					if (currentSoundIndex == currentSequence.length - 1 && currentSequence.fadeOutDuration > 0f)
					{
						((MonoBehaviour)this).StartCoroutine(FadeOut(m_audioSource.clip.length, currentSequence.fadeOutDuration));
					}
				}
			}
			if (currentSequence.delayEnd > 0f)
			{
				yield return (object)new WaitForSeconds(currentSequence.delayEnd);
			}
			if (m_lastSequencePolicy == LastSequencePolicy.ExcludePermanent)
			{
				List<SoundSequence> list = new List<SoundSequence>(m_sequences);
				List<float> list2 = new List<float>(m_weigths);
				list.RemoveAt(m_lastSequenceIndex);
				list2.RemoveAt(m_lastSequenceIndex);
				m_sequences = list.ToArray();
				m_weigths = list2.ToArray();
				m_lastSequenceIndex = -1;
			}
		}
		else
		{
			m_lastSequenceIndex = -1;
		}
		while (m_clipToUnload_onSequenceFinished.Count > 0)
		{
			AudioClip val = m_clipToUnload_onSequenceFinished[m_clipToUnload_onSequenceFinished.Count - 1];
			m_clipToUnload_onSequenceFinished.RemoveAt(m_clipToUnload_onSequenceFinished.Count - 1);
			if ((Object)(object)val != (Object)null)
			{
				Resources.UnloadAsset((Object)(object)val);
			}
		}
		NotifyEvent(m_onSequenceEndEvents);
		switch (m_loopPolicy)
		{
		case LoopPolicy.RepeatSamePick:
			if (m_lastSequenceIndex == -1)
			{
				Log.Warning(((Object)this).name + " : the previous sequence does not exist.");
				m_isPlaying = false;
			}
			else
			{
				((MonoBehaviour)this).StartCoroutine(PlaySequence(m_lastSequenceIndex));
			}
			break;
		case LoopPolicy.Repeat:
			if (m_sequences.Length != 0)
			{
				PlayRandomSequence();
			}
			else
			{
				m_isPlaying = false;
			}
			break;
		default:
			m_isPlaying = false;
			break;
		}
	}

	private void SoundStart(SoundSequence.Sound a_sound)
	{
		AudioClip clip = a_sound.clip;
		if ((Object)(object)clip == (Object)null)
		{
			Log.Warning("No audio clip found.");
			return;
		}
		switch (a_sound.garbagePolicy)
		{
		case SoundSequence.Sound.GarbagePolicy.OnSequenceFinished:
			m_clipToUnload_onSequenceFinished.Add(clip);
			break;
		case SoundSequence.Sound.GarbagePolicy.OnSoundFinished:
			m_clipToUnload_onSoundFinished = clip;
			break;
		}
		m_audioSource.clip = clip;
		m_audioSource.Play();
	}

	private void Start()
	{
		if (m_playOnStart)
		{
			PlayRandomSequence();
		}
	}
}
