using System;
using System.Collections.Generic;
using Aube.Relays;
using UnityEngine;

namespace Aube;

public abstract class FriendManager : Singleton<FriendManager>
{
	public struct FriendInfo
	{
		public string NickName { get; set; }

		public string Id { get; set; }
	}

	protected List<FriendInfo> m_friendInfosList = new List<FriendInfo>();

	protected PlayerHandle m_playerHandle;

	protected Coroutine m_friendListUpdateCoroutine;

	protected float m_timeBetweenCall;

	private bool m_isUpdatingFriendList;

	private Relay<bool> m_friendListUpdatedRelay = new Relay<bool>();

	private string[] m_friendsIdList;

	private string[] m_friendsNicknameList;

	private float m_timeLastUpdate;

	public bool HasError { get; set; }

	public List<FriendInfo> FriendList => m_friendInfosList;

	public virtual void InitFriendList(BasePlayerHandle.PlayerId playerId, Action<bool> callback = null)
	{
		if (m_isUpdatingFriendList && m_playerHandle != null && m_playerHandle.Ident != playerId)
		{
			AbortFriendListUpdate();
		}
		m_playerHandle = Singleton<PlayerManager>.Instance.GetPlayer<PlayerHandle>(playerId);
		UpdateFriendList(callback);
	}

	public void UpdateFriendList(Action<bool> callback = null)
	{
		if (m_timeLastUpdate == 0f || Time.time - m_timeLastUpdate >= m_timeBetweenCall)
		{
			m_timeLastUpdate = Time.time;
			if (callback != null)
			{
				m_friendListUpdatedRelay.AddOnce(callback);
			}
			if (!m_isUpdatingFriendList)
			{
				m_isUpdatingFriendList = true;
				m_friendInfosList.Clear();
				PlatformUpdateFriendList(OnFriendListUpdated);
			}
		}
		else
		{
			callback(obj: true);
		}
	}

	public string[] GetFriendsIDList()
	{
		return m_friendsIdList;
	}

	public string[] GetFriendsNicknameList()
	{
		return m_friendsNicknameList;
	}

	public string GetNicknameFromId(string id)
	{
		if (m_friendInfosList != null)
		{
			foreach (FriendInfo friendInfos in m_friendInfosList)
			{
				if (friendInfos.Id == id)
				{
					return friendInfos.NickName;
				}
			}
		}
		return null;
	}

	public string GetIdFromNickname(string nickname)
	{
		if (m_friendInfosList != null)
		{
			foreach (FriendInfo friendInfos in m_friendInfosList)
			{
				if (friendInfos.NickName == nickname)
				{
					return friendInfos.Id;
				}
			}
		}
		return null;
	}

	protected virtual void PlatformUpdateFriendList(Action<bool> callback)
	{
		Log.Error("This FriendManager doesn't have a PlatformUpdateFriendList implementation.");
		callback(obj: false);
	}

	private void OnFriendListUpdated(bool success)
	{
		if (success)
		{
			GenerateFriendsLists();
		}
		else
		{
			m_friendsIdList = null;
			m_friendsNicknameList = null;
		}
		m_isUpdatingFriendList = false;
		m_friendListUpdateCoroutine = null;
		m_friendListUpdatedRelay.Dispatch(success);
	}

	private void GenerateFriendsLists()
	{
		if (m_friendsIdList == null || m_friendsIdList.Length != m_friendInfosList.Count)
		{
			m_friendsIdList = new string[m_friendInfosList.Count];
			m_friendsNicknameList = new string[m_friendInfosList.Count];
		}
		for (int i = 0; i < m_friendsIdList.Length; i++)
		{
			m_friendsIdList[i] = m_friendInfosList[i].Id;
		}
		for (int j = 0; j < m_friendsNicknameList.Length; j++)
		{
			m_friendsNicknameList[j] = m_friendInfosList[j].NickName;
		}
	}

	private void AbortFriendListUpdate()
	{
		if (m_friendListUpdateCoroutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(m_friendListUpdateCoroutine);
			m_friendListUpdateCoroutine = null;
		}
		m_timeLastUpdate = 0f;
		m_isUpdatingFriendList = false;
	}
}
