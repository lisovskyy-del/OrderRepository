using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Application;
using Domain;
using Infrastructure.Ado.SqlStrategy;

namespace Infrastructure.Ado
{
    public abstract class AdoRepository<TEntity> : IRepository<TEntity, string> where TEntity : class, IEntity
    {
        protected readonly DbProviderFactory _providerFactory;
        protected readonly string _connectionString;
        protected readonly ISqlDialect _sqlDialect;
        protected readonly IMapper<TEntity> _mapper;

        protected AdoRepository(
            DbProviderFactory providerFactory,
            string connectionString,
            ISqlDialect sqlDialect,
            IMapper<TEntity> mapper)
        {
            _providerFactory = providerFactory;
            _connectionString = connectionString;
            _sqlDialect = sqlDialect;
            _mapper = mapper;
        }

        protected DbConnection GetConnection()
        {
            var connection = _providerFactory.CreateConnection();
            connection.ConnectionString = _connectionString;
            return connection;
        }

        protected void ExecuteNonQuery(string commandText, Action<DbCommand> configureParameters)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            configureParameters(command);

            connection.Open();
            command.ExecuteNonQuery();
        }

        protected TEntity ExecuteSingle(string commandText, Action<DbCommand> configureParameters)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            configureParameters(command);

            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return _mapper.FromReader(reader);
            }
            return default;
        }

        protected List<TEntity> ExecuteList(string commandText, Action<DbCommand> configureParameters = null)
        {
            var results = new List<TEntity>();
            
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            configureParameters?.Invoke(command);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                results.Add(_mapper.FromReader(reader));
            }
            return results;
        }

        protected int ExecuteScalar(string commandText, Action<DbCommand> configureParameters = null)
        {
            using var connection = GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            configureParameters?.Invoke(command);

            connection.Open();
            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        protected void AddEntityParameters(DbCommand command, TEntity entity)
        {
            var prefix = _sqlDialect.GetParameterPrefix();
            var entityType = typeof(TEntity);
            
            foreach (var paramName in _sqlDialect.ColumnNames)
            {
                var property = entityType.GetProperty(paramName);
                if (property != null)
                {
                    var param = command.CreateParameter();
                    param.ParameterName = prefix + paramName;
                    param.Value = property.GetValue(entity) ?? DBNull.Value;
                    command.Parameters.Add(param);
                }
            }
        }

        public virtual void Save(TEntity entity)
        {
            var paramNames = _sqlDialect.ColumnNames;
            
            if (ExistsById(entity.Id))
            {
                var setClauses = new List<string>();
                for (int i = 1; i < paramNames.Length; i++)
                {
                    setClauses.Add($"{paramNames[i]} = {_sqlDialect.GetParameterPrefix()}{paramNames[i]}");
                }
                var commandText = $"UPDATE {_sqlDialect.TableName} SET {string.Join(", ", setClauses)} WHERE Id = {_sqlDialect.GetParameterPrefix()}Id";
                
                ExecuteNonQuery(commandText, cmd =>
                {
                    AddEntityParameters(cmd, entity);
                });
            }
            else
            {
                var columns = string.Join(", ", paramNames);
                var values = string.Join(", ", paramNames.Select(p => _sqlDialect.GetParameterPrefix() + p));
                var commandText = $"INSERT INTO {_sqlDialect.TableName} ({columns}) VALUES ({values})";
                
                ExecuteNonQuery(commandText, cmd =>
                {
                    AddEntityParameters(cmd, entity);
                });
            }
        }

        public virtual void SaveAll(IEnumerable<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                Save(entity);
            }
        }

        public virtual TEntity FindById(string id)
        {
            var columns = string.Join(", ", _sqlDialect.ColumnNames);
            var commandText = $"SELECT {columns} FROM {_sqlDialect.TableName} WHERE Id = {_sqlDialect.GetParameterPrefix()}Id";
            
            return ExecuteSingle(commandText, cmd =>
            {
                var param = cmd.CreateParameter();
                param.ParameterName = _sqlDialect.GetParameterPrefix() + "Id";
                param.Value = id;
                cmd.Parameters.Add(param);
            });
        }

        public virtual IReadOnlyList<TEntity> FindAll()
        {
            var columns = string.Join(", ", _sqlDialect.ColumnNames);
            var commandText = $"SELECT {columns} FROM {_sqlDialect.TableName}";
            
            return ExecuteList(commandText);
        }

        public virtual IReadOnlyList<TEntity> FindAll(int page, int pageSize)
        {
            var columns = string.Join(", ", _sqlDialect.ColumnNames);
            var offset = (page - 1) * pageSize;
            var commandText = $"SELECT {columns} FROM {_sqlDialect.TableName} LIMIT {_sqlDialect.GetParameterPrefix()}PageSize OFFSET {_sqlDialect.GetParameterPrefix()}Offset";
            
            return ExecuteList(commandText, cmd =>
            {
                var pageSizeParam = cmd.CreateParameter();
                pageSizeParam.ParameterName = _sqlDialect.GetParameterPrefix() + "PageSize";
                pageSizeParam.Value = pageSize;
                cmd.Parameters.Add(pageSizeParam);

                var offsetParam = cmd.CreateParameter();
                offsetParam.ParameterName = _sqlDialect.GetParameterPrefix() + "Offset";
                offsetParam.Value = offset;
                cmd.Parameters.Add(offsetParam);
            });
        }

        public virtual void DeleteById(string id)
        {
            var commandText = $"DELETE FROM {_sqlDialect.TableName} WHERE Id = {_sqlDialect.GetParameterPrefix()}Id";
            
            ExecuteNonQuery(commandText, cmd =>
            {
                var param = cmd.CreateParameter();
                param.ParameterName = _sqlDialect.GetParameterPrefix() + "Id";
                param.Value = id;
                cmd.Parameters.Add(param);
            });
        }

        public virtual bool ExistsById(string id)
        {
            var commandText = $"SELECT COUNT(*) FROM {_sqlDialect.TableName} WHERE Id = {_sqlDialect.GetParameterPrefix()}Id";
            
            var count = ExecuteScalar(commandText, cmd =>
            {
                var param = cmd.CreateParameter();
                param.ParameterName = _sqlDialect.GetParameterPrefix() + "Id";
                param.Value = id;
                cmd.Parameters.Add(param);
            });
            return count > 0;
        }

        public virtual int Count()
        {
            var commandText = $"SELECT COUNT(*) FROM {_sqlDialect.TableName}";
            return ExecuteScalar(commandText);
        }
    }
}
