using System.Collections.Generic;
using System.Data.Common;
using Application;
using Domain;
using Infrastructure.Ado.SqlStrategy;
using Infrastructure.Mappers;

namespace Infrastructure.Ado;

public class AdoProductRepository : AdoRepository<Product>, IProductRepository
{
    public AdoProductRepository(
        DbProviderFactory providerFactory,
        string connectionString,
        ISqlDialect sqlDialect,
        IMapper<Product> mapper)
        : base(providerFactory, connectionString, sqlDialect, mapper)
    {
    }

    public IReadOnlyList<Product> FindByCategory(string category)
    {
        return ExecuteList(_sqlDialect.BuildSelectByCategoryCommand(_sqlDialect.TableName), cmd =>
        {
            var param = cmd.CreateParameter();
            param.ParameterName = _sqlDialect.GetParameterPrefix() + "Category";
            param.Value = category;
            cmd.Parameters.Add(param);
        });
    }

    public IReadOnlyList<Product> FindLowStock(int threshold)
    {
        return ExecuteList(_sqlDialect.BuildSelectLowStockCommand(_sqlDialect.TableName), cmd =>
        {
            var param = cmd.CreateParameter();
            param.ParameterName = _sqlDialect.GetParameterPrefix() + "Threshold";
            param.Value = threshold;
            cmd.Parameters.Add(param);
        });
    }

    public IReadOnlyList<Product> FindAvailable()
    {
        return ExecuteList(_sqlDialect.BuildSelectAvailableCommand(_sqlDialect.TableName));
    }
}
