namespace CSPS.Data.DBO
{
    public class BattleDeckInfo
    {
        public long UserID { get; set; }
        public int UID { get; set; }
        public int Type { get; set; }
        public int XLocation { get; set; }
        public int YLocation { get; set; }
        public int IsLeader { get; set; }
    }
}