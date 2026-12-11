using System.Runtime.Serialization;
using UnityEngine;

namespace Aube;

[ASurrogate(typeof(Vector2Surrogate), typeof(Vector2))]
public sealed class Vector2Surrogate : ISerializationSurrogate
{
	public void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = (Vector2)obj;
		info.AddValue("x", val.x);
		info.AddValue("y", val.y);
	}

	public object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = (Vector2)obj;
		val.x = (float)info.GetValue("x", typeof(float));
		val.y = (float)info.GetValue("y", typeof(float));
		obj = val;
		return obj;
	}
}
