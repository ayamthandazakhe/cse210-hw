
using System;
using System.Collections.Generic;

public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public double GetTotalProductPrice()
    {
        double total = 0;

        foreach (Product product in _products)
        {
            total += product.GetTotalPrice();
        }

        return total;
    }

    public double GetShippingCost()
    {
        if (_customer.LivesInUSA())
        {
            return 5.00;
        }
        else
        {
            return 35.00;
        }
    }

    public double GetTotalOrderPrice()
    {
        return GetTotalProductPrice() + GetShippingCost();
    }

    public string GetPackingLabel()
    {
        string label = "PACKING LABEL\n";

        foreach (Product product in _products)
        {
            label += product.GetPackingLabel() + "\n";
        }

        return label;
    }

    public string GetShippingLabel()
    {
        return "SHIPPING LABEL\n" +
               _customer.GetName() + "\n" +
               _customer.GetAddress().GetFullAddress();
    }

    public void DisplayOrder()
    {
        Console.WriteLine("==================================");
        Console.WriteLine("          ORDER SUMMARY");
        Console.WriteLine("==================================");

        Console.WriteLine($"\nCustomer: {_customer.GetName()}");

        Console.WriteLine("\n" + GetPackingLabel());

        Console.WriteLine(GetShippingLabel());

        Console.WriteLine("\n----------------------------------");

        Console.WriteLine(
            $"Products Total: ${GetTotalProductPrice():F2}"
        );

        Console.WriteLine(
            $"Shipping Cost:  ${GetShippingCost():F2}"
        );

        Console.WriteLine(
            $"FINAL TOTAL:    ${GetTotalOrderPrice():F2}"
        );

        Console.WriteLine("==================================");
    }
}
