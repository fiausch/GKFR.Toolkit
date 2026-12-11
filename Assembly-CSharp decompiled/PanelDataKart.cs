using UnityEngine;

public class PanelDataKart : MonoBehaviour
{
	public GameObject m_oGaugeAcceleration;

	public GameObject m_oGaugeSpeed;

	public GameObject m_oGaugeSteering;

	private float m_fAcceleration;

	private float m_fAccelerationTarget;

	private float m_fSpeed;

	private float m_fSpeedTarget;

	private float m_fManiability;

	private float m_fManiabilityTarget;

	public float m_fGaugeInertia = 0.15f;

	private float m_fGaugeScaleMin = 56f;

	private float m_fGaugeScaleMax = 350f;

	private MenuSelectKart m_pMenuSelectKart;

	public void Start()
	{
		m_fAcceleration = (m_fAccelerationTarget = 0f);
		m_fSpeed = (m_fSpeedTarget = 0f);
		m_fManiability = (m_fManiabilityTarget = 0f);
		Transform parent = ((Component)this).transform.parent;
		m_pMenuSelectKart = ((Component)parent).GetComponent<MenuSelectKart>();
		while ((Object)(object)m_pMenuSelectKart == (Object)null)
		{
			parent = parent.parent;
			if (!Object.op_Implicit((Object)(object)parent))
			{
				break;
			}
			m_pMenuSelectKart = ((Component)parent).GetComponent<MenuSelectKart>();
		}
	}

	public void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3(1f, 1f, 1f);
		if (Object.op_Implicit((Object)(object)m_oGaugeAcceleration))
		{
			val = m_oGaugeAcceleration.transform.localScale;
		}
		if (m_fAcceleration != m_fAccelerationTarget)
		{
			m_fAcceleration = Tricks.ComputeInertia(m_fAcceleration, m_fAccelerationTarget, m_fGaugeInertia, Time.deltaTime);
			if (Object.op_Implicit((Object)(object)m_oGaugeAcceleration))
			{
				m_oGaugeAcceleration.transform.localScale = new Vector3(m_fGaugeScaleMin + (m_fGaugeScaleMax - m_fGaugeScaleMin) * m_fAcceleration / 100f, val.y, val.z);
			}
		}
		if (m_fSpeed != m_fSpeedTarget)
		{
			m_fSpeed = Tricks.ComputeInertia(m_fSpeed, m_fSpeedTarget, m_fGaugeInertia, Time.deltaTime);
			if (Object.op_Implicit((Object)(object)m_oGaugeSpeed))
			{
				m_oGaugeSpeed.transform.localScale = new Vector3(m_fGaugeScaleMin + (m_fGaugeScaleMax - m_fGaugeScaleMin) * m_fSpeed / 100f, val.y, val.z);
			}
		}
		if (m_fManiability != m_fManiabilityTarget)
		{
			m_fManiability = Tricks.ComputeInertia(m_fManiability, m_fManiabilityTarget, m_fGaugeInertia, Time.deltaTime);
			if (Object.op_Implicit((Object)(object)m_oGaugeSteering))
			{
				m_oGaugeSteering.transform.localScale = new Vector3(m_fGaugeScaleMin + (m_fGaugeScaleMax - m_fGaugeScaleMin) * m_fManiability / 100f, val.y, val.z);
			}
		}
	}

	public void OnUpdatePanel()
	{
		PlayerConfigPrefabs playerConfigPrefabs = Singleton<GameConfigurator>.Instance.PlayerConfigPrefabs;
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig(m_pMenuSelectKart.LocalPlayerIndex);
		KartCarac component = PlayerGameEntities.GetKartObject(playerConfigPrefabs.KartPrefab[(int)playerConfig.Kart]).GetComponent<KartCarac>();
		CharacterCarac component2 = PlayerGameEntities.GetCharacterObject(playerConfigPrefabs.CharacterPrefab[(int)playerConfig.Character]).GetComponent<CharacterCarac>();
		m_fAccelerationTarget = component.Acceleration + component2.Acceleration + playerConfig.m_oKartCustom.Acceleration;
		m_fSpeedTarget = component.Speed + component2.Speed + playerConfig.m_oKartCustom.Speed;
		m_fManiabilityTarget = component.Maniability + component2.Maniability + playerConfig.m_oKartCustom.Maniability;
		if (component.Owner == playerConfig.Character)
		{
			switch (component.BonusCaracteristic)
			{
			case DrivingCaracteristics.ACCELERATION:
				m_fAccelerationTarget += component.Bonus;
				break;
			case DrivingCaracteristics.SPEED:
				m_fSpeedTarget += component.Bonus;
				break;
			case DrivingCaracteristics.MANIABILITY:
				m_fManiabilityTarget += component.Bonus;
				break;
			}
		}
		if (playerConfig.m_oKartCustom.Owner == playerConfig.Kart)
		{
			switch (playerConfig.m_oKartCustom.BonusCaracteristic)
			{
			case DrivingCaracteristics.ACCELERATION:
				m_fAccelerationTarget += playerConfig.m_oKartCustom.Bonus;
				break;
			case DrivingCaracteristics.SPEED:
				m_fSpeedTarget += playerConfig.m_oKartCustom.Bonus;
				break;
			case DrivingCaracteristics.MANIABILITY:
				m_fManiabilityTarget += playerConfig.m_oKartCustom.Bonus;
				break;
			}
		}
	}
}
