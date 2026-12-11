public struct PathPosition(int i, float r, float s)
{
	public int index = i;

	public float ratio = r;

	public float sqrDist = s;

	public static PathPosition UNDEFINED_POSITION => new PathPosition(-1, 0f, float.MaxValue);

	public override string ToString()
	{
		return $"Index: {index}, Ratio: {ratio}, SqrDist: {sqrDist}";
	}
}
