using CSPS.Data.DBO;
using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class ItemManager
    {
        public static List<ItemInfo> GetItemsByUserID(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<ItemInfo>($"SELECT * FROM items WHERE user_id = {provider.Parameter}", userID);
        }

        public static GoodsInfo GetGoodsByUserID(long userID, AbstractDataProvider provider)
        {
            var goods = provider.ExecuteQuery<GoodsInfo>($"SELECT * FROM goods WHERE user_id = {provider.Parameter}", userID);
            if (goods.Count != 1)
            {
                return null;
            }
            return goods[0];
        }

        public static int GetGoodsCountByType(long userID, int itemID, AbstractDataProvider provider)
        {
            var itemName = CSPSUtil.MakeGoodsName(itemID);
            var goods = provider.ExecuteQuery<GoodsCount>($"SELECT {itemName} AS count FROM goods WHERE user_id = {provider.Parameter}", userID);
            if (goods.Count != 1)
            {
                return 0;
            }
            return goods[0].Count;
        }

        public static int GetTotalGoldCount(long userID, AbstractDataProvider provider)
        {
            var goods = GetGoodsByUserID(userID, provider);
            return goods.Gold + goods.GoldFree;
        }

        public static void SubtractTotalGold(long userID, int amount, AbstractDataProvider provider)
        {
            var goods = GetGoodsByUserID(userID, provider);
            if (goods.GoldFree > 0)
            {
                var takeAmount = Math.Min(goods.GoldFree, amount);
                provider.ExecuteQueryNoResult($"UPDATE goods SET gold_free = gold_free - {provider.Parameter} WHERE user_id = {provider.Parameter}", takeAmount, userID);
                amount -= takeAmount;
            }
            if (amount > 0)
            {
                provider.ExecuteQueryNoResult($"UPDATE goods SET gold = gold - {provider.Parameter} WHERE user_id = {provider.Parameter}", amount, userID);
            }

            // update both daily AND overall quests.
            QuestManager.AddDailyQuestProgressWithType(userID, amount, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_USE_GOLD
            );
            QuestManager.AddQuestProgressWithType(userID, amount, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_USE_GOLD
            );
        }

        public static int GetTotalElyonCount(long userID, AbstractDataProvider provider)
        {
            var goods = GetGoodsByUserID(userID, provider);
            return goods.Elyon + goods.ElyonFree;
        }

        public static void SubtractTotalElyon(long userID, int amount, AbstractDataProvider provider)
        {
            var goods = GetGoodsByUserID(userID, provider);
            if (goods.ElyonFree > 0)
            {
                var takeAmount = Math.Min(goods.ElyonFree, amount);
                provider.ExecuteQueryNoResult($"UPDATE goods SET elyon_free = elyon_free - {provider.Parameter} WHERE user_id = {provider.Parameter}", takeAmount, userID);
                amount -= takeAmount;
            }
            if (amount > 0)
            {
                provider.ExecuteQueryNoResult($"UPDATE goods SET elyon = elyon - {provider.Parameter} WHERE user_id = {provider.Parameter}", amount, userID);
            }
        }

        public static void CreateItem(long userID, int itemID, AbstractDataProvider provider)
        {
            provider.Insert("items", new ItemInfo()
            {
                UserId = userID,
                ItemId = itemID
            });
        }

        public static void UpdateItem(long userID, int itemID, int count, AbstractDataProvider provider)
        {
            var items = GetItemsByUserID(userID, provider);
            if (!items.Any(x => x.ItemId == itemID))
            {
                if (count < 0)
                {
                    throw new Exception($"Tried to claim negative items with ID {itemID} for user {userID}!");
                }
                CreateItem(userID, itemID, provider);
            }
            provider.ExecuteQueryNoResult($"UPDATE items SET count = count + {provider.Parameter} WHERE user_id = {provider.Parameter} AND item_id = {provider.Parameter}", count, userID, itemID);
        }

        public static void CreateSummonPoints(long userID, AbstractDataProvider provider)
        {
            provider.Insert("summon_data", new SummonDataInfo() { UserID = userID });
        }

        public static void CreateGoods(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            provider.Insert("goods", new GoodsInfo() { UserID = userID, UpdateTime = timestamp });
        }

        public static void UpdateGoods(long userID, int itemID, int count, AbstractDataProvider provider)
        {
            var itemName = CSPSUtil.MakeGoodsName(itemID);
            provider.ExecuteQueryNoResult($"UPDATE goods SET {itemName} = {itemName} + {provider.Parameter} WHERE user_id = {provider.Parameter}", count, userID);

            if (itemID == ItemConstants.GOODS_PVE_TICKET && count < 0)
            {
                // update both daily AND overall quests.
                QuestManager.AddDailyQuestProgressWithType(userID, -1 * count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USE_SHOES
                );
                QuestManager.AddQuestProgressWithType(userID, -1 * count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USE_SHOES
                );
            }
        }

        public static List<FreeSummonInfo> GetFreeSummonList(long userID, AbstractDataProvider provider)
        {
            return provider.ExecuteQuery<FreeSummonInfo>($"SELECT * FROM free_summon WHERE user_id = {provider.Parameter}", userID);
        }

        public static FreeSummonInfo GetFreeSummonDetails(long userID, int summonID, AbstractDataProvider provider)
        {
            var results = provider.ExecuteQuery<FreeSummonInfo>($"SELECT * FROM free_summon WHERE user_id = {provider.Parameter} AND summon_id = {provider.Parameter}", userID, summonID);
            if (results.Count == 0) return new();
            return results[0];
        }

        public static long UpdateFreeSummonTime(long userID, int summonID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.ToShortTimestamp(CSPSUtil.GetTomorrowTimestamp());
            var details = GetFreeSummonDetails(userID, summonID, provider);
            if (details.NextFreeSummonTime == 0)
            {
                provider.Insert("free_summon", new FreeSummonInfo() { UserID = userID, SummonId = summonID, NextFreeSummonTime = timestamp });
            }
            else
            {
                provider.ExecuteQueryNoResult($"UPDATE free_summon SET next_free_summon_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND summon_id = {provider.Parameter}", timestamp, userID, summonID);
            }
            return timestamp;
        }

        public static void CheckUpdateGoodsByTimestamp(long userID, AbstractDataProvider provider)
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