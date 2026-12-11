using System.Runtime.Serialization;
using UnityEngine;

namespace Aube;

[ASurrogate(typeof(Vector3Surrogate), typeof(Vector3))]
public sealed class Vector3Surrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = (Vector3)obj;
		info.AddValue("x", val.x);
		info.AddValue("y", val.y);
		info.AddValue("z", val.z);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = (Vector3)obj;
		val.x = (float)info.GetValue("x", typeof(float));
		val.y = (float)info.GetValue("y", typeof(float));
		val.z = (float)info.GetValue("z", typeof(float));
		obj = val;
		return obj;
	}
}
