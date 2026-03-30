using System;

namespace Domain;

public class Product : IEntity
{
    public string Id { get; private set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public int Quantity { get; private set; }

    public Product(string name, double price, string category, int quantity)
    {
        Id = Guid.NewGuid().ToString();
        Name = name;
        Price = price;
        Category = category;
        Quantity = quantity;
    }

    public void AddStock(int amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive");
        Quantity += amount;
    }

    public void RemoveStock(int amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive");
        if (Quantity < amount) throw new InvalidOperationException("Not enough stock");
        Quantity -= amount;
    }
}