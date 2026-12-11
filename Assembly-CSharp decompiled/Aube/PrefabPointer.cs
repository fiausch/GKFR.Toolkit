using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class PrefabPointer : ResourcePointerGeneric<GameObject>
{
	public GameObject Prefab => Resource;

	public PrefabPointer()
		: base((string)null, (string)null)
	{
	}
}
