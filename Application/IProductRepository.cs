using System.Collections.Generic;
using Domain;

namespace Application
{
    public interface IProductRepository : IRepository<Product, string>
    {
        IReadOnlyList<Product> FindByCategory(string category);
        IReadOnlyList<Product> FindLowStock(int threshold);
        IReadOnlyList<Product> FindAvailable();
    }
}