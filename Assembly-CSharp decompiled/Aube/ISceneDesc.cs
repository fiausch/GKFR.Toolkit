namespace Aube;

public interface ISceneDesc
{
	string Name { get; }

	int ScenesCount { get; }

	GameModeRef GameMode { get; }

	SceneField Loading { get; }

	SceneField GetScene(int index);
}
