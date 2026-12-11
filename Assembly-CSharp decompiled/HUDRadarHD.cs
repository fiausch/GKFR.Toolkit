using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDRadarHD : MonoBehaviour
{
	private enum RADAR_ITEM_TYPE
	{
		PLAYER,
		PIE,
		AUTOPIE
	}

	private struct HUDPie(PieBonusEntity pie, int pieIndex)
	{
		public PieBonusEntity entity = pie;

		public int index = pieIndex;

		public override bool Equals(object obj)
		{
			if (!(obj is HUDPie hUDPie))
			{
				return false;
			}
			return index == hUDPie.index;
		}

		public override int GetHashCode()
		{
			return index.GetHashCode();
		}
	}

	private const float PERCENTAGE_OF_SCREEN_USED = 0.8f;

	private const float MAX_LATERAL_DISTANCE = 50f;

	private const float MIN_DISTANCE = 2.25f;

	[SerializeField]
	private Sprite m_pieSprite;

	[SerializeField]
	private Sprite m_autolockPieSprite;

	[SerializeField]
	private RadarItem m_radarItem;

	[SerializeField]
	private int m_refreshRate = 5;

	[SerializeField]
	private float m_maxLateralDistance = 3f;

	[SerializeField]
	private float m_maxPlayerDistance = 25f;

	[SerializeField]
	private float m_maxPieDistance = 60f;

	private RadarItem[] m_characters = new RadarItem[8];

	private RadarItem[] m_pies = new RadarItem[20];

	private RadarItem[] m_autolockPies = new RadarItem[20];

	private Driver m_player;

	private int m_playerIndex = -1;

	private RcVehicleRaceStats m_playerStats;

	private List<Tuple<GameObject, int, Renderer, RcVehicleRaceStats>> m_vehicles;

	private bool m_hasStart;

	private float m_screenHalfWidth;

	private Transform m_playerTransform;

	private Transform[] m_vehicleTransforms = new Transform[8];

	private int m_update;

	private GameObject m_imagesParent;

	private Dictionary<int, HUDPie> m_piesIdToPiesIndex = new Dictionary<int, HUDPie>();

	private Dictionary<int, HUDPie> m_autopiesIdToAutopiesIndex = new Dictionary<int, HUDPie>();

	public void Enter()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		PieBonusEntity.OnLaunchRelay.AddListener(OnLaunchPie);
		PieBonusEntity.OnDestroyRelay.AddListener(OnDestroyPie);
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(SpinBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		RectTransform component = ((Component)this).GetComponent<RectTransform>();
		Rect rect = component.rect;
		m_screenHalfWidth = rect.width * 0.8f / 2f;
	}

	public void Exit()
	{
		PieBonusEntity.OnLaunchRelay.RemoveListener(OnLaunchPie);
		PieBonusEntity.OnDestroyRelay.RemoveListener(OnDestroyPie);
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(SpinBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
	}

	public void StartRace(Driver playerDriver)
	{
		m_vehicles = new List<Tuple<GameObject, int, Renderer, RcVehicleRaceStats>>();
		m_playerIndex = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(playerDriver.Id);
		m_player = playerDriver;
		m_playerStats = playerDriver.Kart.RaceStats;
		m_playerTransform = ((Component)m_player).transform;
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			int localDriverIndexFromDriverId = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(value.Id);
			kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart.OnRaceEnded, new Action<RcVehicle>(OnVehicleRaceEnded));
			ECharacter owner = ((Component)value).GetComponentInChildren<CharacterCarac>().Owner;
			m_vehicles.Add(new Tuple<GameObject, int, Renderer, RcVehicleRaceStats>(((Component)value).gameObject, localDriverIndexFromDriverId, (Renderer)(object)((Component)value).GetComponentInChildren<SkinnedMeshRenderer>(), value.Kart.RaceStats));
			m_vehicleTransforms[localDriverIndexFromDriverId] = ((Component)value).transform;
			m_characters[localDriverIndexFromDriverId].MainImage.sprite = UISprites.CharactersFaces[(int)owner];
		}
		for (int i = 0; i < m_characters.Length; i++)
		{
			((Component)m_characters[i]).gameObject.SetActive(false);
		}
		for (int j = 0; j < m_pies.Length; j++)
		{
			((Component)m_pies[j]).gameObject.SetActive(false);
		}
		for (int k = 0; k < m_autolockPies.Length; k++)
		{
			((Component)m_autolockPies[k]).gameObject.SetActive(false);
		}
		m_piesIdToPiesIndex.Clear();
		m_autopiesIdToAutopiesIndex.Clear();
		m_hasStart = false;
	}

	public void OnEnterRaceGameState()
	{
		m_hasStart = true;
	}

	public void EndRace()
	{
		m_hasStart = false;
	}

	public void FixedUpdate()
	{
		m_imagesParent.SetActive(!m_player.Hud.Position.WrongWay);
		if (!m_hasStart || ++m_update % m_refreshRate != 0)
		{
			return;
		}
		float distToEndLine = m_playerStats.GetDistToEndLine();
		foreach (Tuple<GameObject, int, Renderer, RcVehicleRaceStats> vehicle in m_vehicles)
		{
			GameObject item = vehicle.Item1;
			int item2 = vehicle.Item2;
			if (item2 != m_playerIndex && !((Object)(object)item == (Object)null))
			{
				Transform itemTransform = m_vehicleTransforms[item2];
				UpdatePositionOnRadar(RADAR_ITEM_TYPE.PLAYER, itemTransform, m_characters[item2]);
			}
		}
		UpdatePies(RADAR_ITEM_TYPE.PIE, distToEndLine, m_piesIdToPiesIndex, m_pies);
		UpdatePies(RADAR_ITEM_TYPE.AUTOPIE, distToEndLine, m_autopiesIdToAutopiesIndex, m_autolockPies);
	}

	private void Awake()
	{
		m_imagesParent = ((Component)((Component)this).transform.GetChild(0)).gameObject;
		for (int i = 0; i < m_characters.Length; i++)
		{
			m_characters[i] = Object.Instantiate<RadarItem>(m_radarItem, ((Component)m_radarItem).transform.parent);
			((Component)m_characters[i]).gameObject.SetActive(false);
		}
		for (int j = 0; j < m_pies.Length; j++)
		{
			m_pies[j] = Object.Instantiate<RadarItem>(m_radarItem, ((Component)m_radarItem).transform.parent);
			((Component)m_pies[j]).gameObject.SetActive(false);
			m_pies[j].MainImage.sprite = m_pieSprite;
		}
		for (int k = 0; k < m_autolockPies.Length; k++)
		{
			m_autolockPies[k] = Object.Instantiate<RadarItem>(m_radarItem, ((Component)m_radarItem).transform.parent);
			((Component)m_autolockPies[k]).gameObject.SetActive(false);
			m_autolockPies[k].MainImage.sprite = m_autolockPieSprite;
		}
		((Component)m_radarItem).gameObject.SetActive(false);
	}

	private void LaunchAnim(Driver driver)
	{
		((Component)m_characters[driver.LocalId].MainImage).GetComponent<Animation>().Play();
	}

	private void OnVehicleRaceEnded(RcVehicle vehicle)
	{
		if (vehicle is Kart && Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(vehicle.GetVehicleId()) == m_playerIndex)
		{
			((Component)this).gameObject.SetActive(false);
		}
	}

	private void UpdatePies(RADAR_ITEM_TYPE type, float playerPos, Dictionary<int, HUDPie> piesIdToPiesIndex, RadarItem[] pies)
	{
		int priority = ((type == RADAR_ITEM_TYPE.PIE) ? 1 : 2);
		foreach (HUDPie value in piesIdToPiesIndex.Values)
		{
			if (value.index >= 0)
			{
				RadarItem item = pies[value.index];
				UpdatePositionOnRadar(type, ((Component)value.entity).transform, item, priority);
			}
		}
	}

	private void UpdateRadarItem(RADAR_ITEM_TYPE type, RadarItem item, float posX, float distance, float maxDistance, int priority)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Component)item).gameObject.activeSelf)
		{
			((Component)item).gameObject.SetActive(true);
		}
		float num = 1f - distance / maxDistance;
		float num2 = posX * m_screenHalfWidth;
		if (type == RADAR_ITEM_TYPE.PLAYER)
		{
			float a = Mathf.Lerp(0.25f, 1f, num);
			Color color = ((Graphic)item.MainImage).color;
			color.a = a;
			((Graphic)item.MainImage).color = color;
			color = ((Graphic)item.CursorImage).color;
			color.a = a;
			((Graphic)item.CursorImage).color = color;
		}
		((Component)item).transform.localPosition = new Vector3(num2, ((Component)item).transform.localPosition.y, 0f - num - (float)priority);
		((Component)item).transform.localScale = Vector3.one * Mathf.Lerp(0.25f, 1f, num);
	}

	private void UpdatePositionOnRadar(RADAR_ITEM_TYPE type, Transform itemTransform, RadarItem item, int priority = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)item == (Object)null)
		{
			return;
		}
		Vector3 val = m_playerTransform.position - itemTransform.position;
		float magnitude = val.magnitude;
		bool flag = Vector3.Dot(val, ((Component)m_player.Kart.AttachedCamera).transform.forward) > 0f;
		float num = ((type == RADAR_ITEM_TYPE.PLAYER) ? m_maxPlayerDistance : m_maxPieDistance);
		if (flag && magnitude >= 2.25f && magnitude <= num)
		{
			float posX = 0f;
			if (type != RADAR_ITEM_TYPE.AUTOPIE)
			{
				posX = Mathf.Clamp(Vector3.Dot(val, -((Component)m_player.Kart.AttachedCamera).transform.right), 0f - m_maxLateralDistance, m_maxLateralDistance) / m_maxLateralDistance;
			}
			UpdateRadarItem(type, item, posX, magnitude, num, priority);
		}
		else if (((Component)item).gameObject.activeSelf)
		{
			((Component)item).gameObject.SetActive(false);
		}
	}

	private void OnLaunchPie(PieBonusEntity pie)
	{
		if (pie.IsBehind || pie.Launcher.DriverId == m_player.Id)
		{
			return;
		}
		GetSpecificPieElements(pie, out var dictionaryToUse, out var pies);
		HUDPie value = new HUDPie(null, -1);
		int pieIndex = -1;
		for (int i = 0; i < pies.Length; i++)
		{
			value.index = i;
			if (!dictionaryToUse.ContainsValue(value))
			{
				pieIndex = i;
				break;
			}
		}
		dictionaryToUse.Add(pie.Id, new HUDPie(pie, pieIndex));
	}

	private void OnDestroyPie(PieBonusEntity pie)
	{
		if (!pie.IsBehind && pie.Launcher.DriverId != m_player.Id)
		{
			GetSpecificPieElements(pie, out var dictionaryToUse, out var pies);
			if (dictionaryToUse.TryGetValue(pie.Id, out var value) && value.index != -1)
			{
				((Component)pies[value.index]).gameObject.SetActive(false);
			}
			dictionaryToUse.Remove(pie.Id);
		}
	}

	private void GetSpecificPieElements(PieBonusEntity pie, out Dictionary<int, HUDPie> dictionaryToUse, out RadarItem[] pies)
	{
		if (pie is AutolockPieBonusEntity)
		{
			dictionaryToUse = m_autopiesIdToAutopiesIndex;
			pies = m_autolockPies;
		}
		else
		{
			dictionaryToUse = m_piesIdToPiesIndex;
			pies = m_pies;
		}
	}
}
