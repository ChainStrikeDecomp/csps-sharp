using CSPS;
using Dapper;
using MiniJSON;
using Npgsql;
using System.Reflection;
using static SQLite.SQLite3;

public class PostgresDataProvider : AbstractDataProvider
{
    private int parameterNumber = 1;

    private NpgsqlDataSource _dataSource;
    private string databaseHost;
    private string databaseName;
    private string databaseUser;
    private string databasePassword;

    private NpgsqlConnection _connection;
    private NpgsqlTransaction _transaction;

    public override string Parameter => $"@{parameterNumber++}";
    public override string AutoIncrement => "INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY";

    public PostgresDataProvider(string databaseHost, string databaseName, string databaseUser, string databasePassword)
    {
        this.databaseHost = databaseHost;
        this.databaseName = databaseName;
        this.databaseUser = databaseUser;
        this.databasePassword = databasePassword;
    }

    public PostgresDataProvider(NpgsqlDataSource source)
    {
        _dataSource = source;
    }

    public override string ForeignKey(string fromTable, string fromColumn, string toTable, string toColumn)
    {
        return $"CONSTRAINT {fromTable}_{fromColumn}_fkey FOREIGN KEY({fromColumn}) REFERENCES {toTable}({toColumn}) ON DELETE CASCADE";
    }

    public override string PrimaryKey(string table, params string[] columns)
    {
        return $"PRIMARY KEY({string.Join(',', columns)})";
    }

    public override string Unique(string table, params string[] columns)
    {
        return $"CONSTRAINT {table}_unique UNIQUE({string.Join(',', columns)})";
    }

    public override async Task Connect()
    {
        var connectionString = $"Host={databaseHost};Username={databaseUser};Password={databasePassword};Database={databaseName}";
        _dataSource = NpgsqlDataSource.Create(connectionString);
    }

    public override async Task StartUpgrade()
    {
        await using var subconnection = await StartTransaction();
        await subconnection.ExecuteQueryNoResult("CREATE TABLE IF NOT EXISTS upgrades (upgrade_name TEXT PRIMARY KEY NOT NULL);");
        await subconnection.Commit();
    }

    public override async Task<List<T>> ExecuteQuery<T>(string query, params object[] args)
    {
        if (_transaction == null)
        {
            await using var temporary = await StartTransaction();
            var result = await temporary.ExecuteQuery<T>(query, args);
            parameterNumber = 1;
            return result;
        }

        var parameters = new DynamicParameters();
        var index = 1;
        foreach (var arg in args) parameters.Add(index++.ToString(), arg);
        var results = await _connection.QueryAsync<T>(query, parameters, _transaction);
        parameterNumber = 1;
        return results.ToList();
    }

    public override async Task ExecuteQueryBatch(List<DataQuery> queries)
    {
        if (_transaction == null)
        {
            await using var temporary = await StartTransaction();
            await temporary.ExecuteQueryBatch(queries);
            parameterNumber = 1;
            return;
        }

        try
        {
            foreach (var query in queries)
            {
                var parameters = new DynamicParameters();
                var index = 1;
                foreach (var arg in query.args) parameters.Add(index++.ToString(), arg);
                await _connection.ExecuteAsync(query.query, parameters, _transaction);
            }

            await _transaction.CommitAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine($"PostgresDataProvider encountered an error on ExecuteQueryBatch: {e}");
            await _transaction.RollbackAsync();
        }
    }

    public override async Task ExecuteQueryNoResult(string query, params object[] args)
    {
        if (_transaction == null)
        {
            await using var temporary = await StartTransaction();
            await temporary.ExecuteQueryNoResult(query, args);
            parameterNumber = 1;
            return;
        }

        var parameters = new DynamicParameters();
        var index = 1;
        foreach (var arg in args) parameters.Add(index++.ToString(), arg);
        await _connection.ExecuteAsync(query, parameters, _transaction);
        parameterNumber = 1;
    }

    public override async Task<T> Insert<T>(string table, T data, string[] skipColumns = null)
    {
        if (_transaction == null)
        {
            await using var temporary = await StartTransaction();
            var result_ = await temporary.Insert<T>(table, data, skipColumns);
            parameterNumber = 1;
            return result_;
        }

        var dict = GetTypeDictionary(data, skipColumns);
        var sql = $"INSERT INTO {table} ({string.Join(",", dict.Keys)}) VALUES ({string.Join(",", dict.Keys.Select(k => $"@{k}"))}) RETURNING *;";

        parameterNumber = 1;
        var result = await _connection.QuerySingleAsync<T>(sql, dict, _transaction);
        return result;
    }

    public override async Task Shutdown()
    {
    }

    public override async Task<AbstractDataProvider> StartTransaction()
    {
        var subconnection = new PostgresDataProvider(_dataSource);
        subconnection._connection = await _dataSource.OpenConnectionAsync();
        subconnection._transaction = await subconnection._connection.BeginTransactionAsync();

        return subconnection;
    }

    public override async Task Commit()
    {
        await _transaction.CommitAsync();
    }

    public override async Task Rollback()
    {
        await _transaction.RollbackAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        if (_transaction != null) await _transaction.DisposeAsync();
        if (_connection != null)
        {
            await _connection.CloseAsync();
            await _connection.DisposeAsync();
        }
        GC.SuppressFinalize(this);
    }

    private static Dictionary<string, object> GetTypeDictionary<T>(T data, string[] skipColumns)
    {
        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var row = properties.ToDictionary(
            prop => prop.Name.ToSnakeCase(),
            prop => prop.GetValue(data) ?? DBNull.Value
        );

        return row.Where(x => !skipColumns.Contains(x.Key)).ToDictionary();
    }
}
