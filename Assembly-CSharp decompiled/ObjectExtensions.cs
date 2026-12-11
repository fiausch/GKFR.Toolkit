public static class ObjectExtensions
{
	public static string SafeToString(this object reference)
	{
		if (reference == null)
		{
			return "null";
		}
		return reference.ToString();
	}
}
