using System;
using UnityEngine;

namespace Aube;

public class PickableComponentAttribute : PropertyAttribute
{
	public bool AllowSceneObjects { get; private set; }

	public Type TargetType { get; private set; }

	public PickableComponentAttribute(bool allowSceneObjects, Type targetType = null)
	{
		AllowSceneObjects = allowSceneObjects;
		TargetType = targetType;
	}
}
