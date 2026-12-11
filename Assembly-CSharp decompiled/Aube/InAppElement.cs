using UnityEngine;

namespace Aube;

public class InAppElement : ShopElement
{
	public enum TypeOfInApp
	{
		Consommable,
		NonConsommable
	}

	[SerializeField]
	protected string amazonStoreId;

	[SerializeField]
	protected string androidStoreId;

	[SerializeField]
	protected string genericStoreId;

	[SerializeField]
	protected TypeOfInApp inAppType;

	[SerializeField]
	protected string iOSStoreId;

	[SerializeField]
	protected bool retrieveInformations;

	[SerializeField]
	protected string wpStoreId;

	public string AmazonStoreId
	{
		get
		{
			return amazonStoreId;
		}
		set
		{
			amazonStoreId = value;
		}
	}

	public string AndroidStoreId
	{
		get
		{
			return androidStoreId;
		}
		set
		{
			androidStoreId = value;
		}
	}

	public string GenericStoreId
	{
		get
		{
			return genericStoreId;
		}
		set
		{
			genericStoreId = value;
		}
	}

	public TypeOfInApp InAppType
	{
		get
		{
			return inAppType;
		}
		set
		{
			inAppType = value;
		}
	}

	public string IOSStoreId
	{
		get
		{
			return iOSStoreId;
		}
		set
		{
			iOSStoreId = value;
		}
	}

	public string ProductId
	{
		get
		{
			if (!string.IsNullOrEmpty(GenericStoreId))
			{
				return GenericStoreId;
			}
			return null;
		}
	}

	public bool RetrieveInformations
	{
		get
		{
			return retrieveInformations;
		}
		set
		{
			retrieveInformations = value;
		}
	}

	public string WPStoreId
	{
		get
		{
			return wpStoreId;
		}
		set
		{
			wpStoreId = value;
		}
	}
}
