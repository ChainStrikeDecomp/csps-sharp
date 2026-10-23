using CSPS;
using SQLite;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;

public class SQLiteDataProvider : AbstractDataProvider
{
    private SQLiteConnection _connection;
    private string _location;

    public override string Parameter { get => "?"; }
    public override string AutoIncrement { get => "INTEGER PRIMARY KEY AUTOINCREMENT"; }

    public override string ForeignKey(string fromTable, string fromColumn, string toTable, string toColumn)
    {
        return $"FOREIGN KEY({fromColumn}) REFERENCES {toTable}({toColumn}) ON DELETE CASCADE";
    }

    public override string PrimaryKey(string table, params string[] columns)
    {
        return $"PRIMARY KEY({string.Join(',', columns)})";
    }

    public override string Unique(string table, params string[] columns)
    {
        return $"UNIQUE({string.Join(',', columns)})";
    }

    public SQLiteDataProvider(string databaseLocation)
    {
        _location = databaseLocation;
    }

    public override void Connect()
    {
        _connection = new SQLiteConnection(_location);
        ExecuteQueryNoResult("PRAGMA foreign_keys = ON;");
    }

    public override void StartUpgrade()
    {
        ExecuteQueryNoResult("CREATE TABLE IF NOT EXISTS upgrades (upgrade_name string primary key not null);");
    }

    public override List<T> ExecuteQuery<T>(string query, params object[] args)
    {
        return _connection.Query<T>(query, args);
    }

    public override void ExecuteQueryBatch(List<DataQuery> queries)
    {
        _connection.BeginTransaction();

        try
        {
            foreach (var query in queries)
            {
                _connection.Execute(query.query, query.args);
            }

            _connection.Commit();
        }
        catch (Exception e)
        {
            Console.WriteLine($"Local database SQLiteDataProvider encountered an error on ExecuteQueryBatch: {e}");
            _connection.Rollback();
        }
    }

    public override void ExecuteQueryNoResult(string query, params object[] args)
    {
        _connection.Execute(query, args);
    }

    public override T Insert<T>(string table, T data, string[] skipColumns = null)
    {
        return _connection.InsertAndReturn<T>(data, "", typeof(T), table, skipColumns);
    }

    public override void Shutdown()
    {
        _connection.Close();
    }

    public override AbstractDataProvider StartTransaction()
    {
        var subconnection = new SQLiteDataProvider(this._location);
        subconnection.Connect();
        subconnection._connection.BeginTransaction();

        return subconnection;
    }

    public override void Commit()
    {
        _connection.Commit();
    }

    public override void Rollback()
    {
        _connection.Rollback();
    }
}