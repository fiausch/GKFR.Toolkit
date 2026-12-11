using UnityEngine;

namespace Aube;

[CreateAssetMenu(menuName = "Game/Scene/SceneDesc")]
public class SceneDesc : ThreadScriptableObject, ISceneDesc
{
	[SerializeField]
	private GameModeRef m_gameMode = new GameModeRef();

	[SerializeField]
	private SceneField m_loading;

	[SerializeField]
	[HideInInspector]
	private SceneField[] m_scenes;

	public string Name => name;

	public int ScenesCount => m_scenes.Length;

	public GameModeRef GameMode => m_gameMode;

	public SceneField Loading => m_loading;

	public SceneField GetScene(int index)
	{
		return m_scenes[index];
	}
}
