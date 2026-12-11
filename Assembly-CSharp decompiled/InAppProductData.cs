public class InAppProductData
{
	private string _productID;

	private string _name;

	private string _price;

	private string _description;

	private bool _isInPromo;

	public string ProductID => _productID;

	public string Name => _name;

	public string Price => _price;

	public string Description => _description;

	public bool IsInPromo => _isInPromo;

	public InAppProductData(string pProductID, string pName, string pPrice, string pDescription)
	{
		_productID = pProductID;
		_name = pName;
		_price = pPrice;
		_description = pDescription;
		_isInPromo = _description.StartsWith("#");
	}

	public override string ToString()
	{
		return string.Format("[InAppProductData: ProductID={0}, Name={1}, Price={2}, Description={3}, IsInPromo={4}]", new object[5] { ProductID, Name, Price, Description, IsInPromo });
	}
}
