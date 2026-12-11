using UnityEngine;
using UnityEngine.UI;

public static class ScrollRectExtensions
{
	public static int GetNewCenteredIndex(int selectedIndex, int centeredIndex, int windowSize)
	{
		if (selectedIndex > centeredIndex + windowSize)
		{
			centeredIndex += selectedIndex - (centeredIndex + windowSize);
		}
		else if (selectedIndex < centeredIndex - windowSize)
		{
			centeredIndex -= centeredIndex - windowSize - selectedIndex;
		}
		return centeredIndex;
	}

	public static Vector2 GetSnapToPositionToBringChildIntoView(this ScrollRect instance, Vector2 localPosition)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = Vector2.op_Implicit(((Transform)instance.viewport).localPosition);
		float num = (instance.horizontal ? (0f - (val.x + localPosition.x)) : 0f);
		float num2 = (instance.vertical ? (0f - (val.y + localPosition.y)) : 0f);
		return new Vector2(num, num2);
	}
}
