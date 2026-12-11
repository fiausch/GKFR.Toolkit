using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class ResourcePointerGeneric<T> : ResourcePointer where T : Object
{
	public new T Resource
	{
		get
		{
			Object resource = base.Resource;
			return (T)(object)((resource is T) ? resource : null);
		}
	}

	public override Type ResourceType => typeof(T);

	public ResourcePointerGeneric(ResourcePointer other)
		: base(other)
	{
	}

	public ResourcePointerGeneric(string bundle = null, string path = null)
		: base(bundle, path)
	{
	}
}
