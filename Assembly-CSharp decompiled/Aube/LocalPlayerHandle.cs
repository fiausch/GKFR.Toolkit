using System;

namespace Aube;

public class LocalPlayerHandle<INPUT_ENUM> : PlayerHandle where INPUT_ENUM : struct, IConvertible
{
	public PlayerInputs<INPUT_ENUM> Inputs { get; private set; }

	public LocalPlayerHandle(PlayerId ident, PlayerInput.IExternalInput externalInput = null)
		: base(ident)
	{
		Inputs = new PlayerInputs<INPUT_ENUM>((Ident.Value != 0) ? Ident.ToString() : "", externalInput);
	}

	public override void SetEnabled(bool value, object owner)
	{
		Inputs.SetEnabled(value, owner);
	}

	protected override void Update(float deltaTime)
	{
		PlayerInputs<INPUT_ENUM>.FriendProxy.Update(Inputs, deltaTime);
	}
}
