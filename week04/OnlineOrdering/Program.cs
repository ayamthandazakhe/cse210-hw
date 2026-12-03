
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("**************************************");
        Console.WriteLine("       ONLINE ORDERING SYSTEM");
        Console.WriteLine("**************************************");

        // FIRST CUSTOMER
        Address address1 = new Address(
            "25 Nelson Mandela Drive",
            "Gqeberha",
            "Eastern Cape",
            "South Africa"
        );

        Customer customer1 = new Customer(
            "Thabo Mokoena",
            address1
        );

        // FIRST ORDER
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product(
            "Laptop",
            "P101",
            850.00,
            1
        ));

        order1.AddProduct(new Product(
            "Wireless Mouse",
            "P102",
            25.00,
            2
        ));

        order1.AddProduct(new Product(
            "Keyboard",
            "P103",
            45.00,
            1
        ));

        // SECOND CUSTOMER
        Address address2 = new Address(
            "125 Main Street",
            "New York",
            "NY",
            "USA"
        );

        Customer customer2 = new Customer(
            "James Anderson",
            address2
        );

        // SECOND ORDER
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product(
            "Smartphone",
            "P201",
            699.00,
            1
        ));

        order2.AddProduct(new Product(
            "Headphones",
            "P202",
            89.00,
            2
        ));

        order2.AddProduct(new Product(
            "Phone Case",
            "P203",
            19.00,
            1
        ));

        // DISPLAY BOTH ORDERS
        Console.WriteLine("\n\n********** FIRST ORDER **********");
        order1.DisplayOrder();

        Console.WriteLine("\n\n********** SECOND ORDER **********");
        order2.DisplayOrder();

        Console.WriteLine("\nThank you for shopping with us!");
        Console.WriteLine("Your order has been processed successfully.");
    }
}
