using System;
using System.Collections.Generic;
using UnityEngine;

public class KartSound : RcVehicleSnd
{
	public enum EKartSounds
	{
		SND_MINIBOOST_OK = 7,
		SND_FALL,
		SND_FALL_WATER,
		SND_TAKE_BONUS,
		SND_CRASHED,
		SND_SLIDE,
		SND_ASLEEP,
		SND_TELEPORTED,
		SND_LEVITATE,
		SND_SPRING,
		SND_LASAGNA,
		SND_TAKE_COINS,
		SND_SKID2
	}

	public enum EVoices
	{
		Awake,
		Snore,
		Good,
		Good2,
		Bad,
		Bad2,
		Collision,
		Collision2,
		Selection
	}

	public LayerMask WaterLayer;

	public LayerMask KillLayer;

	private ECharacter m_eCharacter;

	private int m_iNbGoodVoices;

	private int m_iNbBadVoices;

	private int m_iNbColVoices;

	private int m_iLastRank;

	public AudioSource VoiceAudioSource;

	[HideInInspector]
	public List<AudioClip> VoiceList = new List<AudioClip>();

	private bool m_bCanSpeak = true;

	public bool CanSpeak
	{
		get
		{
			return m_bCanSpeak;
		}
		set
		{
			m_bCanSpeak = value;
		}
	}

	public ECharacter Character
	{
		get
		{
			return m_eCharacter;
		}
		set
		{
			m_eCharacter = value;
		}
	}

	public override void Start()
	{
		base.Start();
		CanSpeak = false;
		m_iLastRank = -1;
		int length = Enum.GetValues(typeof(EVoices)).Length;
		m_iNbBadVoices = (m_iNbColVoices = (m_iNbGoodVoices = 0));
		for (int i = 0; i < length; i++)
		{
			EVoices eVoices = (EVoices)i;
			if (eVoices.ToString().Contains("Good"))
			{
				m_iNbGoodVoices++;
				continue;
			}
			eVoices = (EVoices)i;
			if (eVoices.ToString().Contains("Bad"))
			{
				m_iNbBadVoices++;
				continue;
			}
			eVoices = (EVoices)i;
			if (eVoices.ToString().Contains("Collision"))
			{
				m_iNbColVoices++;
			}
		}
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1)
		{
			ApplySplitscreenSound();
		}
	}

	public override void Update()
	{
		base.Update();
		Kart kart = (Kart)m_pVehicle;
		for (int i = 0; i < kart.GetVehiclePhysic().GetNbWheels(); i++)
		{
			int wheelSurface = kart.GetWheelSurface(i);
			if (((1 << wheelSurface) & WaterLayer.value) != 0)
			{
				PlaySound(9, sendToOtherClients: false);
			}
			else if (((1 << wheelSurface) & KillLayer.value) != 0)
			{
				PlaySound(8, sendToOtherClients: false);
			}
		}
		int rank = kart.RaceStats.GetRank();
		if (m_iLastRank != rank)
		{
			if (rank < m_iLastRank && Singleton<RandomManager>.Instance.Next(0, 4) < 3)
			{
				kart.KartSound.PlayVoice(EVoices.Good);
			}
			m_iLastRank = rank;
		}
	}

	public void StartVoices()
	{
		CanSpeak = true;
	}

	public void PlayVoice(EVoices eVoice)
	{
		if (!CanSpeak)
		{
			return;
		}
		int num = 0;
		if (eVoice == EVoices.Good || eVoice == EVoices.Bad || eVoice == EVoices.Collision)
		{
			num = Singleton<RandomManager>.Instance.Next(0, eVoice switch
			{
				EVoices.Bad => m_iNbBadVoices, 
				EVoices.Good => m_iNbGoodVoices, 
				_ => m_iNbColVoices, 
			} - 1);
		}
		int index = (int)((int)(eVoice + num) * (Enum.GetValues(typeof(ECharacter)).Length - 1) + m_eCharacter);
		if ((Object)(object)VoiceList[index] != (Object)null && (Object)(object)VoiceAudioSource != (Object)null && !VoiceAudioSource.isPlaying)
		{
			VoiceAudioSource.clip = VoiceList[index];
			VoiceAudioSource.Play();
			if (eVoice == EVoices.Snore)
			{
				VoiceAudioSource.loop = true;
			}
		}
	}

	public void StopVoice()
	{
		if ((Object)(object)VoiceAudioSource != (Object)null && VoiceAudioSource.isPlaying)
		{
			VoiceAudioSource.Stop();
			VoiceAudioSource.loop = false;
		}
	}

	public override void ApplyVolume()
	{
		base.ApplyVolume();
		float sfxVolume = Singleton<GameOptionManager>.Instance.GetSfxVolume();
		if (Object.op_Implicit((Object)(object)VoiceAudioSource))
		{
			VoiceAudioSource.volume = sfxVolume;
		}
	}

	public override void PlayCollisionSound(bool isCollidingWithVehicle, bool sendToOtherClients)
	{
		base.PlayCollisionSound(isCollidingWithVehicle, sendToOtherClients);
		PlayVoice(EVoices.Collision);
	}

	private void ApplySplitscreenSound()
	{
		if (m_pVehicle.GetControlType() == RcVehicle.ControlType.Human)
		{
			float playerVolumeFactor = GetPlayerVolumeFactor(Singleton<GameConfigurator>.Instance.NbLocalPlayers);
			for (int i = 0; i < SoundsList.Count; i++)
			{
				SoundsList[i].spatialBlend = 0f;
				AudioSource val = SoundsList[i];
				val.volume *= playerVolumeFactor;
			}
			VoiceAudioSource.spatialBlend = 0f;
			AudioSource voiceAudioSource = VoiceAudioSource;
			voiceAudioSource.volume *= playerVolumeFactor;
		}
		else if (m_pVehicle.GetControlType() == RcVehicle.ControlType.AI)
		{
			for (int j = 0; j < SoundsList.Count; j++)
			{
				SoundsList[j].volume = 0f;
			}
			VoiceAudioSource.volume = 0f;
		}
	}

	private float GetPlayerVolumeFactor(int nbPlayers)
	{
		return nbPlayers switch
		{
			2 => 0.92f, 
			3 => 0.84f, 
			4 => 0.76f, 
			_ => 1f, 
		};
	}
}
