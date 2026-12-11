using System;
using System.Collections.Generic;
using UnityEngine;

public class HUDMiniMap : MonoBehaviour
{
	private struct VehicleData(int vehicleIndex, RcVehicleRaceStats stats)
	{
		public int vehicleIndex = vehicleIndex;

		public RcVehicleRaceStats stats = stats;
	}

	private const int MAX_DISTANCE_BACKWARD = 30;

	[SerializeField]
	private GameObject[] m_podiumCharacters = new GameObject[3];

	[SerializeField]
	private UISprite[] m_character = new UISprite[8];

	[SerializeField]
	private UILabel[] m_rankLabel = new UILabel[8];

	[SerializeField]
	private UISprite[] m_selector = new UISprite[8];

	[SerializeField]
	private UISprite m_progressionBar;

	[SerializeField]
	private GameObject m_ufo;

	private List<VehicleData> m_vehicles;

	private bool m_hasStart;

	private float m_raceLength;

	private int[] m_characters = new int[8];

	private Transform m_progressionBarTranform;

	private Transform[] m_characterTransform = new Transform[8];

	private int m_updateRate = 1;

	private int m_update;

	public void RemovePlayer(Kart kart)
	{
		((Behaviour)m_selector[kart.GetVehicleId()]).enabled = false;
	}

	public void StartRace()
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		m_raceLength = RcMultiPath.GetIdealPath().TotalLength;
		m_vehicles = new List<VehicleData>();
		bool flag = Singleton<GameConfigurator>.Instance.NbLocalPlayers > 1;
		bool flag2 = true;
		bool flag3 = false;
		if (flag)
		{
			flag2 = false;
			flag3 = true;
		}
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			int localDriverIndexFromDriverId = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(value.Id);
			kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart.OnRaceEnded, new Action<RcVehicle>(OnVehicleRaceEnded));
			ECharacter owner = ((Component)value).GetComponentInChildren<CharacterCarac>().Owner;
			m_vehicles.Add(new VehicleData(localDriverIndexFromDriverId, ((Component)value).GetComponentInChildren<RcVehicleRaceStats>()));
			((Behaviour)m_character[localDriverIndexFromDriverId]).enabled = true;
			((Component)m_character[localDriverIndexFromDriverId]).GetComponent<UITexturePattern>().ChangeTexture((int)owner);
			m_characters[localDriverIndexFromDriverId] = (int)owner;
			((Behaviour)m_selector[localDriverIndexFromDriverId]).enabled = false;
			if (kart.GetControlType() == RcVehicle.ControlType.Human)
			{
				m_character[localDriverIndexFromDriverId].depth = 30;
			}
			m_characterTransform[localDriverIndexFromDriverId] = ((Component)((Component)m_character[localDriverIndexFromDriverId]).transform.parent).transform;
			bool flag4;
			if (value.IsHuman)
			{
				flag4 = flag3;
				flag3 = !flag3;
			}
			else
			{
				flag4 = flag2;
				flag2 = !flag2;
			}
			Transform val = m_characterTransform[localDriverIndexFromDriverId];
			val.localPosition = new Vector3(val.localPosition.x + (float)(flag4 ? (-30) : 30), val.localPosition.y, val.localPosition.z);
		}
		m_hasStart = true;
	}

	private void Start()
	{
		GameObject[] podiumCharacters = m_podiumCharacters;
		for (int i = 0; i < podiumCharacters.Length; i++)
		{
			podiumCharacters[i].SetActive(false);
		}
		m_ufo.SetActive(false);
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(SpinBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		m_progressionBarTranform = ((Component)m_progressionBar).transform;
	}

	private void OnDestroy()
	{
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(SpinBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
	}

	private void LaunchAnim(Driver driver)
	{
		((Component)m_character[driver.LocalId]).GetComponent<Animation>().Play();
	}

	private void Update()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		if (!m_hasStart || ++m_update % m_updateRate != 0)
		{
			return;
		}
		float y = m_progressionBarTranform.localScale.y;
		for (int i = 0; i < m_vehicles.Count; i++)
		{
			VehicleData vehicleData = m_vehicles[i];
			int vehicleIndex = vehicleData.vehicleIndex;
			RcVehicleRaceStats stats = vehicleData.stats;
			int rank = stats.GetRank();
			if (rank < 3)
			{
				m_rankLabel[vehicleIndex].text = (rank + 1).ToString();
			}
			else
			{
				m_rankLabel[vehicleIndex].text = "";
			}
			float distToEndOfLap = stats.GetDistToEndOfLap();
			float num;
			if (stats.GetLogicNbLap() < 1)
			{
				distToEndOfLap = Mathf.Min(distToEndOfLap, 30f);
				num = (0f - y) * ((distToEndOfLap + m_raceLength) / m_raceLength);
			}
			else
			{
				num = (0f - y) * (distToEndOfLap / m_raceLength);
			}
			num -= m_progressionBarTranform.localPosition.y;
			Transform val = m_characterTransform[vehicleIndex];
			val.localPosition = new Vector3(val.localPosition.x, num, val.localPosition.z);
			RcVehicle.ControlType eControlType = stats.GetVehicle().m_eControlType;
			int num2 = -rank;
			switch (eControlType)
			{
			case RcVehicle.ControlType.Human:
				num2 += 20;
				break;
			case RcVehicle.ControlType.Net:
				num2 += 10;
				break;
			}
			m_character[vehicleIndex].depth = num2;
			m_rankLabel[vehicleIndex].depth = num2;
		}
		UpdateUfo();
	}

	private void UpdateUfo()
	{
	}

	private void OnVehicleRaceEnded(RcVehicle pVehicle)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		if (!(pVehicle is Kart))
		{
			return;
		}
		int localDriverIndexFromDriverId = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(pVehicle.GetVehicleId());
		int num = 3;
		bool enabled = ((Behaviour)m_selector[localDriverIndexFromDriverId]).enabled;
		Color color = m_selector[localDriverIndexFromDriverId].color;
		m_rankLabel[localDriverIndexFromDriverId].alpha = 0.25f;
		m_selector[localDriverIndexFromDriverId].alpha = 0.25f;
		m_character[localDriverIndexFromDriverId].alpha = 0.25f;
		num = m_vehicles[localDriverIndexFromDriverId].stats.GetRank();
		if (num < 3)
		{
			m_podiumCharacters[num].SetActive(true);
			UITexturePattern componentInChildren = m_podiumCharacters[num].GetComponentInChildren<UITexturePattern>();
			if (Object.op_Implicit((Object)(object)componentInChildren))
			{
				componentInChildren.ChangeTexture(m_characters[localDriverIndexFromDriverId]);
			}
			UISprite component = ((Component)m_podiumCharacters[num].transform.GetChild(2)).GetComponent<UISprite>();
			((Behaviour)component).enabled = enabled;
			component.color = color;
		}
	}
}
