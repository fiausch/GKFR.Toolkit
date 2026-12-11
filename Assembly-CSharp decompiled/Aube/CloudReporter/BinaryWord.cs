using System.Runtime.InteropServices;

namespace Aube.CloudReporter;

[StructLayout(LayoutKind.Explicit)]
public struct BinaryWord(int i32)
{
	[FieldOffset(0)]
	public float m_float = 0f;

	[FieldOffset(0)]
	public int m_int32 = i32;
}
