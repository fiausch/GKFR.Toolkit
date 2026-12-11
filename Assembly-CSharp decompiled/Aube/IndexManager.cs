using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Aube;

[ExecuteInEditMode]
public class IndexManager : MonoBehaviour
{
	public ArrayList cachedObjects;

	public List<ObjectIndexer> m_sceneObjects;

	public IndexManager()
	{
		m_sceneObjects = new List<ObjectIndexer>();
	}

	public ObjectIndexer FindByGameObject(GameObject obj)
	{
		ObjectIndexer result = null;
		foreach (ObjectIndexer sceneObject in m_sceneObjects)
		{
			if (((Object)sceneObject.m_obj).GetInstanceID() == ((Object)obj).GetInstanceID())
			{
				result = sceneObject;
				break;
			}
		}
		return result;
	}

	public ObjectIndexer FindByID(int id)
	{
		ObjectIndexer result = null;
		foreach (ObjectIndexer sceneObject in m_sceneObjects)
		{
			if (sceneObject.m_id == id)
			{
				result = sceneObject;
				break;
			}
		}
		return result;
	}
}
