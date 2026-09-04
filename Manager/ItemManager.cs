using CSPS.Data.DBO;
using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class ItemManager
    {
        public static List<ItemInfo> GetItemsByUserID(int userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<ItemInfo>($"SELECT * FROM items WHERE user_id = {provider.Parameter}", userID);
        }

        public static GoodsInfo GetGoodsByUserID(int userID, AbstractDataProvider provider)
        {
            var goods = provider.ExecuteQuery<GoodsInfo>($"SELECT * FROM goods WHERE user_id = {provider.Parameter}", userID);
            if (goods.Count != 1)
            {
                return null;
            }
            return goods[0];
        }

        public static int GetGoodsCountByType(int userID, int itemID, AbstractDataProvider provider)
        {
            var itemName = CSVManager.Goods[itemID].name;
            var goods = provider.ExecuteQuery<GoodsCount>($"SELECT {itemName} AS count FROM goods WHERE user_id = {provider.Parameter}", userID);
            if (goods.Count != 1)
            {
                return 0;
            }
            return goods[0].Count;
        }

        public static void CreateItem(int userID, int itemID, AbstractDataProvider provider)
        {
            provider.Insert("items", new ItemInfo()
            {
                UserId = userID,
                ItemId = itemID
            });
        }

        public static void UpdateItem(int userID, int itemID, int count, AbstractDataProvider provider)
        {
            var items = GetItemsByUserID(userID, provider);
            if (!items.Any(x => x.ItemId == itemID)) CreateItem(userID, itemID, provider);
            provider.ExecuteQueryNoResult($"UPDATE items SET count = count + {provider.Parameter} WHERE user_id = {provider.Parameter} AND item_id = {provider.Parameter}", count, userID, itemID);
        }

        public static void CreateSummonPoints(int userID, AbstractDataProvider provider)
        {
            provider.Insert("summon_points", new SummonPointsInfo() { UserID = userID });
        }

        public static void CreateGoods(int userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            provider.Insert("goods", new GoodsInfo() { UserID = userID, UpdateTime = timestamp });
        }

        public static void UpdateGoods(int userID, int itemID, int count, AbstractDataProvider provider)
        {
            var itemName = CSPSUtil.MakeGoodsName(itemID);
            provider.ExecuteQueryNoResult($"UPDATE goods SET {itemName} = {itemName} + {provider.Parameter} WHERE user_id = {provider.Parameter}", count, userID);
        }

        public static void CheckUpdateGoodsByTimestamp(int userID, AbstractDataProvider provider)
        {
            var userGoods = GetGoodsByUserID(userID, provider);
            var userInfo = UserManager.GetGameUserByUserID(userID, provider);
            var userLevel = CSVManager.UserLevels[userInfo.Level];

            var pveTicketInterval = CSVManager.GameData[(GameConstants.GAME_DATA_PVE_TICKET_INTERVAL, 0)].value01;
            var pvpTicketInterval = CSVManager.GameData[(GameConstants.GAME_DATA_PVP_TICKET_INTERVAL, 0)].value01;

            var timestamp = CSPSUtil.GetShortTimestamp();

            // 3 step process.
            // 1. if a calculation time exists, grant any tickets which have been gained and update the calculation time.
            // 2. if the max tickets has been reached, reset the calculation time to 0.
            // 3. if the total tickets is below max tickets and calculation time is 0, set current time as calculation time.

            // check PvE tickets
            if (userGoods.PveCalculationTime != 0 && timestamp >= (userGoods.PveCalculationTime + pveTicketInterval))
            {
                var totalGranted = (int)((timestamp - userGoods.PveCalculationTime) / pveTicketInterval);
                var totalCount = Math.Min(userGoods.PveTicket + totalGranted, userLevel.maxPveTickets);
                var newInterval = userGoods.PveCalculationTime + (pveTicketInterval * totalGranted);
                provider.ExecuteQueryNoResult($"UPDATE goods SET pve_ticket = {provider.Parameter}, pve_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", totalCount, newInterval, userID);
                userGoods.PveTicket = totalCount;
            }

            if (userGoods.PveTicket == userLevel.maxPveTickets && userGoods.PveCalculationTime != 0)
            {
                provider.ExecuteQueryNoResult($"UPDATE goods SET pve_calculation_time = 0 WHERE user_id = {provider.Parameter}", userID);
            }

            if (userGoods.PveTicket < userLevel.maxPveTickets && userGoods.PveCalculationTime == 0)
            {
                provider.ExecuteQueryNoResult($"UPDATE goods SET pve_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", timestamp, userID);
            }

            // check PvP tickets
            if (userGoods.PvpCalculationTime != 0 && timestamp >= (userGoods.PvpCalculationTime + pvpTicketInterval))
            {
                var totalGranted = (int)((timestamp - userGoods.PvpCalculationTime) / pvpTicketInterval);
                var totalCount = Math.Min(userGoods.PvpTicket + totalGranted, userLevel.maxPvpTickets);
                var newInterval = userGoods.PvpCalculationTime + (pvpTicketInterval * totalGranted);
                provider.ExecuteQueryNoResult($"UPDATE goods SET pvp_ticket = {provider.Parameter}, pvp_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", totalCount, newInterval, userID);
                userGoods.PvpTicket = totalCount;
            }

            if (userGoods.PvpTicket == userLevel.maxPvpTickets && userGoods.PvpCalculationTime != 0)
            {
                provider.ExecuteQueryNoResult($"UPDATE goods SET pvp_calculation_time = 0 WHERE user_id = {provider.Parameter}", userID);
            }

            if (userGoods.PvpTicket < userLevel.maxPvpTickets && userGoods.PvpCalculationTime == 0)
            {
                provider.ExecuteQueryNoResult($"UPDATE goods SET pvp_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", timestamp, userID);
            }
        }
    }
}