using System.Collections.Generic;
using Aube;
using Photon.Pun;
using UnityEngine;

public class GkNetView : MonoBehaviour
{
	private struct ViewTime
	{
		public GkNetView m_view;

		public float m_releaseTime;
	}

	private const float DELAY_BEFORE_REUSE = 10f;

	private int m_viewId;

	private IGkNetRpc[] m_monoBehaviours;

	private static Dictionary<int, ViewTime> s_views = new Dictionary<int, ViewTime>();

	public int ViewId
	{
		get
		{
			return m_viewId;
		}
		set
		{
			if (m_viewId != 0 && s_views.TryGetValue(m_viewId, out var value2))
			{
				value2.m_releaseTime = Time.time + 10f;
				s_views.Remove(m_viewId);
				s_views.Add(m_viewId, value2);
			}
			m_viewId = value;
			if (m_viewId == 0)
			{
				return;
			}
			if (s_views.TryGetValue(m_viewId, out var value3))
			{
				if ((Object)(object)value3.m_view == (Object)null)
				{
					s_views.Remove(m_viewId);
				}
				else
				{
					if (value3.m_releaseTime == 0f)
					{
						Log.Error($"View ID {m_viewId} is already in use for gameobject {GetView(m_viewId)}! Replacing...");
					}
					s_views.Remove(m_viewId);
				}
			}
			s_views.Add(m_viewId, new ViewTime
			{
				m_view = this,
				m_releaseTime = 0f
			});
		}
	}

	public bool IsMine { get; set; }

	public int OwnerDriverId { get; set; }

	public int ViewIdPrefix => (m_viewId - 1) / PhotonNetwork.MAX_VIEW_IDS;

	public void AllocateViewId(int thousands)
	{
		ViewId = FindFreeViewId(thousands);
	}

	public static int PreAllocateViewId(int thousands)
	{
		int num = FindFreeViewId(thousands);
		s_views.Add(num, new ViewTime
		{
			m_releaseTime = 0f,
			m_view = null
		});
		return num;
	}

	public void UsePhotonViewId()
	{
		PhotonView component = ((Component)this).GetComponent<PhotonView>();
		if ((Object)(object)component == (Object)null)
		{
			Log.Error("GameObject " + ((Object)((Component)this).gameObject).name + " doesn't have a PhotonView!", LogTag.NetViewId);
			return;
		}
		if (component.ViewID == 0)
		{
			Log.Error("GameObject " + ((Object)((Component)this).gameObject).name + " has a PhotonView with a ViewId == 0...", LogTag.NetViewId);
		}
		if (component.ViewID >= PhotonNetwork.MAX_VIEW_IDS)
		{
			Log.Error("GameObject " + ((Object)((Component)this).gameObject).name + " doesn't seem to have a scene Photon ViewId...", LogTag.NetViewId);
		}
		ViewId = component.ViewID;
		IsMine = GkNetMgr.Instance.IsMasterClient;
	}

	public static GkNetView GetView(int viewId)
	{
		if (s_views.TryGetValue(viewId, out var value) && value.m_releaseTime == 0f)
		{
			return value.m_view;
		}
		return null;
	}

	public void OnRpc(byte rpcId, object[] p)
	{
		if (m_monoBehaviours == null)
		{
			RefreshComponentsCache();
		}
		bool flag = false;
		bool flag2 = false;
		do
		{
			bool flag3 = false;
			flag = false;
			IGkNetRpc[] monoBehaviours = m_monoBehaviours;
			foreach (IGkNetRpc gkNetRpc in monoBehaviours)
			{
				MonoBehaviour val = (MonoBehaviour)((gkNetRpc is MonoBehaviour) ? gkNetRpc : null);
				if ((Object)(object)val == (Object)null && !flag2)
				{
					flag = true;
					break;
				}
				if (((Behaviour)val).isActiveAndEnabled && gkNetRpc.OnRpc(rpcId, p))
				{
					flag3 = true;
				}
			}
			if (!flag && !flag3 && !flag2)
			{
				flag = true;
			}
			if (flag)
			{
				RefreshComponentsCache();
				flag2 = true;
			}
		}
		while (flag);
	}

	public void RefreshComponentsCache()
	{
		m_monoBehaviours = ((Component)this).GetComponentsInChildren<IGkNetRpc>(true);
	}

	public static void ResetAllViewIds()
	{
		List<GkNetView> list = new List<GkNetView>(s_views.Count);
		foreach (ViewTime value in s_views.Values)
		{
			list.Add(value.m_view);
		}
		foreach (GkNetView item in list)
		{
			if ((Object)(object)item != (Object)null)
			{
				item.ViewId = 0;
			}
		}
		s_views.Clear();
	}

	private void OnDestroy()
	{
		ViewId = 0;
	}

	private static int FindFreeViewId(int thousands)
	{
		int i;
		ViewTime value;
		for (i = 1 + thousands * PhotonNetwork.MAX_VIEW_IDS; s_views.TryGetValue(i, out value); i++)
		{
			if (value.m_releaseTime != 0f && Time.time >= value.m_releaseTime)
			{
				s_views.Remove(i);
				break;
			}
		}
		return i;
	}
}
