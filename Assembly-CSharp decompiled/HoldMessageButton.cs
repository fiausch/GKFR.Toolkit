using UnityEngine;

public class HoldMessageButton : MonoBehaviour
{
	public GameObject Target;

	private HUDControls m_pHudControls;

	public EInputAction Action;

	public UICamera CurrentCamera;

	private RaycastHit m_pRaycastHit;

	private bool _Input;

	public void Start()
	{
		m_pHudControls = Target.GetComponent<HUDControls>();
	}

	public void Update()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		UICamera.current = CurrentCamera;
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch val = touches[i];
			if ((Object)(object)CurrentCamera != (Object)null && UICamera.Raycast(Vector2.op_Implicit(val.position), out m_pRaycastHit) && (Object)(object)((Component)m_pRaycastHit.collider).gameObject == (Object)(object)((Component)this).gameObject)
			{
				_Input = true;
				m_pHudControls.OnAction(Action);
				break;
			}
		}
		if (Input.touches.Length == 0)
		{
			_Input = false;
		}
	}

	public void OnEnter()
	{
	}

	public bool HasInput()
	{
		return _Input;
	}
}
