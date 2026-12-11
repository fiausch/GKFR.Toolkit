using System.Collections.Generic;
using Photon.Pun;

public class PhotonPun2ViewIdPool
{
	private struct ViewIdTime(int viewId, float releaseTime)
	{
		public int ViewId { get; set; } = viewId;

		public float ReleaseTime { get; set; } = releaseTime;
	}

	private const float DELAY_BEFORE_REUSE = 10f;

	private List<ViewIdTime> m_pool = new List<ViewIdTime>();

	public int AcquireViewId()
	{
		return PhotonNetwork.AllocateViewID(false);
	}

	public void ReleaseViewId(int viewId)
	{
	}

	public void Clear()
	{
	}
}
