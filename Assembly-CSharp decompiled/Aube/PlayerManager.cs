using System.Collections;
using UnityEngine;

namespace Aube;

public class PlayerManager : Singleton<PlayerManager>
{
	private AList<PlayerHandle> m_players = new AList<PlayerHandle>();

	public IReadList<PlayerHandle> List => m_players;

	public IEnumerator GetEnumerator()
	{
		return m_players.GetEnumerator();
	}

	public T GetPlayer<T>(BasePlayerHandle.PlayerId ident) where T : PlayerHandle
	{
		T result = null;
		for (int i = 0; i < m_players.Count; i++)
		{
			if (m_players[i].Ident == ident)
			{
				return m_players[i] as T;
			}
		}
		return result;
	}

	public void RegisterPlayer(PlayerHandle player, bool register)
	{
		if (register)
		{
			if (GetPlayer<PlayerHandle>(player.Ident) == null)
			{
				m_players.Add(player);
			}
			else
			{
				Log.Warning($"{typeof(PlayerManager).Name}: {player.Ident.ToString()} already registered");
			}
		}
		else
		{
			m_players.Remove(player);
		}
	}

	public void SetEnabled(bool value, object owner)
	{
		foreach (PlayerHandle player in m_players)
		{
			player.SetEnabled(value, owner);
		}
	}

	protected void Update()
	{
		foreach (PlayerHandle player in m_players)
		{
			BasePlayerHandle.FriendProxy.Update(player, Time.deltaTime);
		}
	}
}
