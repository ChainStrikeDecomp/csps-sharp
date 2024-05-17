using System;
using System.Collections.Generic;

namespace CSPS.Data.Response
{
    public abstract class AbstractResponse
    {
        public int ErrorCode { get; set; }

        public Dictionary<string, object> ToObject()
        {
            var result = new Dictionary<string, object>();

            if (ErrorCode == 0) ErrorCode = 200;

            result["error_code"] = ErrorCode;
            result["server_tick"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // TODO: goods, quest_achievement_update_list, dungeon_enter_limit_list, shop_list

            result["result"] = SpecificToObject();

            return result;
        }

        public abstract Dictionary<string, object> SpecificToObject();
    }
}