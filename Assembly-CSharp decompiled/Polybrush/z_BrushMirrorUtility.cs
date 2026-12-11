using UnityEngine;

namespace Polybrush;

public static class z_BrushMirrorUtility
{
	public static Vector3 ToVector3(this z_BrushMirror mirror)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 one = Vector3.one;
		if ((mirror & z_BrushMirror.X) != 0)
		{
			one.x = -1f;
		}
		if ((mirror & z_BrushMirror.Y) != 0)
		{
			one.y = -1f;
		}
		if ((mirror & z_BrushMirror.Z) != 0)
		{
			one.z = -1f;
		}
		return one;
	}
}
