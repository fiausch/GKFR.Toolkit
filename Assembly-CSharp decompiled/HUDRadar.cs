using System;
using System.Collections.Generic;
using UnityEngine;

public class HUDRadar : MonoBehaviour
{
	public List<UISprite> CharacterSprites = new List<UISprite>();

	public List<UISprite> Pies = new List<UISprite>();

	public List<UISprite> AutolockPies = new List<UISprite>();

	private GameObject m_player;

	private int _playerIndex = -1;

	private RcVehicleRaceStats m_playerStats;

	private List<Tuple<GameObject, int, Renderer, RcVehicleRaceStats>> _vehicles;

	private bool _hasStart;

	private float _raceLength;

	public float MaxLimit;

	private float m_fPosXLimit;

	public int RefreshRate = 5;

	private Transform vPlayerTransform;

	private Transform[] vVehicleTransforms = new Transform[8];

	private int m_bUpdate;

	public void Start()
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		foreach (UISprite characterSprite in CharacterSprites)
		{
			((Behaviour)characterSprite).enabled = false;
		}
		foreach (UISprite py in Pies)
		{
			((Behaviour)py).enabled = false;
		}
		foreach (UISprite autolockPy in AutolockPies)
		{
			((Behaviour)autolockPy).enabled = false;
		}
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Combine(SpinBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		GameObject gameObject = ((Component)((Component)this).transform.FindInHierarchy("RadarRef")).gameObject;
		m_fPosXLimit = gameObject.transform.parent.localPosition.x + gameObject.transform.localPosition.x;
	}

	public void OnDestroy()
	{
		UpsideDownBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(UpsideDownBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
		SpinBonusEffect.OnLaunch = (Action<Driver>)Delegate.Remove(SpinBonusEffect.OnLaunch, new Action<Driver>(LaunchAnim));
	}

	private void LaunchAnim(Driver driver)
	{
		((Component)CharacterSprites[driver.LocalId]).GetComponent<Animation>().Play();
	}

	public void StartRace()
	{
		_raceLength = RcMultiPath.GetIdealPath().TotalLength;
		_vehicles = new List<Tuple<GameObject, int, Renderer, RcVehicleRaceStats>>();
		Driver localHumanDriver = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(0);
		_playerIndex = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(localHumanDriver.Id);
		foreach (Driver value in Singleton<GameManager>.Instance.GameMode.Drivers.Values)
		{
			Kart kart = value.Kart;
			int localDriverIndexFromDriverId = Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(value.Id);
			kart.OnRaceEnded = (Action<RcVehicle>)Delegate.Combine(kart.OnRaceEnded, new Action<RcVehicle>(OnVehicleRaceEnded));
			ECharacter owner = ((Component)value).GetComponentInChildren<CharacterCarac>().Owner;
			_vehicles.Add(new Tuple<GameObject, int, Renderer, RcVehicleRaceStats>(((Component)value).gameObject, localDriverIndexFromDriverId, (Renderer)(object)((Component)value).GetComponentInChildren<SkinnedMeshRenderer>(), ((Component)value).GetComponentInChildren<RcVehicleRaceStats>()));
			vVehicleTransforms[localDriverIndexFromDriverId] = ((Component)value).transform;
			((Component)CharacterSprites[localDriverIndexFromDriverId]).GetComponent<UITexturePattern>().ChangeTexture((int)owner);
			if (kart.GetControlType() == RcVehicle.ControlType.Human)
			{
				m_player = ((Component)value).gameObject;
				m_playerStats = ((Component)value).GetComponentInChildren<RcVehicleRaceStats>();
				vPlayerTransform = m_player.transform;
			}
		}
		_hasStart = true;
	}

	public void Update()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		if (!_hasStart || ++m_bUpdate % RefreshRate != 0)
		{
			return;
		}
		float num = m_playerStats.GetDistToEndOfLap();
		foreach (Tuple<GameObject, int, Renderer, RcVehicleRaceStats> vehicle in _vehicles)
		{
			GameObject item = vehicle.Item1;
			int item2 = vehicle.Item2;
			Renderer item3 = vehicle.Item3;
			RcVehicleRaceStats item4 = vehicle.Item4;
			if (item2 == _playerIndex || (Object)(object)item == (Object)null)
			{
				continue;
			}
			Transform val = vVehicleTransforms[item2];
			float distToEndOfLap = item4.GetDistToEndOfLap();
			if (!item3.isVisible)
			{
				float num2 = 0f;
				if (item4.GetLogicNbLap() != m_playerStats.GetLogicNbLap())
				{
					num = _raceLength - num;
					num2 = num + distToEndOfLap;
				}
				else
				{
					num2 = distToEndOfLap - num;
				}
				Vector3 val2 = val.position - vPlayerTransform.position;
				if (num2 >= 0f && num2 <= 50f)
				{
					float num3 = Vector3.Dot(val2, vPlayerTransform.forward);
					Vector3 val3 = vPlayerTransform.position + vPlayerTransform.forward * num3;
					Vector3 val4 = val.position - val3;
					float magnitude = val4.magnitude;
					magnitude *= AngleDir(vPlayerTransform.forward, val2, vPlayerTransform.up);
					UpdateSprite(item2, magnitude, num2, CharacterSprites, 0.1f, pTransformParent: true);
				}
				else
				{
					((Behaviour)CharacterSprites[item2]).enabled = false;
				}
			}
			else
			{
				((Behaviour)CharacterSprites[item2]).enabled = false;
			}
		}
	}

	private void OnVehicleRaceEnded(RcVehicle pVehicle)
	{
		if (pVehicle is Kart && Singleton<GameManager>.Instance.GameMode.GetLocalDriverIndexFromDriverId(pVehicle.GetVehicleId()) == _playerIndex)
		{
			((Component)((Component)CharacterSprites[_playerIndex]).transform.parent).gameObject.SetActive(false);
		}
	}

	private float AngleDir(Vector3 pForward, Vector3 pTargetDir, Vector3 pUp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Dot(Vector3.Cross(pForward, pTargetDir), pUp);
		if ((double)num > 0.0)
		{
			return 1f;
		}
		if ((double)num < 0.0)
		{
			return -1f;
		}
		return 0f;
	}

	public void UpdateSprite(int pIndex, float pPosX, float pDistance, List<UISprite> vSprites, float pPriority, bool pTransformParent)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		UISprite uISprite = vSprites[pIndex];
		((Behaviour)uISprite).enabled = true;
		float num = 1f - pDistance / 50f;
		float num2 = Mathf.Abs(m_fPosXLimit);
		float num3 = pPosX * num2 / (MaxLimit * MaxLimit);
		num3 = Mathf.Clamp(num3, 0f - num2, num2);
		uISprite.alpha = Mathf.Lerp(0.2f, 1f, num);
		if (pTransformParent)
		{
			((Component)uISprite).transform.parent.localPosition = new Vector3(num3, ((Component)uISprite).transform.parent.localPosition.y, 0f - num - pPriority);
		}
		else
		{
			((Component)uISprite).transform.localPosition = new Vector3(num3, ((Component)uISprite).transform.localPosition.y, 0f - num - pPriority);
		}
	}
}
