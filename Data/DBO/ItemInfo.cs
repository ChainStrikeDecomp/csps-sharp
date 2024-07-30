namespace CSPS.Data.DBO
{
    public class ItemInfo
    {
        public int UserId { get; set; }
        public int ItemId { get; set; }
        public int Count { get; set; } = 0;
    }

    public class SummonPointsInfo
    {
        public int UserID { get; set; }
        public int SummonPoint { get; set; } = 0;
        public int FivestarSelectPoint { get; set; } = 0;
        public int LegendaryCombinationSelectPoint { get; set; } = 0;
    }
}