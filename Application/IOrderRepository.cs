using Application;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Application;

internal interface IOrderRepository : IRepository<Order, string>
{
    IReadOnlyList<Order> FindByStatus(string status);

    IReadOnlyList<Order> FindByCustomer(string customerName);
}
