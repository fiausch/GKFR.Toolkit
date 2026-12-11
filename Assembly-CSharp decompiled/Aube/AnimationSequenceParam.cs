using UnityEngine;

namespace Aube;

[CreateAssetMenu(menuName = "Game/Animation/Sequence/Param")]
public class AnimationSequenceParam : ThreadScriptableObject
{
	[SerializeField]
	private AnimatorParam m_value = new AnimatorParam();

	public string Value => m_value.Name;

	public int Hash => m_value.Hash;
}
