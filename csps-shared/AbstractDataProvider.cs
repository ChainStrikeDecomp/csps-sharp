namespace CSPS
{
    public abstract class AbstractDataProvider : IAsyncDisposable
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

        public abstract Task<List<T>> ExecuteQuery<T>(string query, params object[] args) where T : new();

        public abstract Task ExecuteQueryNoResult(string query, params object[] args);

        public abstract Task ExecuteQueryBatch(List<DataQuery> queries);

        public abstract Task<T> Insert<T>(string table, T data, string[]? skipColumns = null) where T : new();

        public abstract Task Connect();

        public abstract Task StartUpgrade();

        public abstract Task Shutdown();

        public abstract Task<AbstractDataProvider> StartTransaction();
        public abstract Task Commit();
        public abstract Task Rollback();

        public abstract ValueTask DisposeAsync();
    }
}