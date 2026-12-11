using System.Collections.Generic;
using Rewired.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.UI.ControlMapper;

public static class UISelectionUtility
{
	public static Selectable FindNextSelectable(Selectable selectable, Transform transform, List<Selectable> allSelectables, Vector3 direction)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = (RectTransform)(object)((transform is RectTransform) ? transform : null);
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		direction.Normalize();
		Vector2 val2 = Vector2.op_Implicit(direction);
		Vector2 val3 = Vector2.op_Implicit(UITools.GetPointOnRectEdge(val, val2));
		bool flag = val2 == Vector2.right * -1f || val2 == Vector2.right;
		float num = float.PositiveInfinity;
		float num2 = float.PositiveInfinity;
		Selectable val4 = null;
		Selectable val5 = null;
		Vector2 val6 = val3 + val2 * 999999f;
		float num3 = default;
		for (int i = 0; i < allSelectables.Count; i++)
		{
			Selectable val7 = allSelectables[i];
			if ((Object)(object)val7 == (Object)(object)selectable || (Object)(object)val7 == (Object)null)
			{
				continue;
			}
			Navigation navigation = val7.navigation;
			if ((int)navigation.mode == 0 || (!val7.IsInteractable() && !ReflectionTools.GetPrivateField<Selectable, bool>(val7, "m_GroupsAllowInteraction")))
			{
				continue;
			}
			Transform transform2 = ((Component)val7).transform;
			RectTransform val8 = (RectTransform)(object)((transform2 is RectTransform) ? transform2 : null);
			if ((Object)(object)val8 == (Object)null)
			{
				continue;
			}
			Rect val9 = UITools.InvertY(UITools.TransformRectTo((Transform)(object)val8, transform, val8.rect));
			if (MathTools.LineIntersectsRect(val3, val6, val9, ref num3))
			{
				if (flag)
				{
					num3 *= 0.25f;
				}
				if (num3 < num2)
				{
					num2 = num3;
					val5 = val7;
				}
			}
			Rect rect = val8.rect;
			Vector2 val10 = Vector2.op_Implicit(UnityTools.TransformPoint((Transform)(object)val8, transform, Vector2.op_Implicit(rect.center))) - val3;
			if (!(Mathf.Abs(Vector2.Angle(val2, val10)) > 75f))
			{
				float sqrMagnitude = val10.sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					val4 = val7;
				}
			}
		}
		if ((Object)(object)val5 != (Object)null && (Object)(object)val4 != (Object)null)
		{
			if (num2 > num)
			{
				return val4;
			}
			return val5;
		}
		return val5 ?? val4;
	}
}
