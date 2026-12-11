using System;
using UnityEngine;

namespace Aube;

public class ThreadScriptableObject : ScriptableObject
{
	[NonSerialized]
	private string m_name = "";

	public string name => m_name;

	public static bool operator !=(ThreadScriptableObject a, ThreadScriptableObject b)
	{
		return (object)a != b;
	}

	public static bool operator ==(ThreadScriptableObject a, ThreadScriptableObject b)
	{
		return (object)a == b;
	}

	public override bool Equals(object other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		return ((Object)this).GetHashCode();
	}

	protected virtual void OnEnable()
	{
		m_name = ((Object)this).name;
	}

	protected virtual void OnValidate()
	{
		m_name = ((Object)this).name;
	}
}
