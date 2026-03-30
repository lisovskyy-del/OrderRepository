using App.Application;
using App.Infrastructure.Ado;
using App.Infrastructure.Ado.SqlStrategy;
using App.Infrastructure.Mappers;
using Application;
using Domain;
using Infrastructure.Ado;
using Infrastructure.Ado.SqlStrategy;
using Infrastructure.Mappers;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;

class Program
{
    static void Main()
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        // SQLite
        var sqliteConnectionString = "Data Source=products.db";
        var sqliteProviderFactory = SqliteFactory.Instance;
        var sqliteDialect = new SqliteDialect("Products", new[] { "Id", "Name", "Price", "Category", "Quantity" });
        var sqliteMapper = new ProductMapper();

        // SQL Server
        var mssqlConnectionString = configuration.GetConnectionString("HomeworkDb")
            ?? throw new InvalidOperationException("Connection string 'HomeworkDb' not found.");
        var mssqlProviderFactory = SqlClientFactory.Instance;
        var mssqlDialect = new MsSqlDialect("Orders", new[] { "Id", "CustomerName", "TotalAmount", "OrderDate", "Status" });
        var mssqlMapper = new OrderMapper();

        
        IProductRepository repo = new AdoProductRepository(
            sqliteProviderFactory,
            sqliteConnectionString,
            sqliteDialect,
            sqliteMapper
        );

        IOrderRepository orderRepo = new AdoOrderRepository(
            mssqlProviderFactory,
            mssqlConnectionString,
            mssqlDialect,
            mssqlMapper
        );

        CreateTableIfNotExists(sqliteProviderFactory, sqliteConnectionString);

        var product = new Product("Laptop", 1000, "Tech", 5);
        repo.Save(product);

        product.RemoveStock(2);
        repo.Save(product);

        var all = repo.FindAll();

        foreach (var p in all)
        {
            Console.WriteLine($"{p.Id} | {p.Name} | {p.Price} | {p.Category} | {p.Quantity}");
        }

        var order = new Order("Michael", 1500m, new DateTime(2024, 12, 12), "In Progress");
        orderRepo.Save(order);

        Console.WriteLine("\nSaved order");

        var orders = orderRepo.FindAll();

        foreach (var o in orders)
        {
            Console.WriteLine($"{o.Id} | {o.CustomerName} | {o.TotalAmount} | {o.OrderDate} | {o.Status}");
        }

        Console.WriteLine("\nRad order");

        order.CustomerName = "John";

        orderRepo.Save(order);
        Console.WriteLine("\nUpdated order");

        foreach (var o in orders)
        {
            Console.WriteLine($"{o.Id} | {o.CustomerName} | {o.TotalAmount} | {o.OrderDate} | {o.Status}");
        }

        orderRepo.DeleteById(order.Id);

        Console.WriteLine("\nDeleted order");
    }

    static void CreateTableIfNotExists(Microsoft.Data.Sqlite.SqliteFactory factory, string connectionString)
    {
        using var connection = factory.CreateConnection();
        connection.ConnectionString = connectionString;
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Products (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                Price REAL NOT NULL,
                Category TEXT NOT NULL,
                Quantity INTEGER NOT NULL
            )";
        command.ExecuteNonQuery();
    }
}
