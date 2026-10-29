using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Manager;
using GenHTTP.Engine.Internal;
using GenHTTP.Modules.Layouting;
using System.Configuration;

namespace CSPS
{
    public class WebServer
    {
        public static async Task Main(string[] args)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            // global configurations
            var provider = ChainStrikeConfigManager.InitializeProvider();

            _ = new ChainStrike(provider);
            await ChainStrikeConfigManager.Provider.Connect();
            await provider.StartUpgrade();
            await Upgrader.UpgradeDatabase(provider);
            Console.WriteLine($"Initialized ChainStrike service using {provider.GetType().Name} provider.");

            var authenticationType = ChainStrikeConfigManager.InitializeConfiguration();
            Console.WriteLine($"Initialized authentication using {authenticationType} provider.");

            // start background tasks
            _ = Task.Run(ChainStrike.BackgroundTasks);

            // spawn chat server
            _ = Task.Run(ChatServer.RunChatServer);

            var patch = (await provider.ExecuteQuery<ServerPatch>("SELECT * FROM server_patch WHERE id IN (SELECT MAX(id) FROM server_patch);"))[0].PatchVersion;

            var (address, port) = APIService.GetGameServerConfig();
            var providers = AuthService.GetProviders();

            await ChatWebService.InitializeDatabase();

            AuthService.GetHiveUser = async (providerID) => {
                await using var transaction = await provider.StartTransaction();
                var result = await UserManager.CreateOrUpdateHiveProviderUser(providerID, transaction);
                await transaction.Commit();
                return result;
            };
            APIService.SendAcquire = ChatServer.AcquireMessage;

            var api = Layout.Create()
                .Add("/Game", APIService.GetGameCommLayout())
                .Add("/Report", new ReportHandler())
                .Add("/Bundles", await APIService.GetBundleLayout())
                .Add("/Chat", new ChatHandler())
                .Add("/Auth", new AuthHandler(providers));

            Console.WriteLine($"Will launch API service on {address}:{port}");
            await Host.Create()
                .Handler(api)
                .Development()
                .Bind(System.Net.IPAddress.Parse(address), ushort.Parse(port))
                .Console()
                .RunAsync();
        }
    }
}
