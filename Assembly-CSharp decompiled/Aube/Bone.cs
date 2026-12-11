using UnityEngine;

namespace Aube;

[CreateAssetMenu(menuName = "Game/Animation/Bone")]
public class Bone : ScriptableObject
{
	[SerializeField]
	private string m_name;

	public string Name => m_name;

	public Transform GetTransform(Transform root)
	{
		return root.FindInHierarchy(m_name);
	}
}
