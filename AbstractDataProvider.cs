using CSPS.Data.CSV;
using CSPS.Data.Game;
using System.Collections.Generic;

namespace CSPS
{
    public abstract class AbstractDataProvider
    {
        public struct DataQuery
        {
            public string query;
            public object[] args;
        }

        public List<int> questDataChanges = new();
        public List<int> dailyDataChanges = new();

        public abstract string Parameter { get; }
        public abstract string AutoIncrement { get; }

        public abstract string PrimaryKey(string table, params string[] columns);
        public abstract string ForeignKey(string fromTable, string fromColumn, string toTable, string toColumn);
        public abstract string Unique(string table, params string[] columns);

        public abstract List<T> ExecuteQuery<T>(string query, params object[] args) where T : new();

        public abstract void ExecuteQueryNoResult(string query, params object[] args);

        public abstract void ExecuteQueryBatch(List<DataQuery> queries);

        public abstract T Insert<T>(string table, T data, string[]? skipColumns = null) where T : new();

        public abstract void Connect();

        public abstract void StartUpgrade();

        public abstract void Shutdown();

        public abstract AbstractDataProvider StartTransaction();
        public abstract void Commit();
        public abstract void Rollback();
    }
}