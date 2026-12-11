using UnityEngine;

public class CamStateTransMagic : CamStateTransition
{
	[HideInInspector]
	public float TranslationDistance;

	[HideInInspector]
	public Vector3 TranslationDirection = Vector3.zero;

	[HideInInspector]
	public float Step;

	public float TranslationTime = 2f;

	public override ECamState state => ECamState.TransMagic;

	protected override bool Merge(float dt)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (TranslationDistance > 0f)
		{
			TranslationDistance -= Step * dt;
			if (TranslationDistance < 0f)
			{
				TranslationDistance = 0f;
			}
		}
		else if (TranslationDistance < 0f)
		{
			TranslationDistance += Step * dt;
			if (TranslationDistance > 0f)
			{
				TranslationDistance = 0f;
			}
		}
		((Component)this).transform.position = ((Component)m_ToState).transform.position;
		if (TranslationDistance != 0f)
		{
			Transform transform = ((Component)this).transform;
			transform.position += TranslationDistance * TranslationDirection;
		}
		if (TranslationDistance >= 0f)
		{
			((Component)this).transform.LookAt(m_Target);
		}
		return TranslationDistance == 0f;
	}

	public CamStateTransMagic()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
