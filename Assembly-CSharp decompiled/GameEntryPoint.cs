using System;
using System.Collections;
using Aube;
using UnityEngine;

public class GameEntryPoint : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Camera used for Nintendo Switch")]
	private ResourcePointer m_followCam;

	[SerializeField]
	[Tooltip("Camera used for PS4, Xbox One and PC")]
	private ResourcePointer m_followCamHD;

	private Camera[] m_pAttachedCameras = new Camera[4];

	private bool m_cameraInit;

	private IEnumerator Start()
	{
		while (LoadingManager.IsLoadingScenes())
		{
			yield return null;
		}
		Singleton<GameManager>.Instance.LaunchGameMode();
		if (!GkNetMgr.Instance.CheckForDisconnectOrKickAfterLoading(isInMenu: false))
		{
			GkNetMgr.Instance.RegisterEventListener(OnNetworkEvent, register: true);
			CreateDrivers();
			yield return (object)new WaitForEndOfFrame();
			((MonoBehaviour)this).StartCoroutine(StartScene());
		}
	}

	private void OnNetworkEvent(GkNetMgr.Event evt)
	{
		if (evt == GkNetMgr.Event.CONNECTION_LOST || evt == GkNetMgr.Event.CONNECTION_SUCCEEDED)
		{
			GkNetMgr.Instance.HandleDisconnectOrKick(evt, isInMenu: false);
		}
	}

	private void OnDestroy()
	{
		Screen.sleepTimeout = -2;
		if (Singleton<BonusMgr>.IsInstanced)
		{
			Singleton<BonusMgr>.Instance.Reset();
		}
		GkNetMgr.Instance?.RegisterEventListener(OnNetworkEvent, register: false);
		GkNetMgr.Instance?.CleanupAtRaceExit();
	}

	private IEnumerator StartScene()
	{
		yield return (object)new WaitUntil((Func<bool>)(() => m_cameraInit));
		((Component)(Singleton<GameManager>.Instance.GameMode as InGameGameMode).Race).gameObject.SetActive(false);
		Singleton<GameManager>.Instance.GameMode.SetGameState(E_GameState.TrackPresentation);
	}

	private void CreateDrivers()
	{
		RcPortalTrigger[] array = Object.FindObjectsOfType<RcPortalTrigger>();
		for (int i = 0; i < array.Length; i++)
		{
			((Behaviour)array[i]).enabled = false;
		}
		Singleton<GameManager>.Instance.GameMode.CreatePlayers();
		InstantiateCameras();
	}

	private void InstantiateCameras()
	{
		ResourcePointer followCamHD = m_followCamHD;
		switch (Singleton<GameConfigurator>.Instance.NbLocalPlayers)
		{
		case 1:
			followCamHD.LoadAsync(OnCameraResourceLoadedSolo);
			break;
		case 2:
		case 3:
		case 4:
			followCamHD.LoadAsync(OnCameraResourceLoadedSplit);
			break;
		}
	}

	private void OnCameraResourceLoadedSolo(ResourcePointer resource)
	{
		Object resource2 = resource.Resource;
		GameObject cameraGO = Object.Instantiate<GameObject>((GameObject)(object)((resource2 is GameObject) ? resource2 : null));
		GenericCamInit(0, cameraGO);
	}

	private void OnCameraResourceLoadedSplit(ResourcePointer resource)
	{
		for (int i = 0; i < Singleton<GameConfigurator>.Instance.NbLocalPlayers; i++)
		{
			Object resource2 = resource.Resource;
			GameObject val = Object.Instantiate<GameObject>((GameObject)(object)((resource2 is GameObject) ? resource2 : null));
			Camera component = val.GetComponent<Camera>();
			AudioListener component2 = val.GetComponent<AudioListener>();
			if ((Object)(object)component2 != (Object)null && i != 0)
			{
				((Behaviour)component2).enabled = false;
			}
			val.SetActive(i == 0);
			int num = LayerMask.NameToLayer("Player" + (i + 1));
			val.SetLayerInHierarchy(num);
			component.cullingMask |= 1 << num;
			GenericCamInit(i, val);
		}
	}

	private void GenericCamInit(int camIndex, GameObject cameraGO)
	{
		Driver localHumanDriver = Singleton<GameManager>.Instance.GameMode.GetLocalHumanDriver(camIndex);
		cameraGO.GetComponent<CameraBase>().Init(localHumanDriver);
		m_pAttachedCameras[camIndex] = cameraGO.GetComponent<Camera>();
		((Component)localHumanDriver).GetComponentInChildren<RcHumanController>().SetInputIndex(camIndex);
		Kart kart = localHumanDriver.Kart;
		kart.AttachedCamera = m_pAttachedCameras[camIndex];
		kart.CameraShaker = ((Component)kart.AttachedCamera).GetComponent<CameraShaker>();
		m_cameraInit = true;
	}

	private void OnLoadSoundsSettings(ResourcePointer resource)
	{
		Object val = Object.Instantiate(resource.Resource);
		GameObject val2 = (GameObject)(object)((val is GameObject) ? val : null);
		if (Object.op_Implicit((Object)(object)val2))
		{
			Object.DontDestroyOnLoad((Object)(object)val2);
			SoundManager component = val2.GetComponent<SoundManager>();
			Singleton<GameManager>.Instance.SoundManager = component;
		}
	}

	private void UselessMethodToPreventWarning()
	{
		Debug.Log((object)m_followCam.ToString());
		Debug.Log((object)m_followCamHD.ToString());
	}
}
