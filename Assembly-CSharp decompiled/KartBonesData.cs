using UnityEngine;

public class KartBonesData : MonoBehaviour
{
	public Transform Root;

	public Transform Body;

	public Transform[] KartWheelsBones = new Transform[4];

	public Transform[] PlayerWheels = new Transform[4];

	public Transform[] WheelsColliders = new Transform[4];

	public Transform[] WheelsVisual = new Transform[4];
}
