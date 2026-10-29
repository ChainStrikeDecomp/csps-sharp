using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Configuration;

namespace CSPS
{
    public class ChainStrikeConfigManager
    {
        // ChainStrike server can be run with 3 authentication modes.
        // LOCAL_KEY means the secret key is shared between the game client and the game server, and FakeHive does not need to run at all. THIS IS INSECURE.
        // PRE_SHARED_KEY means the secret key for FakeHive JWT tokens is shared between both the game server and the auth server.
        // TOKEN_EXCHANGE means the game server needs to forward the auth token to the auth server to verify it and exchange for a game token. This is intended for live service (as it is more secure overall than pre-shared keys).
        public enum AuthExchangeType
        {
            NONE,
            LOCAL_KEY,
            PRE_SHARED_KEY,
            TOKEN_EXCHANGE
        }

        private readonly AbstractDataProvider _provider;
        public static AbstractDataProvider Provider { get => Instance._provider; }

        public AuthExchangeType ExchangeType { get => _exchangeType; }
        private AuthExchangeType _exchangeType = AuthExchangeType.NONE;

        public string AuthSecret { get => authServerKey; }
        private string authServerKey = "";
        private string authServerURL = "";

        public string GameSecret { get => _secretKey; }
        private string _secretKey = Guid.NewGuid().ToString();

        public string ChatSecret { get => _chatKey; }
        private string _chatKey = Guid.NewGuid().ToString();

        public string AdminSecret { get => _adminKey; }
        private string _adminKey = Guid.NewGuid().ToString();

        public static ChainStrikeConfigManager Instance;

        public bool LuckSystemEnabled { get; private set; } = true;

        public static JsonSerializerSettings Serializer = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CustomSnakeCaseStrategy()
            },
            Formatting = Formatting.None,
            NullValueHandling = NullValueHandling.Ignore
        };

        public static AbstractDataProvider InitializeProvider()
        {
            AbstractDataProvider? provider = null;

            string configPath = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath;
            Console.WriteLine($"Configuration File Path: {configPath}");

            var providerType = ConfigurationManager.AppSettings.Get("DatabaseProvider");
            switch (providerType)
            {
                case "SQLITE":
                    var databasePath = ConfigurationManager.AppSettings.Get("DatabasePath");
                    if (databasePath == null || databasePath.Length == 0)
                        throw new Exception("DatabasePath must be specified in order to use SQLITE provider.");
                    provider = new SQLiteDataProvider(databasePath);
                    break;
                case "POSTGRES":
                    var databaseHost = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
                    var databaseName = Environment.GetEnvironmentVariable("DB_NAME") ?? "csps";
                    var databaseUser = Environment.GetEnvironmentVariable("DB_USER") ?? "postgres";
                    var databasePassword = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "password";
                    provider = new PostgresDataProvider(databaseHost, databaseName, databaseUser, databasePassword);
                    break;
                default:
                    throw new NotImplementedException($"Unsupported value for DatabaseProvider: {providerType}");
            }

            return provider;
        }

        public static string InitializeConfiguration()
        {
            var authenticationKey = ConfigurationManager.AppSettings.Get("AuthenticationKey");
            var gameKey = ConfigurationManager.AppSettings.Get("GameKey");
            var chatKey = ConfigurationManager.AppSettings.Get("ChatKey");
            var adminKey = ConfigurationManager.AppSettings.Get("AdminKey");

            if (authenticationKey == null || authenticationKey.Length == 0)
                authenticationKey = Environment.GetEnvironmentVariable("AUTH_SECRET_KEY");

            if (gameKey == null || gameKey.Length == 0)
                gameKey = Environment.GetEnvironmentVariable("GAME_SECRET_KEY");

            if (chatKey == null || chatKey.Length == 0)
                chatKey = Environment.GetEnvironmentVariable("CHAT_SECRET_KEY");

            if (adminKey == null || adminKey.Length == 0)
                adminKey = Environment.GetEnvironmentVariable("ADMIN_SECRET_KEY");

            if (authenticationKey == null || authenticationKey.Length == 0)
                throw new Exception("Authentication key secret was not found, either specify a value for AuthenticationKey or provide the AUTH_SECRET_KEY environment variable.");

            if (gameKey == null || gameKey.Length == 0)
                throw new Exception("Game key secret was not found, either specify a value for GameKey or provide the GAME_SECRET_KEY environment variable.");

            if (chatKey == null || chatKey.Length == 0)
                throw new Exception("Game key secret was not found, either specify a value for ChatKey or provide the CHAT_SECRET_KEY environment variable.");

            if (adminKey == null || adminKey.Length == 0)
                throw new Exception("Game key secret was not found, either specify a value for AdminKey or provide the ADMIN_SECRET_KEY environment variable.");

            var authenticationType = ConfigurationManager.AppSettings.Get("AuthenticationProvider");
            switch (authenticationType)
            {
                case "LOCAL":
                    Instance.SetLocalKey(authenticationKey);
                    Instance.SetSecretKey(gameKey);
                    Instance.SetChatKey(chatKey);
                    Instance.SetAdminKey(adminKey);
                    break;
                case "PRE_SHARED_KEY":
                    Instance.SetAuthServerKey(authenticationKey);
                    Instance.SetSecretKey(gameKey);
                    Instance.SetChatKey(chatKey);
                    Instance.SetAdminKey(adminKey);
                    break;
                default:
                    throw new NotImplementedException($"Unsupported value for AuthenticationProvider: {authenticationType}");
            }

            var luck = ConfigurationManager.AppSettings.Get("LuckSystem");
            ChainStrikeConfigManager.Instance.SetLuckSystem(luck != null && luck == "enabled");

            return authenticationType;
        }

        public ChainStrikeConfigManager(AbstractDataProvider provider)
        {
            _provider = provider;
            Instance = this;
        }

        public void SetLocalKey(string key)
        {
            authServerKey = key;
            _exchangeType = AuthExchangeType.LOCAL_KEY;
        }

        public void SetAuthServerKey(string key)
        {
            authServerKey = key;
            _exchangeType = AuthExchangeType.PRE_SHARED_KEY;
        }

        public void SetAuthServerURL(string url)
        {
            authServerURL = url;
            _exchangeType = AuthExchangeType.TOKEN_EXCHANGE;
        }

        public void SetSecretKey(string key)
        {
            _secretKey = key;
        }

        public void SetChatKey(string key)
        {
            _chatKey = key;
        }

        public void SetAdminKey(string key)
        {
            _adminKey = key;
        }

        public void SetLuckSystem(bool enabled)
        {
            LuckSystemEnabled = enabled;
        }

        public void Shutdown()
        {
            _provider.Shutdown();
        }
    }
}
