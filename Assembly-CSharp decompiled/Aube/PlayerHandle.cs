using System;
using Steamworks;

namespace Aube;

public class PlayerHandle : BasePlayerHandle
{
	private CSteamID m_userId;

	public CSteamID UserId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_userId;
		}
	}

	public PlayerHandle(PlayerId ident)
		: base(ident)
	{
	}

	public void SetNickName(string nickName)
	{
		m_nickName = nickName;
	}

	public override void CheckUserPrivileges(Action<UserAccountErrorType> userPrivilegeCallback, UserPrivileges PrivilegesTocheck)
	{
		userPrivilegeCallback(UserAccountErrorType.None);
	}

	public override void Init()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		m_nickName = SteamFriends.GetPersonaName();
		m_userId = SteamUser.GetSteamID();
	}

	public override void SetEnabled(bool value, object owner)
	{
	}

	protected override void Update(float deltaTime)
	{
	}

	public override string GetOnlineId()
	{
		return ((object)m_userId/*cast due to constrained. prefix*/).ToString();
	}
}
