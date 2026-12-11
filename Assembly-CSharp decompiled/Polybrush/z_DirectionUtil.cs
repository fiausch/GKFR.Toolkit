using UnityEngine;

namespace Polybrush;

public static class z_DirectionUtil
{
	public static Vector3 ToVector3(this z_Direction dir)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return dir switch
		{
			z_Direction.Up => Vector3.up, 
			z_Direction.Right => Vector3.right, 
			z_Direction.Forward => Vector3.forward, 
			_ => Vector3.zero, 
		};
	}
}
