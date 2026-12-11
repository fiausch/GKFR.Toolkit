using System.Runtime.Serialization;
using UnityEngine;

namespace Aube;

[ASurrogate(typeof(QuaternionSurrogate), typeof(Quaternion))]
internal sealed class QuaternionSurrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Quaternion val = (Quaternion)obj;
		info.AddValue("x", val.x);
		info.AddValue("y", val.y);
		info.AddValue("z", val.z);
		info.AddValue("w", val.w);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Quaternion val = (Quaternion)obj;
		val.x = (float)info.GetValue("x", typeof(float));
		val.y = (float)info.GetValue("y", typeof(float));
		val.z = (float)info.GetValue("z", typeof(float));
		val.w = (float)info.GetValue("w", typeof(float));
		obj = val;
		return obj;
	}
}
