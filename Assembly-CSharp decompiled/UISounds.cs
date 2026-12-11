using System;
using Aube;
using UnityEngine;

public class UISounds : Aube.Singleton<UISounds>
{
	public enum SOUND
	{
		SELECT,
		VALID,
		GO,
		BACK,
		SWITCH_PAGE,
		POPUP
	}

	[Serializable]
	protected class SoundSourceArray : EnumArray<SOUND, AudioClip>
	{
	}

	[Header("Sources")]
	[SerializeField]
	protected AudioSource m_musicSource;

	[SerializeField]
	protected AudioSource m_soundSource;

	[Header("Music")]
	[SerializeField]
	protected AudioClip m_introMusic;

	[SerializeField]
	protected AudioClip m_menuMusic;

	[Header("Sounds")]
	[SerializeField]
	protected SoundSourceArray m_soundClips;

	public static void PlayIntroMusic()
	{
		Aube.Singleton<UISounds>.Instance.m_musicSource.clip = Aube.Singleton<UISounds>.Instance.m_introMusic;
		Aube.Singleton<UISounds>.Instance.m_musicSource.Play();
	}

	public static void PlayMenuMusic(bool active)
	{
		Aube.Singleton<UISounds>.Instance.m_musicSource.outputAudioMixerGroup = Singleton<GameManager>.Instance.SoundManager.AudioMixer.FindMatchingGroups("Master/Music")[0];
		Aube.Singleton<UISounds>.Instance.m_soundSource.outputAudioMixerGroup = Singleton<GameManager>.Instance.SoundManager.AudioMixer.FindMatchingGroups("Master/Other")[0];
		if (!active)
		{
			Aube.Singleton<UISounds>.Instance.m_musicSource.Stop();
		}
		else if (!Aube.Singleton<UISounds>.Instance.m_musicSource.isPlaying || !((Object)(object)Aube.Singleton<UISounds>.Instance.m_musicSource.clip == (Object)(object)Aube.Singleton<UISounds>.Instance.m_menuMusic))
		{
			Singleton<GameManager>.Instance.SoundManager.StopMusic();
			Aube.Singleton<UISounds>.Instance.m_musicSource.clip = Aube.Singleton<UISounds>.Instance.m_menuMusic;
			Aube.Singleton<UISounds>.Instance.m_musicSource.Play();
		}
	}

	public static void PlaySound(SOUND sound)
	{
		Aube.Singleton<UISounds>.Instance.m_soundSource.PlayOneShot(Aube.Singleton<UISounds>.Instance.m_soundClips[(int)sound]);
	}

	protected void Start()
	{
		MenuManager.RegisterOnNextMenu(OnNextMenu, value: true);
		MenuManager.RegisterOnPreviousMenu(OnPreviousMenu, value: true);
		GkEventSystem.RegisterOnChangeSelection(OnChangeSelection, value: true);
	}

	protected void OnNextMenu(PAGE newPage)
	{
		PlaySound(SOUND.SWITCH_PAGE);
		PlayMenuMusic(!(Singleton<GameManager>.Instance.GameMode is InGameGameMode));
	}

	protected void OnPreviousMenu(PAGE newPage)
	{
		PlaySound(SOUND.BACK);
		PlayMenuMusic(!(Singleton<GameManager>.Instance.GameMode is InGameGameMode));
	}

	protected void OnChangeSelection()
	{
		PlaySound(SOUND.SELECT);
	}
}
