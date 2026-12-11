using System.Diagnostics;
using UnityEngine;

namespace Aube;

public static class Assertion
{
	public delegate string StringDelegate();

	private static string ASSERT_STRING = "ASSERTION! ";

	private static string ASSERT_PREFIX = ASSERT_STRING + " ";

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool condition, Object context = null)
	{
		if (!condition)
		{
			ProceedAssertion(ASSERT_STRING, context);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void CheckSlow(bool condition, Object context = null)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool condition, StringDelegate infoMethod, Object context = null)
	{
		if (!condition)
		{
			ProceedAssertion(ASSERT_PREFIX + infoMethod(), context);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void CheckSlow(bool condition, StringDelegate infoMethod, Object context = null)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void Check(bool condition, string info, Object context = null)
	{
		if (!condition)
		{
			ProceedAssertion(ASSERT_PREFIX + info, context);
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void CheckSlow(bool condition, string info, Object context = null)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void UnreachableCode(Object context = null)
	{
		ProceedAssertion(ASSERT_PREFIX + "unreachable code", context);
	}

	private static void ProceedAssertion(string info, Object context)
	{
		Log.Fatal(info, context);
	}
}
