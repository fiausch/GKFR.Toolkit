using System.Runtime.CompilerServices;
using Aube;
using UnityEngine;

public class PlayerBuilder : MonoBehaviour
{
	public struct BuildConfig
	{
		public int CharacterIndex { get; set; }

		public int KartIndex { get; set; }

		public string CustomName { get; set; }

		public string HatName { get; set; }

		public int NbStars { get; set; }

		public int DriverId { get; set; }

		public int CreatorDriverId { get; set; }

		public int LocalHumanId { get; set; }

		public bool Lock { get; set; }

		public bool IsAi { get; set; }

		public bool IsLocal { get; set; }

		public E_AILevel AiLevel { get; set; }

		public string Nickname { get; set; }

		public Vector3 Color
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public string PlayerOnlineId { get; set; }

		public BuildConfig(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, int creatorDriverId, string playerOnlineId)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			CharacterIndex = characterIndex;
			KartIndex = kartIndex;
			CustomName = customName;
			HatName = hatName;
			NbStars = nbStars;
			DriverId = driverId;
			CreatorDriverId = creatorDriverId;
			LocalHumanId = localHumanId;
			Lock = lockk;
			IsAi = isAi;
			IsLocal = isLocal;
			AiLevel = aiLevel;
			Nickname = nickname;
			Color = color;
			PlayerOnlineId = playerOnlineId;
		}
	}

	private string[] m_sGraphicalWheel = new string[4] { "G_Wheel_RL", "G_Wheel_FL", "G_Wheel_RR", "G_Wheel_FR" };

	private string[] m_sPhysicalWheel = new string[4] { "Wheel_RL", "Wheel_FL", "Wheel_RR", "Wheel_FR" };

	public void Build(int characterIndex, int kartIndex, string customName, string hatName, int nbStars, int driverId, int localHumanId, bool lockk, bool isAi, bool isLocal, E_AILevel aiLevel, string nickname, Vector3 color, string playerOnlineId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected Obj, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		PlayerConfigPrefabs playerConfigPrefabs = Singleton<GameConfigurator>.Instance.PlayerConfigPrefabs;
		GameObject val = null;
		GameObject val2 = null;
		((Component)this).transform.localPosition = Vector3.zero;
		if (characterIndex != -1 && kartIndex != -1)
		{
			GameObject val3 = Object.Instantiate<GameObject>(PlayerGameEntities.GetKartObject(playerConfigPrefabs.KartPrefab[kartIndex]));
			KartBonesData component = val3.GetComponent<KartBonesData>();
			Transform root = component.Root;
			val3.transform.parent = ((Component)this).transform;
			val3.transform.localPosition = Vector3.zero;
			GameObject gameObject = ((Component)((Component)this).transform.Find("Tunning")).gameObject;
			gameObject.GetComponent<StatsModifiers>().PlayerCustom = ((Component)this).GetComponentInChildren<PlayerCustom>();
			gameObject.GetComponent<StatsModifiers>().Driver = ((Component)this).GetComponent<Driver>();
			for (int i = 0; i < component.KartWheelsBones.Length; i++)
			{
				AssignWheel(i, component, root);
			}
			GameObject val4 = new GameObject("Kart_FX");
			val4.transform.parent = component.Root;
			val4.transform.localPosition = Vector3.zero;
			KartFxMgr componentInChildren = ((Component)this).GetComponentInChildren<KartFxMgr>();
			if ((Object)(object)componentInChildren != (Object)null)
			{
				componentInChildren.InstantiateAndAttach(val4.transform);
				if (((Behaviour)componentInChildren).enabled)
				{
					Log.Error("KartFxMgr component must be disabled before build");
				}
				((Behaviour)componentInChildren).enabled = true;
			}
			GameObject val5 = Object.Instantiate<GameObject>(PlayerGameEntities.GetCharacterObject(playerConfigPrefabs.CharacterPrefab[characterIndex]));
			val5.transform.parent = component.Body;
			KartAnim componentInChildren2 = ((Component)this).GetComponentInChildren<KartAnim>();
			if (((Behaviour)componentInChildren2).enabled)
			{
				Log.Error("KartAnim component must be disabled before build");
			}
			((Behaviour)componentInChildren2).enabled = true;
			componentInChildren2.m_pKartAnimatorOwner = val3.transform;
			CharacterCarac component2 = val5.GetComponent<CharacterCarac>();
			componentInChildren2.CharacterAnimator = component2.CharacterAnimator;
			componentInChildren2.Init();
			RcKinematicPhysic componentInChildren3 = ((Component)this).GetComponentInChildren<RcKinematicPhysic>();
			componentInChildren3.m_pVehicleMesh = val3.transform;
			componentInChildren3.m_pBodyMesh = component.Root;
			componentInChildren3.Difficulty = Singleton<GameConfigurator>.Instance.Difficulty;
			PlayerCarac componentInChildren4 = ((Component)this).GetComponentInChildren<PlayerCarac>();
			componentInChildren4.KartCarac = val3.GetComponent<KartCarac>();
			componentInChildren4.CharacterCarac = val5.GetComponent<CharacterCarac>();
			if (customName != null)
			{
				Object kartCustomObject = (Object)(object)PlayerGameEntities.GetKartCustomObject(customName);
				if (kartCustomObject != (Object)null)
				{
					val = (GameObject)Object.Instantiate(kartCustomObject);
					val.transform.parent = component.Body;
					((Component)this).GetComponentInChildren<PlayerCustom>().KartCustom = val.GetComponent<KartCustom>();
				}
			}
			if (hatName != null)
			{
				Object hatObject = (Object)(object)PlayerGameEntities.GetHatObject(hatName);
				if (hatObject != (Object)null)
				{
					val2 = (GameObject)Object.Instantiate(hatObject);
					Transform child = val5.transform.GetChild(0);
					val2.transform.parent = ((Component)child).GetComponent<CharacterBonesData>().HeadBone;
					PlayerCustom componentInChildren5 = ((Component)this).GetComponentInChildren<PlayerCustom>();
					val2.transform.localPosition = Vector3.zero;
					componentInChildren5.BonusCustom = val2.GetComponent<BonusCustom>();
					if ((Object)(object)componentInChildren5.BonusCustom != (Object)null)
					{
						Template template = componentInChildren5.BonusCustom.GetTemplate((ECharacter)characterIndex);
						if (template != null)
						{
							val2.transform.localPosition = template.Position;
							val2.transform.localScale = template.Scale;
						}
					}
					for (int num = val2.transform.childCount - 1; num >= 0; num--)
					{
						Transform child2 = val2.transform.GetChild(num);
						if (((Object)child2).name.Contains("LOD"))
						{
							child2.parent = val5.transform;
						}
					}
				}
			}
			LodRemote component3 = val3.GetComponent<LodRemote>();
			if (Object.op_Implicit((Object)(object)component3))
			{
				component3.m_pLodGroupReceiver[0] = val5.GetComponent<LODGroup>();
				component3.m_pLodGroupReceiver[1] = val2.GetComponent<LODGroup>();
				component3.m_pLodGroupReceiver[2] = val.GetComponent<LODGroup>();
			}
			LODGroup component4 = val3.GetComponent<LODGroup>();
			if (!isAi && component4.enabled)
			{
				component4.ForceLOD(0);
			}
		}
		Driver component5 = ((Component)this).GetComponent<Driver>();
		Kart componentInChildren6 = ((Component)this).GetComponentInChildren<Kart>();
		componentInChildren6.SetLocked(lockk);
		componentInChildren6.DriverId = driverId;
		componentInChildren6.Driver = component5;
		component5.Id = driverId;
		component5.IsAi = isAi;
		component5.IsLocal = isLocal;
		component5.LocalHumanId = localHumanId;
		component5.Kart = componentInChildren6;
		component5.AiLevel = aiLevel;
		if (isLocal)
		{
			if (isAi)
			{
				componentInChildren6.SetControlType(RcVehicle.ControlType.AI);
				Object.DestroyImmediate((Object)(object)((Component)this).GetComponentInChildren<RcHumanController>());
			}
			else
			{
				componentInChildren6.SetControlType(RcVehicle.ControlType.Human);
				Singleton<GameManager>.Instance.GameMode.InstantiateHud(component5);
				((Component)this).gameObject.tag = "Player";
			}
		}
		else
		{
			componentInChildren6.SetControlType(RcVehicle.ControlType.Net);
			Object.DestroyImmediate((Object)(object)((Component)this).GetComponentInChildren<RcHumanController>());
			PlayerData playerData = new PlayerData(cColor: new Color(color.x, color.y, color.z, 1f), driverId: driverId, pCharacter: (ECharacter)characterIndex, pKart: (ECharacter)kartIndex, pCustom: customName, pHat: hatName, iNbStars: nbStars, sPseudo: isAi ? "" : nickname);
			playerData.PlayerOnlineId = playerOnlineId;
			((InGameGameMode)Singleton<GameManager>.Instance.GameMode).AddPlayerData(playerData);
		}
		RcSkidMarks[] componentsInChildren = ((Component)this).GetComponentsInChildren<RcSkidMarks>();
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			((Behaviour)componentsInChildren[j]).enabled = true;
		}
		Singleton<GameConfigurator>.Instance.RankingManager.InitPlayer(driverId, isAi);
		componentInChildren6.SetVehicleId(driverId);
		((Component)component5).GetComponentInChildren<KartBonusMgr>().Init();
	}

	public void AssignWheel(int _Index, KartBonesData kartBonesData, Transform _RootBone)
	{
		GameObject gameObject = ((Component)((Component)((Component)this).transform.Find("GraphicalWheels")).gameObject.transform.Find(m_sGraphicalWheel[_Index])).gameObject;
		GameObject gameObject2 = ((Component)((Component)((Component)this).transform.Find("PhysicalWheels")).gameObject.transform.Find(m_sPhysicalWheel[_Index])).gameObject;
		RcVehiclePhysic component = ((Component)((Component)this).transform.Find("Tunning")).gameObject.GetComponent<RcVehiclePhysic>();
		if (!((Object)(object)gameObject2 != (Object)null) || !((Object)(object)component != (Object)null))
		{
			return;
		}
		RcWheel component2 = gameObject2.GetComponent<RcWheel>();
		if (!((Object)(object)component2 != (Object)null))
		{
			return;
		}
		component.SetWheel(_Index, component2);
		component2.Collider = gameObject2.GetComponent<WheelCollider>();
		component2.Mesh = kartBonesData.KartWheelsBones[_Index];
		if ((Object)(object)gameObject != (Object)null)
		{
			RcSkidMarks component3 = gameObject.GetComponent<RcSkidMarks>();
			if ((Object)(object)component3 != (Object)null)
			{
				component3.SetPhysicWheel(component2);
				component3.SetGraphicalWheel(((Component)kartBonesData.KartWheelsBones[_Index]).gameObject);
			}
		}
	}
}
