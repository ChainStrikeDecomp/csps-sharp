using System.Collections.Generic;

namespace CSPS.Data.Game
{
    public class MailBoxObj
    {
        public int Idx { get; set; }
        // description table ID
        public string MsgId { get; set; }
        // standard string message
        public string? Msg { get; set; }
        public long UserId { get; set; }
        public int ItemId { get; set; }
        // EGAME_GOODS_TYPE
        public int ItemType { get; set; }
        public int ItemCount { get; set; }
        public int State { get; set; }
        public long SenderId { get; set; }
        // GameDefine.MAIL_TYPE
        public int? MailType { get; set; }
        public string SenderNickname { get; set; }
        public long MailLimitTime { get; set; }
        public int? SenderRepresentativeId { get; set; }
        public int? ShopId { get; set; }
        public int? RepresentativeCostumeId { get; set; }
    }
}