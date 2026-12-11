using System;

namespace Aube;

public abstract class BasePlayerHandle
{
	public class FriendProxy
	{
		public static void Update(PlayerHandle player, float deltaTime)
		{
			player.Update(deltaTime);
		}
	}

	public class PlayerId
	{
		public int Value { get; private set; }

		public PlayerId(int value = 0)
		{
			Value = value;
		}

		public static bool operator !=(PlayerId first, PlayerId second)
		{
			return !(first == second);
		}

		public static bool operator ==(PlayerId first, PlayerId second)
		{
			return first.Value == second.Value;
		}

		public override bool Equals(object obj)
		{
			if (obj == null || GetType() != obj.GetType())
			{
				return false;
			}
			return this == obj as PlayerId;
		}

		public override int GetHashCode()
		{
			return Value.GetHashCode();
		}

		public override string ToString()
		{
			return $"[PlayerId: Value={Value}]";
		}
	}

	public enum UserAccountErrorType
	{
		None = 0,
		RequireSystemUpdate = 1,
		RequirePatch = 2,
		AccountTypeFailure = 4,
		AgeRestriction = 8,
		UserNotFound = 16,
		UserNotLoggedIn = 32,
		ChatRestriction = 64,
		UGCRestriction = 128,
		OnlinePlayRestricted = UGCRestriction,
		GenericFailure = 512
	}

	public enum UserPrivileges
	{
		None = 0,
		CanUseOnlineFeature = 1,
		HasOnlineMembership = 2,
		ChatRestriction = 4,
		UGCRestriction = 8
	}

	protected string m_nickName = "";

	public PlayerId Ident { get; private set; }

	public string Nickname => m_nickName;

	public BasePlayerHandle(PlayerId ident)
	{
		Ident = ident;
	}

	public abstract string GetOnlineId();

	public abstract void SetEnabled(bool value, object owner);

	public abstract void Init();

	public abstract void CheckUserPrivileges(Action<UserAccountErrorType> userPrivilegeCallback, UserPrivileges PrivilegesTocheck);

	protected abstract void Update(float deltaTime);
}
