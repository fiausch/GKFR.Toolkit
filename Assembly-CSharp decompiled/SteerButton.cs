using UnityEngine;

public class SteerButton : MonoBehaviour
{
	public bool Left;

	private Rect m_pBounds;

	public void Start()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Collider component = ((Component)this).GetComponent<Collider>();
		BoxCollider val = (BoxCollider)(object)((component is BoxCollider) ? component : null);
		m_pBounds.center = Vector2.op_Implicit(val.center);
		m_pBounds.width = val.size.x;
		m_pBounds.height = val.size.y;
	}

	public void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch val = touches[i];
			if (m_pBounds.Contains(val.position))
			{
				if (Left)
				{
					Singleton<InputManager>.Instance.NullSafeAct(Singleton<InputManager>.Instance.SetAction, 0, EAction.Steer, -1f);
				}
				else
				{
					Singleton<InputManager>.Instance.NullSafeAct(Singleton<InputManager>.Instance.SetAction, 0, EAction.Steer, 1f);
				}
				break;
			}
		}
	}

	public void OnEnter()
	{
	}
}
