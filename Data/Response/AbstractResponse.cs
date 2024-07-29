using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public class AbstractResponse<T> where T : GenericResponseParams, new()
    {
        public int ErrorCode { get; set; } = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK;
        public long ServerTick { get => DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }

        // TODO: goods, quest_achievement_update_list, dungeon_enter_limit_list, shop_list
        public T Result { get; set; }
    }

    public class GenericResponseParams { }

    public class ErrorResponse : GenericResponseParams
    {
        public string ErrorMessage { get; set; }
    }
}