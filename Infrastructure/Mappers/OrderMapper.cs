using Application;
using Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace App.Infrastructure.Mappers;

internal class OrderMapper : IMapper<Order>
{
    public Order FromReader(IDataReader reader)
    {
        var id = reader.GetString(reader.GetOrdinal("Id"));
        var customerName = reader.GetString(reader.GetOrdinal("CustomerName"));
        var totalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"));
        var orderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
        var status = reader.GetString(reader.GetOrdinal("Status"));

        var order = new Order(customerName, totalAmount, orderDate, status);

        var idField = typeof(Order).GetProperty("Id");
        if (idField != null)
        {
            idField.SetValue(order, id);
        }

        return order;
    }
}
