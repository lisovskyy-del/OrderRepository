namespace Infrastructure.Ado.SqlStrategy
{
    public class SqliteDialect : ISqlDialect
    {
        public string TableName { get; }
        public string[] ColumnNames { get; }
        public string ParameterPrefix => "@";

        public SqliteDialect(string tableName, string[] columnNames)
        {
            TableName = tableName;
            ColumnNames = columnNames;
        }

        public string GetParameterPrefix() => "@";

        public string BuildSelectByCategoryCommand(string tableName)
        {
            return $"SELECT {string.Join(", ", ColumnNames)} FROM {tableName} WHERE Category = @Category";
        }

        public string BuildSelectLowStockCommand(string tableName)
        {
            return $"SELECT {string.Join(", ", ColumnNames)} FROM {tableName} WHERE Quantity < @Threshold";
        }

        public string BuildSelectAvailableCommand(string tableName)
        {
            return $"SELECT {string.Join(", ", ColumnNames)} FROM {tableName} WHERE Quantity > 0";
        }

        public string BuildSelectByStatusCommand(string tableName)
        {
            return $"SELECT {string.Join(", ", ColumnNames)} FROM {tableName} WHERE Status = @Status";
        }

        public string BuildSelectByCustomerCommand(string tableName)
        {
            return $"SELECT {string.Join(", ", ColumnNames)} FROM {tableName} WHERE CustomerName = @CustomerName";
        }
    }
}
