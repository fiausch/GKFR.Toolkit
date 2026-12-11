using System;
using Aube;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
	[Serializable]
	public class MusicList : EnumArray<ERaceMusicLoops, AudioClip>
	{
	}

	[Serializable]
	public class SoundList : EnumArray<ERaceSounds, AudioSource>
	{
	}

	public AudioSource Music;

	[SerializeField]
	private AudioMixer m_audioMixer;

	[SerializeField]
	private SoundList m_soundList = new SoundList();

	[SerializeField]
	private MusicList m_musicList = new MusicList();

	public SoundList SoundsList => m_soundList;

	public AudioMixer AudioMixer => m_audioMixer;

	public MusicList MusicsList => m_musicList;

	public void Awake()
	{
		Music.ignoreListenerPause = true;
	}

	public void SetMusic(ERaceMusicLoops _Music)
	{
		Music.clip = MusicsList[(int)_Music];
	}

	public void PlayMusic()
	{
		if ((Object)(object)Music.clip != (Object)null && !Music.isPlaying)
		{
			Music.Play();
		}
	}

	public void PlayMusic(ERaceMusicLoops _Music)
	{
		if (Music.isPlaying && (Object)(object)MusicsList[(int)_Music] != (Object)(object)Music.clip)
		{
			StopMusic();
		}
		SetMusic(_Music);
		PlayMusic();
	}

	public void StopMusic()
	{
		if (Music.isPlaying)
		{
			Music.Stop();
		}
	}

	public void PlaySound(ERaceSounds _Sound)
	{
		if ((Object)(object)SoundsList[(int)_Sound] != (Object)null && !SoundsList[(int)_Sound].isPlaying)
		{
			SoundsList[(int)_Sound].Play();
		}
	}

	public void StopSound(ERaceSounds _Sound)
	{
		if ((Object)(object)SoundsList[(int)_Sound] != (Object)null && SoundsList[(int)_Sound].isPlaying)
		{
			SoundsList[(int)_Sound].Stop();
		}
	}

	public void ApplyVolume()
	{
		float sfxVolume = Singleton<GameOptionManager>.Instance.GetSfxVolume();
		for (int i = 0; i < SoundsList.Length; i++)
		{
			if (Object.op_Implicit((Object)(object)SoundsList[i]))
			{
				SoundsList[i].volume = sfxVolume;
			}
		}
	}
}
