using System;
using Aube;
using UnityEngine;

public class LevelsConfig : MonoBehaviour
{
	public enum LEVEL
	{
		RootScene = 0,
		LoadingScreen = 1,
		MenuRoot = 2,
		E1C1 = 3,
		E1C1_GRAPH = 4,
		E1C1_LD = 5,
		E1C1_RENDERER = 6,
		E1C2 = 7,
		E1C2_GRAPH = 8,
		E1C2_LD = 9,
		E1C2_RENDERER = 10,
		E1C3 = 11,
		E1C3_GRAPH = 12,
		E1C3_LD = 13,
		E1C3_RENDERER = 14,
		E1C4 = 15,
		E1C4_GRAPH = 16,
		E1C4_LD = 17,
		E1C4_RENDERER = 18,
		E2C1 = 19,
		E2C1_GRAPH = 20,
		E2C1_LD = 21,
		E2C1_RENDERER = 22,
		E2C2 = 23,
		E2C2_GRAPH = 24,
		E2C2_LD = 25,
		E2C2_RENDERER = 26,
		E2C3 = 27,
		E2C3_GRAPH = 28,
		E2C3_LD = 29,
		E2C3_RENDERER = 30,
		E2C4 = 31,
		E2C4_GRAPH = 32,
		E2C4_LD = 33,
		E2C4_RENDERER = 34,
		E3C1 = 35,
		E3C1_GRAPH = 36,
		E3C1_LD = 37,
		E3C1_RENDERER = 38,
		E3C2 = 39,
		E3C2_GRAPH = 40,
		E3C2_LD = 41,
		E3C2_RENDERER = 42,
		E3C3 = 43,
		E3C3_GRAPH = 44,
		E3C3_LD = 45,
		E3C3_RENDERER = 46,
		E3C4 = 47,
		E3C4_GRAPH = 48,
		E3C4_LD = 49,
		E3C4_RENDERER = 50,
		E4C1 = 51,
		E4C1_GRAPH = 52,
		E4C1_LD = 53,
		E4C1_RENDERER = 54,
		E4C2 = 55,
		E4C2_GRAPH = 56,
		E4C2_LD = 57,
		E4C2_RENDERER = 58,
		E4C3 = 59,
		E4C3_GRAPH = 60,
		E4C3_LD = 61,
		E4C3_RENDERER = 62,
		E4C4 = 63,
		E4C4_GRAPH = 64,
		E4C4_LD = 65,
		E4C4_RENDERER = 66,
		NONE = 99999
	}

	[Serializable]
	private class SceneList : EnumArray<LEVEL, SceneField>
	{
	}

	[SerializeField]
	private SceneList m_sceneListConfig = new SceneList();

	public SceneField GetSceneToLoad(LEVEL level)
	{
		return m_sceneListConfig[(int)level];
	}

	public SceneField GetSceneToLoad(string level)
	{
		int num = (int)ToLevelEnum(level);
		if (num < m_sceneListConfig.Length)
		{
			return m_sceneListConfig[num];
		}
		return null;
	}

	private static LEVEL ToLevelEnum(string value, LEVEL defaultValue = LEVEL.NONE)
	{
		if (string.IsNullOrEmpty(value))
		{
			return defaultValue;
		}
		if (!Enum.TryParse<LEVEL>(value, ignoreCase: true, out var result))
		{
			return defaultValue;
		}
		return result;
	}
}
