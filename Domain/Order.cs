using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain;

public class Order : IEntity
{
    public string Id { get; private set; }

    public string CustomerName { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime OrderDate { get; set; }

    public string Status { get; set; }

    public Order(string customerName, decimal totalAmount
        , DateTime orderDate, string status)
    {
        Id = Guid.NewGuid().ToString();
        CustomerName = customerName;
        TotalAmount = totalAmount;
        OrderDate = orderDate;
        Status = status;
    }

    public void AddAmount(int amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive");
        TotalAmount += amount;
    }

    public void RemoveAmount(int amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive");
        if (TotalAmount < amount) throw new InvalidOperationException("Not enough stock");
        TotalAmount -= amount;
    }
}
