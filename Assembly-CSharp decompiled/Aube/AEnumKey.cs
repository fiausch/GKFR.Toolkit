using System;

namespace Aube;

[Serializable]
public abstract class AEnumKey : AEnum
{
	public AEnumKey(int value)
		: base(value)
	{
	}

	protected override Mode GetMode()
	{
		return Mode.UNIQUE;
	}
}
