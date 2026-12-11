using UnityEngine;

namespace Aube;

public static class GizmosUtility
{
	private static Color ms_color;

	public static void SetColor(Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		ms_color = Gizmos.color;
		Gizmos.color = color;
	}

	public static void RestoreColor()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = ms_color;
	}

	public static void DrawSphere(Vector3 center, float radius, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SetColor(color);
		Gizmos.DrawSphere(center, radius);
		RestoreColor();
	}

	public static void DrawLine(Vector3 center, Vector3 target, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetColor(color);
		Gizmos.DrawLine(center, target);
		RestoreColor();
	}

	public static void DrawCube(Vector3 center, Vector3 size, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetColor(color);
		Gizmos.DrawCube(center, size);
		RestoreColor();
	}

	public static void DrawWireCube(Vector3 center, Vector3 size, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetColor(color);
		Gizmos.DrawWireCube(center, size);
		RestoreColor();
	}
}
