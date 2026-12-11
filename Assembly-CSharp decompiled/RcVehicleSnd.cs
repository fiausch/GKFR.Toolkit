using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class RcVehicleSnd : MonoBehaviour
{
	public enum eVehicleSounds
	{
		SND_MOTOR = 0,
		SND_SHIFT = 1,
		SND_BRAKE = 2,
		SND_SKID = 3,
		SND_COLL1 = 4,
		SND_COLL2 = 5,
		SND_BOOST = 6,
		SND_MOTOR_IDLE = 20
	}

	public const eVehicleSounds LastVehicleSound = eVehicleSounds.SND_BOOST;

	public List<AudioSource> SoundsList;

	public List<SurfaceSounds> SurfaceSoundsList = new List<SurfaceSounds>();

	protected RcVehicle m_pVehicle;

	private const float m_diffpitchIdle = 1f;

	private RcGearBox m_pGearBox;

	private float m_fBrakingTimer;

	[SerializeField]
	private float m_maxPitch = 1.3f;

	[SerializeField]
	private float m_minPitch = 0.1f;

	[SerializeField]
	private float m_coefPitch = 10f;

	[SerializeField]
	private float m_maxIdlePitch = 5f;

	[SerializeField]
	private float m_minIdlePitch = 1f;

	[SerializeField]
	private float m_coefIdlePitch = 10f;

	[SerializeField]
	private float m_transitionRpm = 0.5f;

	[SerializeField]
	private float m_crossFadeWidth = 0.1f;

	[HideInInspector]
	public float m_fSkidVolume;

	[HideInInspector]
	public float m_fBrakeVolume;

	[HideInInspector]
	public float m_fMinDist;

	[HideInInspector]
	public float m_fMaxDist;

	public void Awake()
	{
		m_pVehicle = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcVehicle>();
		m_pGearBox = ((Component)((Component)this).transform.parent).GetComponentInChildren<RcGearBox>();
	}

	public void OnDestroy()
	{
		Stop();
	}

	public virtual void Start()
	{
		ApplyVolume();
	}

	public void StartMotorSound()
	{
		PlaySound(0, sendToOtherClients: false);
		PlaySound(20, sendToOtherClients: false);
	}

	public void Stop()
	{
		if (Object.op_Implicit((Object)(object)m_pVehicle))
		{
			m_pVehicle = null;
		}
		for (int i = 0; i < SoundsList.Count; i++)
		{
			TermSound(i);
		}
	}

	public void TermSound(int _soundIndex)
	{
		if ((Object)(object)SoundsList[_soundIndex] != (Object)null && SoundsList[_soundIndex].isPlaying)
		{
			SoundsList[_soundIndex].Stop();
		}
	}

	public virtual void Update()
	{
		bool flag = m_pVehicle.IsOnGround();
		float num = Mathf.Abs(m_pGearBox.ComputeNormalizedRpm(m_pVehicle.GetLocalSpeed()));
		if ((Object)(object)SoundsList[0] != (Object)null)
		{
			float num2 = num * m_coefPitch;
			SoundsList[0].pitch = Mathf.Clamp(num2, m_minPitch, m_maxPitch);
			float num3 = 1f;
			if (num < m_transitionRpm + m_crossFadeWidth)
			{
				num3 -= (m_transitionRpm - num) / m_crossFadeWidth;
			}
			SoundsList[20].volume = Mathf.Clamp(num3, 0f, 1f);
			SoundsList[0].volume = Mathf.Clamp(num3, 0f, 1f);
		}
		if ((Object)(object)SoundsList[20] != (Object)null)
		{
			float num4 = num * m_coefIdlePitch + m_minIdlePitch;
			SoundsList[20].pitch = Mathf.Clamp(num4, m_minIdlePitch, m_maxIdlePitch);
			float num5 = 1f;
			if (num > m_transitionRpm - m_crossFadeWidth)
			{
				num5 -= (num - m_transitionRpm) / m_crossFadeWidth;
			}
			SoundsList[20].volume = Mathf.Clamp(num5, 0f, 1f);
		}
		int skidSound = GetSkidSound();
		float driftRatio = m_pVehicle.GetDriftRatio();
		if (Mathf.Abs(driftRatio) > 0f && m_pVehicle.GetGroundSurface() != 0)
		{
			PlaySound(skidSound, sendToOtherClients: false);
			if ((Object)(object)SoundsList[skidSound] != (Object)null)
			{
				SoundsList[skidSound].volume = Mathf.Clamp(m_fSkidVolume * Mathf.Abs(driftRatio), 0f, 1f);
			}
		}
		else
		{
			StopSound(skidSound);
		}
		float num6 = Mathf.Abs(m_pVehicle.GetMotorSpeedMS());
		if ((m_pVehicle.GetMoveFactor() <= -0.5f && m_pVehicle.GetMotorSpeedMS() > 0f) & flag)
		{
			m_fBrakingTimer += Time.deltaTime;
		}
		else
		{
			m_fBrakingTimer = 0f;
		}
		bool flag2 = m_pVehicle.GetDrift() > 0f && m_pVehicle.IsOnGround() && m_pVehicle.GetMotorSpeedMS() > 0f;
		if ((m_fBrakingTimer > 0.3f) | flag2)
		{
			PlaySound(2, sendToOtherClients: false);
			if ((Object)(object)SoundsList[2] != (Object)null)
			{
				float num7 = m_fBrakingTimer / 2f;
				SoundsList[2].volume = Mathf.Clamp(Mathf.Clamp(num7, 0f, 1f) * 2f * m_fBrakeVolume, 0f, 1f);
			}
		}
		else
		{
			StopSound(2);
		}
		for (int i = 0; i < SurfaceSoundsList.Count; i++)
		{
			bool flag3 = false;
			if (flag && num6 > 1f)
			{
				for (int j = 0; j < m_pVehicle.GetVehiclePhysic().GetNbWheels(); j++)
				{
					int wheelSurface = m_pVehicle.GetWheelSurface(j);
					if (((1 << wheelSurface) & SurfaceSoundsList[i].Mask.value) != 0 && (Object)(object)SurfaceSoundsList[i].Sound != (Object)null)
					{
						flag3 = true;
						if (!SurfaceSoundsList[i].Sound.isPlaying)
						{
							SurfaceSoundsList[i].Sound.minDistance = m_fMinDist;
							SurfaceSoundsList[i].Sound.maxDistance = m_fMaxDist;
							SurfaceSoundsList[i].Sound.Play();
						}
						SurfaceSoundsList[i].Sound.pitch = RcUtils.LinearInterpolation(2f, 0.5f, m_pVehicle.GetMaxSpeed(), 2f, num6, clamp: true);
					}
				}
			}
			if ((Object)(object)SurfaceSoundsList[i].Sound != (Object)null && SurfaceSoundsList[i].Sound.isPlaying && !flag3)
			{
				SurfaceSoundsList[i].Sound.Stop();
			}
		}
	}

	[PunRPC]
	public void PlaySound(int sound, bool sendToOtherClients)
	{
		if (!((Object)(object)SoundsList[sound] != (Object)null))
		{
			return;
		}
		if (SoundsList[sound].isPlaying)
		{
			if (sound == 4 || sound == 5 || sound == 1)
			{
				SoundsList[sound].Stop();
				SoundsList[sound].Play();
			}
		}
		else
		{
			SoundsList[sound].pitch = 1f;
			SoundsList[sound].minDistance = m_fMinDist;
			SoundsList[sound].maxDistance = m_fMaxDist;
			SoundsList[sound].Play();
		}
	}

	public void PlaySoundImmediately(int _Sound)
	{
		if ((Object)(object)SoundsList[_Sound] != (Object)null)
		{
			SoundsList[_Sound].Play();
		}
	}

	public void StopSound(int _Sound)
	{
		if ((Object)(object)SoundsList[_Sound] != (Object)null && SoundsList[_Sound].isPlaying)
		{
			SoundsList[_Sound].Stop();
		}
	}

	public virtual void PlayCollisionSound(bool isCollidingWithVehicle, bool sendToOtherClients)
	{
		float num = Random.Range(-0.5f, 0.5f);
		int num2 = -1;
		num2 = ((!isCollidingWithVehicle) ? 5 : 4);
		PlaySound(num2, sendToOtherClients: false);
		SoundsList[num2].pitch = 1f + num;
	}

	public void PauseSounds(bool _Pause)
	{
		((Component)SoundsList[20]).gameObject.SetActive(!_Pause);
		((Component)SoundsList[0]).gameObject.SetActive(!_Pause);
		if (!_Pause)
		{
			SoundsList[20].Play();
			SoundsList[0].Play();
		}
		if (Object.op_Implicit((Object)(object)m_pVehicle.AudioListener) && ((Behaviour)m_pVehicle.AudioListener).enabled)
		{
			AudioListener.pause = _Pause;
		}
	}

	public virtual void ApplyVolume()
	{
	}

	public virtual int GetSkidSound()
	{
		return 3;
	}
}
