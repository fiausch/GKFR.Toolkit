using System.Collections.Generic;
using UnityEngine;

public class DrivingCarac : IconCarac
{
	public ECharacter Owner;

	public float Acceleration;

	public float Speed;

	public float Maniability;

	public float Bonus;

	public DrivingCaracteristics BonusCaracteristic;

	public int NbSlots;

	public virtual void Start()
	{
	}

	public float GetCarac(DrivingCaracteristics _Carac)
	{
		return _Carac switch
		{
			DrivingCaracteristics.ACCELERATION => Acceleration, 
			DrivingCaracteristics.SPEED => Speed, 
			DrivingCaracteristics.MANIABILITY => Maniability, 
			_ => 0f, 
		};
	}

	protected List<Renderer> InitOtherRenderers()
	{
		int siblingIndex = ((Component)CaracRenderer).transform.GetSiblingIndex();
		Transform parent = ((Component)CaracRenderer).transform.parent;
		int childCount = parent.childCount;
		List<Renderer> list = new List<Renderer>();
		for (int i = 0; i < childCount; i++)
		{
			if (i != siblingIndex && ((Component)parent.GetChild(i)).gameObject.activeSelf)
			{
				list.Add(((Component)parent.GetChild(i)).GetComponent<Renderer>());
			}
		}
		return list;
	}
}
