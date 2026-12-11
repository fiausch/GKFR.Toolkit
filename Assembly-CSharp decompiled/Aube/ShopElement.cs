using UnityEngine;

namespace Aube;

public class ShopElement : ScriptableObject
{
	[SerializeField]
	protected string descriptionId;

	[SerializeField]
	protected string spriteName;

	[SerializeField]
	protected string titleId;

	public string DescriptionId
	{
		get
		{
			return descriptionId;
		}
		set
		{
			descriptionId = value;
		}
	}

	public string SpriteName
	{
		get
		{
			return spriteName;
		}
		set
		{
			spriteName = value;
		}
	}

	public string TitleId
	{
		get
		{
			return titleId;
		}
		set
		{
			titleId = value;
		}
	}
}
