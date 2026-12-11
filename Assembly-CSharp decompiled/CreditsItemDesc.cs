using UnityEngine;

public struct CreditsItemDesc
{
	public float FontSize;

	public float Offset;

	public Color FontColor;

	private string SavedFontName;

	public string FontName
	{
		get
		{
			return SavedFontName;
		}
		set
		{
			SavedFontName = value;
		}
	}
}
