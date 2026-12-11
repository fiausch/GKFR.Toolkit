using UnityEngine;

public class RcNetworkController : RcController
{
	public struct Packet
	{
		public double time;

		public Vector3 pos;

		public Vector3 vel;

		public Quaternion quat;

		public Vector3 omega;

		public float leftRightFactor;

		public float FwdBkdFactor;

		public float engineVel;

		public float drift;
	}

	public double m_dInterpBkTime;

	public double m_dMaxExtrap;

	protected int m_iTimestampCount;

	protected Packet[] m_BufferedState = new Packet[20];

	protected RcVehiclePhysic m_pPhysic;

	public RcNetworkController()
	{
		m_dInterpBkTime = 0.12;
		m_dMaxExtrap = 0.55;
		m_iTimestampCount = -1;
		m_pPhysic = null;
	}

	public override void Awake()
	{
		m_pVehicle = ((Component)this).GetComponentInChildren<RcVehicle>();
		m_pPhysic = ((Component)this).GetComponentInChildren<RcVehiclePhysic>();
	}

	public void FixedUpdate()
	{
	}
}
