using System;
using Steamworks;

namespace Aube;

public class FriendManagerSteam : FriendManager
{
	public override void InitFriendList(BasePlayerHandle.PlayerId playerId, Action<bool> callback = null)
	{
		base.InitFriendList(playerId, callback);
	}

	protected override void PlatformUpdateFriendList(Action<bool> callback)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int friendCount = SteamFriends.GetFriendCount((EFriendFlags)4);
		for (int i = 0; i < friendCount; i++)
		{
			CSteamID friendByIndex = SteamFriends.GetFriendByIndex(i, (EFriendFlags)4);
			FriendInfo item = new FriendInfo
			{
				Id = ((object)friendByIndex/*cast due to constrained. prefix*/).ToString(),
				NickName = SteamFriends.GetFriendPersonaName(friendByIndex)
			};
			m_friendInfosList.Add(item);
		}
		callback(obj: true);
	}
}
