using System;
using UnityEngine;

namespace Aube;

[Serializable]
public class ObjectIndexer
{
	public int m_id;

	public GameObject m_obj;

	public ObjectIndexer()
	{
	}

	public ObjectIndexer(int id, GameObject o)
	{
		m_id = id;
		m_obj = o;
	}
}
