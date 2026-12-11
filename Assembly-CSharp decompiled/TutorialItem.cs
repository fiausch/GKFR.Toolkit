using Aube;
using UnityEngine;

[CreateAssetMenu(menuName = "TutorialItem")]
public class TutorialItem : ScriptableObject
{
	public enum TUTORIAL_TYPE
	{
		CONTROLS,
		BONUS
	}

	public enum CONTROLS_TYPE
	{
		STEER,
		ACCELERATE,
		BRAKE,
		REVERSE,
		DRIFT,
		JUMP,
		BOOST,
		SUPER_BOOST,
		BOOST_START,
		SUPER_BOOST_START,
		REAR_VIEW
	}

	public enum BONUS_TYPE
	{
		LASAGNA,
		PERFUME,
		SPRING_FORWARD,
		SPRING_BACKWARD,
		PIE_FORWARD,
		PIE_BACKWARD,
		AUTOLOCKPIE_FORWARD,
		MAGIC_WAND,
		DIAMOND_FORWARD,
		DIAMOND_BACKWARD,
		NAP,
		UFO
	}

	public TUTORIAL_TYPE tutoType = TUTORIAL_TYPE.BONUS;

	public CONTROLS_TYPE controlsType = CONTROLS_TYPE.ACCELERATE;

	public BONUS_TYPE bonusType;

	public string titleLocalizationKey = "";

	public string mainLocalizationKey = "";

	public InputEnums.INPUT_ACTION[] mainTextIcons;

	public string secondaryLocalizationKey = "";

	public InputEnums.INPUT_ACTION[] secondaryTextIcons;

	public Sprite[] additionalSprites;

	private const int INPUT_SIZE_BOOST = 130;

	public static string GetTextWithTextIcons(string locKey, InputEnums.INPUT_ACTION[] spriteAssets)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		string text = "#" + ColorUtility.ToHtmlStringRGB(UIColors.SinglePlayer);
		string[] array = new string[spriteAssets.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = "<size=" + 130 + "%><color=" + text + ">";
			array[i] += Aube.Singleton<ControllerGlyph>.Instance.GetTextMeshProSprite(spriteAssets[i], 0, out var _);
			array[i] += "</color></size>";
		}
		string format = Localization.instance.Get(locKey);
		object[] args = array;
		return string.Format(format, args);
	}
}
