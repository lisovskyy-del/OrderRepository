using System.Collections.Generic;
using System.Linq;
using Application;
using Domain;

namespace Infrastructure
{
    public class JsonProductRepository : JsonRepository<Product>, IProductRepository
    {
        public JsonProductRepository(string path)
            : base(path)
        {
        }

        public IReadOnlyList<Product> FindByCategory(string category)
        {
            return FindBy(p => p.Category == category).ToList();
        }

        public IReadOnlyList<Product> FindLowStock(int threshold)
        {
            return FindBy(p => p.Quantity < threshold).ToList();
        }

        public IReadOnlyList<Product> FindAvailable()
        {
            return FindBy(p => p.Quantity > 0).ToList();
        }
    }
}
