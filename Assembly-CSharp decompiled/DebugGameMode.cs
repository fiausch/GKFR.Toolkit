using UnityEngine;

public class DebugGameMode : GameMode
{
	private bool PlaceVehicles;

	private Transform StartPosition;

	public override void Awake()
	{
		base.Awake();
		StartPosition = null;
		PlaceVehicles = false;
	}

	public override void CreatePlayers()
	{
		if (!DebugMgr.Instance.dbgData.RandomPlayer)
		{
			DebugMgr.Instance.LoadDefaultPlayer(0, this);
			return;
		}
		PlayerConfig playerConfig = Singleton<GameConfigurator>.Instance.GetPlayerConfig();
		ECharacter character = playerConfig.Character;
		ECharacter kart = playerConfig.Kart;
		GameObject hatObject = PlayerGameEntities.GetHatObject(((Object)playerConfig.m_oHat).name);
		GameObject kartCustomObject = PlayerGameEntities.GetKartCustomObject(((Object)playerConfig.m_oKartCustom).name);
		CreatePlayer(character, kart, ((Object)kartCustomObject).name, ((Object)hatObject).name, 0, 0, 0, lockk: false, isAI: false, E_AILevel.AVERAGE);
	}

	public void FixedUpdate()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (PlaceVehicles)
		{
			Driver localHumanDriver = GetLocalHumanDriver(0);
			((RcKinematicPhysic)localHumanDriver.Kart.GetVehiclePhysic()).Teleport(StartPosition.position, StartPosition.rotation);
			localHumanDriver.Kart.Enable(enable: true);
			PlaceVehicles = false;
			m_bReadyToStart = true;
			RcPortalTrigger[] array = Object.FindObjectsOfType<RcPortalTrigger>();
			for (int i = 0; i < array.Length; i++)
			{
				((Behaviour)array[i]).enabled = true;
			}
		}
	}

	public override void StartScene()
	{
		ComputePlayerAdvantages();
		GameObject val = GameObject.Find("Start");
		if ((Object)(object)val != (Object)null)
		{
			StartPosition = val.transform.GetChild(0);
			PlaceVehicles = true;
		}
	}
}
