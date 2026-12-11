using System.Runtime.Serialization;
using UnityEngine;

namespace Aube;

[ASurrogate(typeof(Color32Surrogate), typeof(Color32))]
public sealed class Color32Surrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Color32 val = (Color32)obj;
		info.AddValue("r", val.r);
		info.AddValue("g", val.g);
		info.AddValue("b", val.b);
		info.AddValue("a", val.a);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Color32 val = (Color32)obj;
		val.r = (byte)info.GetValue("r", typeof(byte));
		val.g = (byte)info.GetValue("g", typeof(byte));
		val.b = (byte)info.GetValue("b", typeof(byte));
		val.a = (byte)info.GetValue("a", typeof(byte));
		obj = val;
		return obj;
	}
}
