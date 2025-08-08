using System;
using System.Xml.Linq;

class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    public Customer (int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;

    }
    public void Display()
{
    Console.WriteLine($"ID: {Id}");
    Console.WriteLine($"Name: {Name}");
    Console.WriteLine($"Email: {Email}");
    Console.WriteLine();
}

}

class Program
{
    static void Main()
    {
        Customer cust1 = new Customer(1, "John Doe", "john.doe@example.com");
        Customer cust2 = new Customer(2, "Jane Smith", "jane.smith@example.com");

        foreach (var customer in customers)
{
    customer.Display();
}


    }

}
