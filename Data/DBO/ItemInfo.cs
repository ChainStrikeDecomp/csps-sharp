namespace CSPS.Data.DBO
{
    public class ItemInfo
    {
        public long UserId { get; set; }
        public int ItemId { get; set; }
        public int Count { get; set; } = 0;
    }

    public class SummonDataInfo
    {
        public long UserID { get; set; }
        public int SummonPoint { get; set; } = 0;
        public int FivestarSelectPoint { get; set; } = 0;
        public int LegendaryCombinationSelectPoint { get; set; } = 0;
        public long FreeSummonTime { get; set; } = 0;
        public long LastFreeSummonTime { get; set; } = 0;
    }

    public class GoodsCount
    {
        public int Count { get; set; }
    }

    public class GoodsInfo
    {
        public long UserID { get; set; }
        public int Gold { get; set; } = 0;
        public int GoldFree { get; set; } = 300000;
        public int Elyon { get; set; } = 0;
        public int ElyonFree { get; set; } = 75;
        public int PvpTicket { get; set; } = 10;
        public int PveTicket { get; set; } = 30;
        public int NormalSummonTicket { get; set; } = 0;
        public int HighSummonTicket { get; set; } = 0;
        public int LegendSummonTicket { get; set; } = 0;
        public int ChallengeTicket { get; set; } = 0;
        public int HonorPoint { get; set; } = 0;
        public int FriendshipPoint { get; set; } = 0;
        public int RookSummonTicket { get; set; } = 0;
        public int BishopSummonTicket { get; set; } = 0;
        public int KingSummonTicket { get; set; } = 0;
        public int KnightSummonTicket { get; set; } = 0;
        public int QueenSummonTicket { get; set; } = 0;
        public int AncientSummonTicket { get; set; } = 0;
        public int FourstarSummonTicket { get; set; } = 0;
        public int FivestarSelectSummonTicket { get; set; } = 0;
        public int FourstarSelectSummonTicket { get; set; } = 0;
        public int LegendarySelectSummonTicket { get; set; } = 0;
        public int FriendPvpTicket { get; set; } = 30;
        public int RunePoint { get; set; } = 0;
        public int MysteryKey { get; set; } = 0;
        public int SealOfMoonlight { get; set; } = 0;
        public int SealOfFlame { get; set; } = 0;
        public int SealOfAqua { get; set; } = 0;
        public int SealOfPlant { get; set; } = 0;
        public int SealOfSun { get; set; } = 0;
        public int GuildCoin { get; set; } = 0;
        public int MoriaPiece { get; set; } = 0;
        public int EnergyOfDimension { get; set; } = 0;
        public int EnergyOfDimensionFree { get; set; } = 3;
        public int DimensionEnergyAttack { get; set; } = 2;
        public int PieceOfStar { get; set; } = 0;
        public int SoulStone { get; set; } = 0;
        public int KirkePiece { get; set; } = 0;
        public int LegendMoriaPiece { get; set; } = 0;
        public int EventGoodsType { get; set; } = 11;
        public int EventGoods { get; set; } = 0;
        public int BasicArenaRewardTicket { get; set; } = 0;
        public int EventArenaRewardTicket { get; set; } = 0;

        public long PvpCalculationTime { get; set; } = 0;
        public long PveCalculationTime { get; set; } = 0;
        public long FptCalculationTime { get; set; } = 0;
        public long BasicPvpTicketTime { get; set; } = 12000;
        public long EventPvpTicketTime { get; set; } = 12000;
        public long UpdateTime { get; set; } = 0;
    }
}