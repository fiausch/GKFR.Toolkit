using System;

namespace Aube;

[Serializable]
public class GameModeRef : ResourcePointerGeneric<GameMode>
{
	public GameModeRef()
		: base((string)null, (string)null)
	{
	}
}
