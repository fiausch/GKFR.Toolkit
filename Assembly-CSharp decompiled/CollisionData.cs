using UnityEngine;

public struct CollisionData
{
	public Rigidbody solid;

	public Rigidbody other;

	public Vector3 position;

	public Vector3 normal;

	public float depth;

	public int surface;

	public void Reset()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		solid = null;
		other = null;
		position = Vector3.zero;
		normal = Vector3.zero;
		depth = 0f;
		surface = 0;
	}
}
