using System.Collections.Generic;

namespace CSPS.Data.DBO
{
    public class MailInfo
    {
        public int Id { get; set; }
        public long UserId { get; set; }
        public string DescriptionId { get; set; }
        public string Message { get; set; }
        public int ItemId { get; set; }
        public int GoodsType { get; set; }
        public int Count { get; set; }
        public int State { get; set; }
        public long SenderId { get; set; }
        public int MailType { get; set; }
        public long LimitTime { get; set; }
        public int ShopId { get; set; }
    }
}