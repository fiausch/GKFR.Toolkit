using System;
using System.Collections;
using Aube;
using Aube.Relays;
using Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineBrain))]
public class CameraBase : MonoBehaviour
{
	protected CamState[] CamStates = new CamState[10];

	[SerializeField]
	private ECamState m_StartState = ECamState.None;

	[SerializeField]
	private CinemachineVirtualCamera m_fadeToBlackCam;

	private CinemachineBrain m_brain;

	private ECamState m_PrevState;

	private Transform m_pTransform;

	private ECamState m_CurrentState = ECamState.None;

	private Relay<ECamState> m_transitionFinishedRelay = new Relay<ECamState>();

	private bool m_transitionFinished;

	public Driver Driver { get; set; }

	public ECamState CurrentState
	{
		get
		{
			return m_CurrentState;
		}
		protected set
		{
			if (value == m_CurrentState)
			{
				return;
			}
			if (m_CurrentState != ECamState.None)
			{
				GetCurrentStateClass().Exit();
			}
			m_PrevState = m_CurrentState;
			m_CurrentState = value;
			if (m_CurrentState > ECamState.None)
			{
				if (m_PrevState != ECamState.None)
				{
					GetCurrentStateClass().Enter(((Component)CamStates[(int)m_PrevState]).transform, CamStates[(int)m_PrevState].m_Target);
				}
				else
				{
					GetCurrentStateClass().Enter(((Component)this).transform, ((Component)Driver).transform);
				}
			}
		}
	}

	public ECamState PreviousState => m_PrevState;

	public void RegisterTransitionFinishedOnce(Action<ECamState> callback)
	{
		m_transitionFinishedRelay.AddOnce(callback);
	}

	public void Init(Driver driver)
	{
		Driver = driver;
		m_brain = ((Component)this).GetComponent<CinemachineBrain>();
		CamState[] components = ((Component)this).GetComponents<CamState>();
		foreach (CamState camState in components)
		{
			if ((Object)(object)CamStates[(int)camState.state] == (Object)null)
			{
				CamStates[(int)camState.state] = camState;
				CamStates[(int)camState.state].Init(((Component)Driver).transform);
			}
			else
			{
				Log.Error("Can't have 2 CamStates of the same " + ((Object)camState).name + " Class.");
			}
		}
		m_pTransform = ((Component)this).transform;
		m_PrevState = ECamState.None;
		CurrentState = m_StartState;
	}

	public void LateUpdate()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentState != ECamState.None)
		{
			ECamState currentState = CurrentState;
			ECamState eCamState = GetCurrentStateClass().Manage(Time.deltaTime);
			m_pTransform.position = ((Component)GetCurrentStateClass()).transform.position;
			m_pTransform.rotation = ((Component)GetCurrentStateClass()).transform.rotation;
			if (m_transitionFinished)
			{
				m_transitionFinished = false;
				m_transitionFinishedRelay.Dispatch(CurrentState);
			}
			if (CurrentState != eCamState)
			{
				m_transitionFinished = true;
			}
			if (currentState == CurrentState)
			{
				CurrentState = eCamState;
			}
		}
	}

	protected CamState GetCurrentStateClass()
	{
		return CamStates[(int)m_CurrentState];
	}

	public void SwitchCamera(ECamState _newCam, ECamState _transition)
	{
		if (_transition < ECamState.TransCut)
		{
			Log.Error(_transition.ToString() + " is not a transition.");
		}
		((CamStateTransition)CamStates[(int)_transition]).Setup((CurrentState != ECamState.None) ? GetCurrentStateClass() : null, CamStates[(int)_newCam], _bFreezeFrom: true);
		CurrentState = _transition;
	}

	public void SwitchCameraWithFade(ECamState newState)
	{
		((MonoBehaviour)this).StartCoroutine(SwitchCameraWithFadeCo(newState));
	}

	public void SetViewportSize(int cameraIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int nbLocalPlayers = Singleton<GameConfigurator>.Instance.NbLocalPlayers;
		Camera component = ((Component)this).GetComponent<Camera>();
		Rect rect = component.rect;
		rect.x = (float)(cameraIndex % 2) * 0.5f;
		rect.y = ((cameraIndex >= 2 || nbLocalPlayers <= 2) ? 0f : 0.5f);
		rect.width = ((nbLocalPlayers == 1) ? 1f : 0.5f);
		rect.height = ((nbLocalPlayers <= 2) ? 1f : 0.5f);
		component.rect = rect;
	}

	private IEnumerator SwitchCameraWithFadeCo(ECamState newState)
	{
		ICinemachineCamera activeVirtualCamera = m_brain.ActiveVirtualCamera;
		ICinemachineCamera camera = CamStates[(int)newState].Camera;
		if (activeVirtualCamera != null && camera != null)
		{
			Debug.LogWarning((object)("Switching from : " + CurrentState));
			yield return ((MonoBehaviour)this).StartCoroutine(FadeToCam(activeVirtualCamera, camera));
			CurrentState = newState;
			Debug.LogWarning((object)("End Switching to : " + newState));
		}
	}

	private IEnumerator FadeToCam(ICinemachineCamera currentCam, ICinemachineCamera newCam)
	{
		currentCam.Priority = 0;
		((CinemachineVirtualCameraBase)m_fadeToBlackCam).Priority = 10;
		while (m_brain.IsLive(currentCam, false))
		{
			yield return null;
		}
		newCam.Priority = 10;
		((CinemachineVirtualCameraBase)m_fadeToBlackCam).Priority = 0;
	}

	private IEnumerator FadeToCameraCo(ICinemachineCamera newCam)
	{
		ICinemachineCamera currentCam = m_brain.ActiveVirtualCamera;
		newCam.VirtualCameraGameObject.gameObject.SetActive(false);
		currentCam.Priority = 0;
		((CinemachineVirtualCameraBase)m_fadeToBlackCam).Priority = 10;
		while (m_brain.IsLive(currentCam, false))
		{
			yield return null;
		}
		((CinemachineVirtualCameraBase)m_fadeToBlackCam).Priority = 0;
		newCam.Priority = 10;
		newCam.VirtualCameraGameObject.gameObject.SetActive(true);
	}
}
