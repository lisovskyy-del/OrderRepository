namespace Infrastructure.Ado.SqlStrategy
{
    public interface ISqlDialect
    {
        string TableName { get; }
        
        string[] ColumnNames { get; }
        
        string BuildSelectByCategoryCommand(string tableName);
        string BuildSelectLowStockCommand(string tableName);
        string BuildSelectAvailableCommand(string tableName);

        public string BuildSelectByStatusCommand(string tableName);

        public string BuildSelectByCustomerCommand(string tableName);

        string GetParameterPrefix();
    }
}
