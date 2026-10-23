using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class AbstractResponse<T> where T : GenericResponseParams, new()
    {
        public long UserID { get; set; } = 0;
        public int ErrorCode { get; set; } = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK;
        public string ErrorMessage { get; set; } = string.Empty;
        public long ServerTick { get => CSPSUtil.GetTimestamp(); }

        // TODO: dungeon_enter_limit_list, shop_list
        public GoodsInfo Goods { get; set; } = null;
        public List<QuestProgressObj>? QuestAchievementUpdateList { get; set; } = null;
        public List<QuestProgressObj>? DailyQuestUpdateList { get; set; } = null;
        public T Result { get; set; }
    }

    public class GenericResponseParams { }

    public class ErrorResponse : GenericResponseParams
    {
        public string CustomMessage { get; set; }
    }

    public class DefaultResponse : GenericResponseParams { }
}