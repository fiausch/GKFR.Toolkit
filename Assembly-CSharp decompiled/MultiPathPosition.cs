public struct MultiPathPosition(PathPosition p, RcMultiPathSection s)
{
	public PathPosition pathPosition = p;

	public RcMultiPathSection section = s;

	public static MultiPathPosition NewUndefinedPosition => new MultiPathPosition(PathPosition.UNDEFINED_POSITION, null);

	public override string ToString()
	{
		return $"Position: {pathPosition}";
	}
}
