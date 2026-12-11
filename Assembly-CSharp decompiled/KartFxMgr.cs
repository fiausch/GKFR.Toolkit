using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class KartFxMgr : MonoBehaviour
{
	[Serializable]
	public class SurfaceFx
	{
		public LayerMask SurfaceLayer;

		public GameObject AssociateFx;

		public SurfaceFx()
		{
			AssociateFx = null;
		}
	}

	[Serializable]
	public class KartFx
	{
		public GameObject AssociateFx;

		public bool FollowKart;

		private Transform m_pTransform;

		private GameObject m_pObject;

		private ParticleSystem m_pParticles;

		public Transform Transform
		{
			get
			{
				return m_pTransform;
			}
			set
			{
				m_pTransform = value;
			}
		}

		public GameObject Object
		{
			get
			{
				return m_pObject;
			}
			set
			{
				m_pObject = value;
				Transform = m_pObject.transform;
				m_pParticles = m_pObject.GetComponent<ParticleSystem>();
			}
		}

		public ParticleSystem ParticleSystem => m_pParticles;

		public KartFx()
		{
			AssociateFx = null;
			FollowKart = true;
			m_pTransform = null;
			m_pObject = null;
			m_pParticles = null;
		}
	}

	public const float VIBRATION_SPEED_THRESHOLD_OFFROAD = 20f;

	public float SpeedToProduceSurfaceFx = 7f;

	public List<SurfaceFx> SurfacesFx = new List<SurfaceFx>();

	public LayerMask WaterLayer;

	private Kart m_pKart;

	private List<GameObject> SurfaceFxGameObject = new List<GameObject>();

	[HideInInspector]
	[SerializeField]
	private KartFx[] KartFxs = new KartFx[Enum.GetValues(typeof(eKartFx)).Length];

	private List<PipeFx> m_smokePipes = new List<PipeFx>();

	private List<PipeFx> m_firstBoostPipes = new List<PipeFx>();

	private List<PipeFx> m_secondBoostPipes = new List<PipeFx>();

	private List<PipeFx> m_perfumeBoostPipes = new List<PipeFx>();

	private List<Material> m_blinkingMaterials;

	public void OnDestroy()
	{
		Stop();
		if (KartFxs == null)
		{
			return;
		}
		for (int i = 0; i < KartFxs.Length; i++)
		{
			if (KartFxs[i] != null && !KartFxs[i].FollowKart)
			{
				Object.Destroy((Object)(object)KartFxs[i].Object);
			}
		}
	}

	public void Start()
	{
		m_pKart = ((Component)((Component)this).transform.parent.Find("Tunning")).GetComponent<Kart>();
		InitPipes();
		InitBlinkingFX();
	}

	public void Stop()
	{
		if (!Object.op_Implicit((Object)(object)m_pKart))
		{
			return;
		}
		m_pKart = null;
		StopAllOtherSurfaceFx(null);
		if (KartFxs == null)
		{
			return;
		}
		for (int i = 0; i < KartFxs.Length; i++)
		{
			if ((Object)(object)KartFxs[i].AssociateFx != (Object)null)
			{
				KartFxs[i].AssociateFx.GetComponent<ParticleSystem>().Stop();
			}
		}
	}

	public void InstantiateAndAttach(Transform _Parent)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < SurfacesFx.Count; i++)
		{
			if ((Object)(object)SurfacesFx[i].AssociateFx != (Object)null)
			{
				SurfaceFxGameObject.Add(Object.Instantiate<GameObject>(SurfacesFx[i].AssociateFx));
				SurfaceFxGameObject[i].transform.position = _Parent.position;
				SurfaceFxGameObject[i].transform.parent = _Parent;
			}
		}
		for (int j = 0; j < KartFxs.Length; j++)
		{
			if ((Object)(object)KartFxs[j].AssociateFx != (Object)null)
			{
				KartFxs[j].Object = Object.Instantiate<GameObject>(KartFxs[j].AssociateFx);
				if (KartFxs[j].FollowKart)
				{
					KartFxs[j].Transform.parent = _Parent;
					KartFxs[j].Transform.localPosition = Vector3.zero;
				}
			}
		}
	}

	public void Update()
	{
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_pKart == (Object)null)
		{
			return;
		}
		float wheelSpeed = m_pKart.GetVehiclePhysic().GetWheelSpeed();
		bool flag = wheelSpeed >= SpeedToProduceSurfaceFx || wheelSpeed <= 0f - SpeedToProduceSurfaceFx;
		bool flag2 = false;
		for (int i = 0; i < SurfacesFx.Count; i++)
		{
			if (SurfaceFxGameObject[i].GetComponent<ParticleSystem>().isPlaying)
			{
				flag2 = true;
				break;
			}
		}
		for (int j = 0; j < SurfacesFx.Count; j++)
		{
			if (!flag)
			{
				if (SurfaceFxGameObject[j].GetComponent<ParticleSystem>().isPlaying)
				{
					SurfaceFxGameObject[j].GetComponent<ParticleSystem>().Stop();
				}
				continue;
			}
			bool flag3 = false;
			for (int k = 0; k < m_pKart.GetVehiclePhysic().GetNbWheels(); k++)
			{
				int wheelSurface = m_pKart.GetWheelSurface(k);
				if (m_pKart.IsOnGround(k) && ((1 << wheelSurface) & SurfacesFx[j].SurfaceLayer.value) != 0)
				{
					flag3 = true;
					break;
				}
			}
			MainModule main;
			if (flag3 && !SurfaceFxGameObject[j].GetComponent<ParticleSystem>().isPlaying)
			{
				main = SurfaceFxGameObject[j].GetComponent<ParticleSystem>().main;
				MinMaxCurve startSpeed = main.startSpeed;
				startSpeed.constant = Mathf.Abs(wheelSpeed);
				SurfaceFxGameObject[j].GetComponent<ParticleSystem>().Play();
				m_pKart.Driver.VibrationManager.Play(VibrationManager.Vibration.OFFROAD);
				StopAllOtherSurfaceFx(SurfaceFxGameObject[j]);
				break;
			}
			if (flag3 && SurfaceFxGameObject[j].GetComponent<ParticleSystem>().isPlaying)
			{
				main = SurfaceFxGameObject[j].GetComponent<ParticleSystem>().main;
				MinMaxCurve startSpeed2 = main.startSpeed;
				startSpeed2.constant = Mathf.Abs(wheelSpeed);
				if (Mathf.Abs(m_pKart.GetSpeedKPH()) < 20f)
				{
					m_pKart.Driver.VibrationManager.Stop(VibrationManager.Vibration.OFFROAD);
				}
				else
				{
					m_pKart.Driver.VibrationManager.Play(VibrationManager.Vibration.OFFROAD);
				}
			}
			else if ((!flag3 && SurfaceFxGameObject[j].GetComponent<ParticleSystem>().isPlaying) || !flag2)
			{
				SurfaceFxGameObject[j].GetComponent<ParticleSystem>().Stop();
				m_pKart.Driver.VibrationManager.Stop(VibrationManager.Vibration.OFFROAD);
			}
		}
		if ((Object)(object)m_pKart.ColliderToIgnore != (Object)null && ((1 << ((Component)m_pKart.ColliderToIgnore).gameObject.layer) & WaterLayer.value) != 0)
		{
			if (!KartFxs[7].ParticleSystem.isPlaying)
			{
				PlayKartFx(eKartFx.Dive, sendToOtherClients: true);
			}
			return;
		}
		for (int l = 0; l < m_pKart.GetVehiclePhysic().GetNbWheels(); l++)
		{
			int wheelSurface2 = m_pKart.GetWheelSurface(l);
			if (((1 << wheelSurface2) & WaterLayer.value) != 0 && !KartFxs[7].ParticleSystem.isPlaying)
			{
				PlayKartFx(eKartFx.Dive, sendToOtherClients: true);
				m_pKart.ForceResetWheelSurface();
				break;
			}
		}
	}

	public void StopAllOtherSurfaceFx(GameObject _ExeptMe)
	{
		foreach (GameObject item in SurfaceFxGameObject)
		{
			if ((Object)(object)item != (Object)(object)_ExeptMe && item.GetComponent<ParticleSystem>().isPlaying)
			{
				item.GetComponent<ParticleSystem>().Stop();
			}
		}
	}

	public void PlayKartFx(eKartFx fx, bool sendToOtherClients)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		MainModule main = KartFxs[(int)fx].ParticleSystem.main;
		if (!main.loop || KartFxs[(int)fx].ParticleSystem.isPlaying)
		{
			main = KartFxs[(int)fx].ParticleSystem.main;
			if (main.loop)
			{
				return;
			}
		}
		if (sendToOtherClients && GkNetMgr.Instance.IsConnected)
		{
			GkNetMgr.Instance.Rpc((MonoBehaviour)(object)m_pKart.Driver, "PlayKartFx", (RpcTarget)1, (byte)fx);
		}
		if (!KartFxs[(int)fx].FollowKart)
		{
			KartFxs[(int)fx].Transform.position = m_pKart.Transform.position;
		}
		KartFxs[(int)fx].ParticleSystem.Play();
	}

	[PunRPC]
	public void PlayKartFxAtPos(eKartFx fx, Vector3 pos, bool sendToOtherClients, bool isLocalPos = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		MainModule main = KartFxs[(int)fx].ParticleSystem.main;
		if (!main.loop || KartFxs[(int)fx].ParticleSystem.isPlaying)
		{
			main = KartFxs[(int)fx].ParticleSystem.main;
			if (main.loop)
			{
				return;
			}
		}
		if (KartFxs[(int)fx].FollowKart && !isLocalPos)
		{
			Matrix4x4 worldToLocalMatrix = ((Component)this).transform.worldToLocalMatrix;
			pos = worldToLocalMatrix.MultiplyPoint(pos);
		}
		if (KartFxs[(int)fx].FollowKart)
		{
			KartFxs[(int)fx].Transform.localPosition = pos;
		}
		else
		{
			KartFxs[(int)fx].Transform.position = pos;
		}
		KartFxs[(int)fx].ParticleSystem.Play();
	}

	public void PlayBoostFx(bool sendToOtherClients)
	{
		StopPipesFx(m_smokePipes);
		if (m_pKart.GetBoostLevel() == 0)
		{
			m_pKart.FxMgr.PlayKartFx(eKartFx.FirstBoost, sendToOtherClients);
			PlayPipesFx(m_firstBoostPipes);
		}
		else
		{
			m_pKart.FxMgr.PlayKartFx(eKartFx.SecondBoost, sendToOtherClients);
			PlayPipesFx(m_secondBoostPipes);
		}
	}

	public void PlayPerfumePipesFx(bool sendToOtherClients)
	{
		StopPipesFx(m_smokePipes);
		PlayPipesFx(m_perfumeBoostPipes);
	}

	public void StopKartFx(eKartFx fx, bool sendToOtherClients)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (KartFxs[(int)fx] != null && (Object)(object)KartFxs[(int)fx].ParticleSystem != (Object)null && KartFxs[(int)fx].ParticleSystem.isPlaying)
		{
			if (sendToOtherClients && GkNetMgr.Instance.IsConnected)
			{
				GkNetMgr.Instance.Rpc((MonoBehaviour)(object)m_pKart.Driver, "StopKartFx", (RpcTarget)1, (byte)fx);
			}
			if (!KartFxs[(int)fx].FollowKart)
			{
				KartFxs[(int)fx].Transform.position = m_pKart.Transform.position;
			}
			KartFxs[(int)fx].ParticleSystem.Stop();
			KartFxs[(int)fx].ParticleSystem.Clear();
		}
	}

	public void StopDriftFx(bool sendToOtherClients)
	{
		StopKartFx(eKartFx.NoBoost, sendToOtherClients);
		StopKartFx(eKartFx.FirstThreshold, sendToOtherClients);
		StopKartFx(eKartFx.SecondThreshold, sendToOtherClients);
	}

	public void StopBoostFx(bool sendToOtherClients)
	{
		StopKartFx(eKartFx.FirstBoost, sendToOtherClients);
		StopKartFx(eKartFx.SecondBoost, sendToOtherClients);
		StopPipesFx(m_firstBoostPipes);
		StopPipesFx(m_secondBoostPipes);
		PlayPipesFx(m_smokePipes);
	}

	public void StopPerfumePipesFx(bool sendToOtherClients)
	{
		StopPipesFx(m_perfumeBoostPipes);
	}

	public void StopAllFX()
	{
		StopAllOtherSurfaceFx(null);
		StopBoostFx(sendToOtherClients: false);
		StopDriftFx(sendToOtherClients: false);
		StopPerfumePipesFx(sendToOtherClients: false);
	}

	public void InitBlinkingFX()
	{
		CharacterCarac componentInChildren = ((Component)m_pKart.Driver).GetComponentInChildren<CharacterCarac>();
		KartCarac componentInChildren2 = ((Component)m_pKart.Driver).GetComponentInChildren<KartCarac>();
		m_blinkingMaterials = new List<Material>(4 + componentInChildren.OtherRenderers.Count + componentInChildren2.OtherRenderers.Count);
		m_blinkingMaterials.Add(componentInChildren.CaracRenderer.material);
		for (int i = 0; i < componentInChildren.OtherRenderers.Count; i++)
		{
			m_blinkingMaterials.Add(componentInChildren.OtherRenderers[i].material);
		}
		m_blinkingMaterials.Add(componentInChildren2.CaracRenderer.material);
		for (int j = 0; j < componentInChildren2.OtherRenderers.Count; j++)
		{
			m_blinkingMaterials.Add(componentInChildren2.OtherRenderers[j].material);
		}
		m_blinkingMaterials.Add(((Component)m_pKart.Driver).GetComponentInChildren<BonusCustom>().CaracRenderer.material);
		m_blinkingMaterials.Add(((Component)m_pKart.Driver).GetComponentInChildren<KartCustom>().CaracRenderer.material);
	}

	public void SetBlinkingFXActive(bool value)
	{
		if (m_blinkingMaterials != null)
		{
			float num = (value ? 1f : 0f);
			for (int i = 0; i < m_blinkingMaterials.Count; i++)
			{
				m_blinkingMaterials[i].SetFloat("_Is_Invulnerability", num);
			}
		}
	}

	private void InitPipes()
	{
		PipeFx[] componentsInChildren = ((Component)((Component)m_pKart.Driver).GetComponentInChildren<KartCarac>()).GetComponentsInChildren<PipeFx>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			switch (componentsInChildren[i].type)
			{
			case PipeFx.PIPE_TYPE.SMOKE_IDLE:
				m_smokePipes.Add(componentsInChildren[i]);
				break;
			case PipeFx.PIPE_TYPE.FIRST_BOOST:
				m_firstBoostPipes.Add(componentsInChildren[i]);
				break;
			case PipeFx.PIPE_TYPE.SECOND_BOOST:
				m_secondBoostPipes.Add(componentsInChildren[i]);
				break;
			case PipeFx.PIPE_TYPE.PERFUME_BOOST:
				m_perfumeBoostPipes.Add(componentsInChildren[i]);
				break;
			}
		}
	}

	private void PlayPipesFx(List<PipeFx> pipes)
	{
		for (int i = 0; i < pipes.Count; i++)
		{
			pipes[i].Play();
		}
	}

	private void StopPipesFx(List<PipeFx> pipes)
	{
		for (int i = 0; i < pipes.Count; i++)
		{
			pipes[i].Stop();
		}
	}
}
