using UnityEngine;

public class DebugRemoveMaterial : MonoBehaviour
{
	public void Start()
	{
		RemoveMaterial(((Component)this).gameObject);
	}

	private void RemoveMaterial(GameObject pGameObject)
	{
		if ((Object)(object)pGameObject.GetComponent<Renderer>() != (Object)null)
		{
			pGameObject.GetComponent<Renderer>().material = null;
		}
		for (int i = 0; i < pGameObject.transform.childCount; i++)
		{
			RemoveMaterial(((Component)pGameObject.transform.GetChild(i)).gameObject);
		}
	}
}
