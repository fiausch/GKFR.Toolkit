using System;

namespace Polybrush;

[Flags]
public enum z_MeshChannel
{
	Null = 0,
	Position = 0,
	Normal = 1,
	Color = 2,
	Tangent = 4,
	UV0 = 8,
	UV2 = 0x10,
	UV3 = 0x20,
	UV4 = 0x40,
	All = 0xFF
}
