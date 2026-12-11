using UnityEngine;

[ExecuteInEditMode]
public class Decal : MonoBehaviour
{
	public enum Kind
	{
		DiffuseOnly,
		NormalsOnly,
		Both
	}

	public Kind m_Kind;

	public Material m_Material;

	public void OnEnable()
	{
		DeferredDecalSystem.instance.AddDecal(this);
	}

	public void Start()
	{
		DeferredDecalSystem.instance.AddDecal(this);
	}

	public void OnDisable()
	{
		DeferredDecalSystem.instance.RemoveDecal(this);
	}

	private void DrawGizmo(bool selected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		Color color = new Color(0f, 0.7f, 1f, 1f);
		color.a = (selected ? 0.3f : 0.1f);
		Gizmos.color = color;
		Gizmos.matrix = ((Component)this).transform.localToWorldMatrix;
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		color.a = (selected ? 0.5f : 0.2f);
		Gizmos.color = color;
		Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
	}

	public void OnDrawGizmos()
	{
		DrawGizmo(selected: false);
	}

	public void OnDrawGizmosSelected()
	{
		DrawGizmo(selected: true);
	}
}
