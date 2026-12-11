using System;
using UnityEngine;

[Serializable]
public class Template
{
	public ECharacter Character = ECharacter.NONE;

	public Vector3 Position = Vector3.zero;

	public Vector3 Scale = Vector3.zero;

	public Template(ECharacter pCharacter)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Character = pCharacter;
	}
}
