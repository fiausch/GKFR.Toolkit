using System.Runtime.Serialization;
using UnityEngine;

namespace Aube;

[ASurrogate(typeof(ColorSurrogate), typeof(Color))]
internal sealed class ColorSurrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Color val = (Color)obj;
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
		Color val = (Color)obj;
		val.r = (float)info.GetValue("r", typeof(float));
		val.g = (float)info.GetValue("g", typeof(float));
		val.b = (float)info.GetValue("b", typeof(float));
		val.a = (float)info.GetValue("a", typeof(float));
		obj = val;
		return obj;
	}
}
