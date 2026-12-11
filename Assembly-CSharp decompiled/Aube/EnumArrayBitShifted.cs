using System;

namespace Aube;

public class EnumArrayBitShifted<ENUM, CLASS> : EnumArray<ENUM, CLASS> where ENUM : struct, IConvertible
{
	protected override int ConvertEnumToIndex(ENUM a_enum)
	{
		return (int)System.Math.Log(base.ConvertEnumToIndex(a_enum), 2.0);
	}
}
