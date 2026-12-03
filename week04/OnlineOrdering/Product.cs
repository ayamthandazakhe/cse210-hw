
public class Product
{
    private string _name;
    private string _productId;
    private double _price;
    private int _quantity;

    public Product(string name, string productId, double price, int quantity)
    {
        _name = name;
        _productId = productId;
        _price = price;
        _quantity = quantity;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetProductId()
    {
        return _productId;
    }

    public double GetTotalPrice()
    {
        return _price * _quantity;
    }

    public string GetPackingLabel()
    {
        return $"{_name} (Product ID: {_productId})";
    }


    public void SetName(string name)
    {
        _name = name;
    }

    public void SetProductId(string productId)
    {
        _productId = productId;
    }

    public void SetPrice(double price)
    {
        if (price >= 0)
        {
            _price = price;
        }
    }

    public void SetQuantity(int quantity)
    {
        if (quantity >= 0)
        {
            _quantity = quantity;
        }
    }

}
