using System.Collections.Generic;
using UnityEditor.Search;

namespace CSPS
{
    public abstract class AbstractDataProvider
    {
        public struct DataQuery
        {
            public string query;
            public object[] args;
        }

        public abstract string Parameter { get; }
        public abstract string AutoIncrement { get; }

        public abstract List<T> ExecuteQuery<T>(string query, params object[] args) where T : new();

        public abstract void ExecuteQueryNoResult(string query, params object[] args);

        public abstract void ExecuteQueryBatch(List<DataQuery> queries);

        public abstract void Connect();

        public abstract void StartUpgrade();
    }
}