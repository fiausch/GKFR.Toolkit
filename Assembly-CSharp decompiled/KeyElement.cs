using UnityEngine;

public class KeyElement : ScriptableObject
{
	[SerializeField]
	protected string amazonKey;

	[SerializeField]
	protected string googleKey;

	[SerializeField]
	protected string iosKey;

	[SerializeField]
	protected string wpKey;

	public string AmazonKey
	{
		get
		{
			return amazonKey;
		}
		set
		{
			amazonKey = value;
		}
	}

	public string GoogleKey
	{
		get
		{
			return googleKey;
		}
		set
		{
			googleKey = value;
		}
	}

	public string IosKey
	{
		get
		{
			return iosKey;
		}
		set
		{
			iosKey = value;
		}
	}

	public string Key => null;

	public string WpKey
	{
		get
		{
			return wpKey;
		}
		set
		{
			wpKey = value;
		}
	}
}
