using CSPS.Manager;

namespace CSPS
{
    public class CSPSUtil
    {
        private static readonly Random _rand = new Random();

        public static ChainStrike.RequestType RequestTypeFromString(string api)
        {
            return api switch
            {
                "CheckPatch" => ChainStrike.RequestType.CheckPatch,
                "Login" => ChainStrike.RequestType.Login,
                "GetAuthServer" => ChainStrike.RequestType.GetAuthServer,
                _ => ChainStrike.RequestType.NoneType
            };
        }

        public static T GetRandomItem<T>(IEnumerable<T> items, Func<T, double> weightSelector)
        {
            double roll = _rand.NextDouble() * items.Sum(weightSelector);
            double sum = 0;

            return items.First(item => (sum += weightSelector(item)) >= roll);
        }

        public static bool RandomChoice(int weight) => (_rand.NextDouble() * 100) <= weight;

        public static long GetTimestamp() => (DateTime.UtcNow - DateTime.UnixEpoch).Ticks;

        public static long GetTimestamp(DateTime time) => (time - DateTime.UnixEpoch).Ticks;

        public static long GetMidnightTimestamp() => (DateTime.UtcNow.Date - DateTime.UnixEpoch).Ticks;

        public static int GetShortTimestamp() => (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public static string MakeGoodsName(int itemID)
        {
            var goodsName = CSVManager.Goods[itemID].name;
            if (itemID == 30)
            {
                goodsName = "fourstar_summon_ticket";
            }
            else if (itemID == 43)
            {
                goodsName = "fivestar_select_summon_ticket";
            }
            else if (itemID == 52)
            {
                goodsName = "fourstar_select_summon_ticket";
            }

            return goodsName;
        }
    }
}