using System.Data;
using Application;
using Domain;

namespace Infrastructure.Mappers;

public class ProductMapper : IMapper<Product>
{
    public Product FromReader(IDataReader reader)
    {
        var id = reader.GetString(reader.GetOrdinal("Id"));
        var name = reader.GetString(reader.GetOrdinal("Name"));
        var price = reader.GetDouble(reader.GetOrdinal("Price"));
        var category = reader.GetString(reader.GetOrdinal("Category"));
        var quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
        
        var product = new Product(name, price, category, quantity);
        
        var idField = typeof(Product).GetProperty("Id");
        if (idField != null)
        {
            idField.SetValue(product, id);
        }
        
        return product;
    }
}
