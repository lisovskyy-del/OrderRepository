using App.Application;
using Application;
using Domain;
using Infrastructure.Ado;
using Infrastructure.Ado.SqlStrategy;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Text;

namespace App.Infrastructure.Ado;

public class AdoOrderRepository : AdoRepository<Order>, IOrderRepository
{
    public AdoOrderRepository(
        DbProviderFactory providerFactory,
        string connectionString,
        ISqlDialect sqlDialect,
        IMapper<Order> mapper)
        : base(providerFactory, connectionString, sqlDialect, mapper)
    {
    }

    public IReadOnlyList<Order> FindByStatus(string status)
    {
        return ExecuteList(_sqlDialect.BuildSelectByStatusCommand(_sqlDialect.TableName), cmd =>
        {
            var param = cmd.CreateParameter();
            param.ParameterName = _sqlDialect.GetParameterPrefix() + "Status";
            param.Value = status;
            cmd.Parameters.Add(param);
        });
    }

    public IReadOnlyList<Order> FindByCustomer(string customerName)
    {
        return ExecuteList(_sqlDialect.BuildSelectByCustomerCommand(_sqlDialect.TableName), cmd =>
        {
            var param = cmd.CreateParameter();
            param.ParameterName = _sqlDialect.GetParameterPrefix() + "CustomerName";
            param.Value = customerName;
            cmd.Parameters.Add(param);
        });
    }
}
