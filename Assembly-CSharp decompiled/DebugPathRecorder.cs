using UnityEngine;

public class DebugPathRecorder : MonoBehaviour
{
	public Color Color = Color.red;

	private Vector3 _previousPosition;

	public bool DebugDrawOn;

	public void OnDrawGizmos()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (DebugDrawOn)
		{
			int childCount = ((Component)this).transform.childCount;
			Material val = null;
			if (childCount > 0)
			{
				GameObject gameObject = ((Component)((Component)this).transform.GetChild(0)).gameObject;
				if ((Object)(object)((Component)gameObject.GetComponent<MeshRenderer>()).GetComponent<Renderer>().sharedMaterial != (Object)null)
				{
					val = new Material(((Component)gameObject.GetComponent<MeshRenderer>()).GetComponent<Renderer>().sharedMaterial);
					val.color = Color;
				}
			}
			for (int i = 0; i < childCount; i++)
			{
				Vector3 position = ((Component)this).transform.GetChild(i).position;
				GameObject gameObject2 = ((Component)((Component)this).transform.GetChild(i)).gameObject;
				((Renderer)gameObject2.GetComponent<MeshRenderer>()).enabled = true;
				if ((Object)(object)val != (Object)null)
				{
					((Component)gameObject2.GetComponent<MeshRenderer>()).GetComponent<Renderer>().sharedMaterial = val;
				}
				if (i < childCount - 1)
				{
					Vector3 position2 = ((Component)this).transform.GetChild(i + 1).position;
					Debug.DrawLine(position, position2, Color);
				}
			}
		}
		else
		{
			int childCount2 = ((Component)this).transform.childCount;
			for (int j = 0; j < childCount2; j++)
			{
				((Renderer)((Component)((Component)this).transform.GetChild(j)).gameObject.GetComponent<MeshRenderer>()).enabled = false;
			}
		}
	}

	public DebugPathRecorder()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
