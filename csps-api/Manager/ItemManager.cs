using CSPS.Data.DBO;
using CSPS.Shared;
using System;
using System.Collections.Generic;

namespace CSPS.Manager
{
    public class ItemManager
    {
        public static async Task<List<ItemInfo>> GetItemsByUserID(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<ItemInfo>($"SELECT * FROM items WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<GoodsInfo> GetGoodsByUserID(long userID, AbstractDataProvider provider)
        {
            var goods = await provider.ExecuteQuery<GoodsInfo>($"SELECT * FROM goods WHERE user_id = {provider.Parameter}", userID);
            if (goods.Count != 1)
            {
                return null;
            }
            return goods[0];
        }

        public static async Task<int> GetGoodsCountByType(long userID, int itemID, AbstractDataProvider provider)
        {
            var itemName = CSPSUtil.MakeGoodsName(itemID);
            var goods = await provider.ExecuteQuery<DBCount>($"SELECT {itemName} AS count FROM goods WHERE user_id = {provider.Parameter}", userID);
            if (goods.Count != 1)
            {
                return 0;
            }
            return goods[0].Count;
        }

        public static async Task<int> GetTotalGoldCount(long userID, AbstractDataProvider provider)
        {
            var goods = await GetGoodsByUserID(userID, provider);
            return goods.Gold + goods.GoldFree;
        }

        public static async Task SubtractTotalGold(long userID, int amount, AbstractDataProvider provider)
        {
            var goods = await GetGoodsByUserID(userID, provider);
            if (goods.GoldFree > 0)
            {
                var takeAmount = Math.Min(goods.GoldFree, amount);
                await provider.ExecuteQueryNoResult($"UPDATE goods SET gold_free = gold_free - {provider.Parameter} WHERE user_id = {provider.Parameter}", takeAmount, userID);
                amount -= takeAmount;
            }
            if (amount > 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET gold = gold - {provider.Parameter} WHERE user_id = {provider.Parameter}", amount, userID);
            }

            await QuestManager.AddQuestProgressWithType(userID, amount, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_USE_GOLD
            );
        }

        public static async Task<int> GetTotalElyonCount(long userID, AbstractDataProvider provider)
        {
            var goods = await GetGoodsByUserID(userID, provider);
            return goods.Elyon + goods.ElyonFree;
        }

        public static async Task SubtractTotalElyon(long userID, int amount, AbstractDataProvider provider)
        {
            var goods = await GetGoodsByUserID(userID, provider);
            if (goods.ElyonFree > 0)
            {
                var takeAmount = Math.Min(goods.ElyonFree, amount);
                await provider.ExecuteQueryNoResult($"UPDATE goods SET elyon_free = elyon_free - {provider.Parameter} WHERE user_id = {provider.Parameter}", takeAmount, userID);
                amount -= takeAmount;
            }
            if (amount > 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET elyon = elyon - {provider.Parameter} WHERE user_id = {provider.Parameter}", amount, userID);
            }

            await QuestManager.AddQuestProgressWithType(userID, amount, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_USE_MOONSTONES
            );
        }

        public static async Task<int> GetTotalBossEnergy(long userID, AbstractDataProvider provider)
        {
            var goods = await GetGoodsByUserID(userID, provider);
            return goods.EnergyOfDimension + goods.EnergyOfDimensionFree;
        }

        public static async Task SubtractTotalBossEnergy(long userID, int amount, AbstractDataProvider provider)
        {
            var goods = await GetGoodsByUserID(userID, provider);
            if (goods.EnergyOfDimensionFree > 0)
            {
                var takeAmount = Math.Min(goods.EnergyOfDimensionFree, amount);
                await provider.ExecuteQueryNoResult($"UPDATE goods SET energy_of_dimension_free = energy_of_dimension_free - {provider.Parameter} WHERE user_id = {provider.Parameter}", takeAmount, userID);
                amount -= takeAmount;
            }
            if (amount > 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET energy_of_dimension = energy_of_dimension - {provider.Parameter} WHERE user_id = {provider.Parameter}", amount, userID);
            }
        }

        public static async Task CreateItem(long userID, int itemID, AbstractDataProvider provider)
        {
            await provider.Insert("items", new ItemInfo()
            {
                UserId = userID,
                ItemId = itemID
            });
        }

        public static async Task UpdateItem(long userID, int itemID, int count, AbstractDataProvider provider)
        {
            var items = await GetItemsByUserID(userID, provider);
            if (!items.Any(x => x.ItemId == itemID))
            {
                if (count < 0)
                {
                    throw new Exception($"Tried to claim negative items with ID {itemID} for user {userID}!");
                }
                await CreateItem(userID, itemID, provider);
            }
            await provider.ExecuteQueryNoResult($"UPDATE items SET count = count + {provider.Parameter} WHERE user_id = {provider.Parameter} AND item_id = {provider.Parameter}", count, userID, itemID);
        }

        public static async Task CreateSummonPoints(long userID, AbstractDataProvider provider)
        {
            await provider.Insert("summon_data", new SummonDataInfo() { UserID = userID });
        }

        public static async Task CreateGoods(long userID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.GetTimestamp();
            await provider.Insert("goods", new GoodsInfo() { UserID = userID, UpdateTime = timestamp });
        }

        public static async Task UpdateGoods(long userID, int itemID, int count, AbstractDataProvider provider)
        {
            var itemName = CSPSUtil.MakeGoodsName(itemID);
            await provider.ExecuteQueryNoResult($"UPDATE goods SET {itemName} = {itemName} + {provider.Parameter} WHERE user_id = {provider.Parameter}", count, userID);

            if (itemID == ItemConstants.GOODS_PVE_TICKET && count < 0)
            {
                await QuestManager.AddQuestProgressWithType(userID, -1 * count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USE_SHOES
                );
            }
            else if (itemID == ItemConstants.GOODS_FRIENDSHIP_POINT && count < 0)
            {
                await QuestManager.AddQuestProgressWithType(userID, -1 * count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USE_FP
                );
            }
            else if (itemID == ItemConstants.GOODS_HONOR_POINT && count > 0)
            {
                await QuestManager.AddQuestProgressWithType(userID, count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_ACQUIRE_GP
                );
            }
            else if (itemID == ItemConstants.GOODS_ANCIENT_RUNE_TICKET && count > 0)
            {
                await QuestManager.AddQuestProgressWithType(userID, count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_ACQUIRE_ANCIENT_RUNE_PIECES
                );
            }
            else if (itemID == ItemConstants.GOODS_HONOR_POINT && count < 0)
            {
                await QuestManager.AddQuestProgressWithType(userID, -1 * count, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_USE_GLORY_POINTS
                );
            }
        }

        public static async Task<List<FreeSummonInfo>> GetFreeSummonList(long userID, AbstractDataProvider provider)
        {
            return await provider.ExecuteQuery<FreeSummonInfo>($"SELECT * FROM free_summon WHERE user_id = {provider.Parameter}", userID);
        }

        public static async Task<FreeSummonInfo> GetFreeSummonDetails(long userID, int summonID, AbstractDataProvider provider)
        {
            var results = await provider.ExecuteQuery<FreeSummonInfo>($"SELECT * FROM free_summon WHERE user_id = {provider.Parameter} AND summon_id = {provider.Parameter}", userID, summonID);
            if (results.Count == 0) return new();
            return results[0];
        }

        public static async Task<long> UpdateFreeSummonTime(long userID, int summonID, AbstractDataProvider provider)
        {
            var timestamp = CSPSUtil.ToShortTimestamp(CSPSUtil.GetTomorrowTimestamp());
            var details = await GetFreeSummonDetails(userID, summonID, provider);
            if (details.NextFreeSummonTime == 0)
            {
                await provider.Insert("free_summon", new FreeSummonInfo() { UserID = userID, SummonId = summonID, NextFreeSummonTime = timestamp });
            }
            else
            {
                await provider.ExecuteQueryNoResult($"UPDATE free_summon SET next_free_summon_time = {provider.Parameter} WHERE user_id = {provider.Parameter} AND summon_id = {provider.Parameter}", timestamp, userID, summonID);
            }
            return timestamp;
        }

        public static async Task CheckUpdateGoodsByTimestamp(long userID, AbstractDataProvider _provider)
        {
            await using var provider = await _provider.StartTransaction();

            var userGoods = await GetGoodsByUserID(userID, provider);
            var userInfo = await UserManager.GetGameUserByUserID(userID, provider);
            var userLevel = CSVManager.UserLevels[userInfo.Level];

            var pveTicketInterval = CSVManager.GameData[(GameConstants.GAME_DATA_PVE_TICKET_INTERVAL, 0)].value01;
            var pvpTicketInterval = CSVManager.GameData[(GameConstants.GAME_DATA_PVP_TICKET_INTERVAL, 0)].value01;

            var timestamp = CSPSUtil.GetShortTimestamp();

            // 3 step process.
            // 1. if a calculation time exists, grant any tickets which have been gained and update the calculation time.
            // 2. if the max tickets has been reached, reset the calculation time to 0.
            // 3. if the total tickets is below max tickets and calculation time is 0, set current time as calculation time.

            // check PvE tickets
            if (userGoods.PveCalculationTime != 0 && timestamp >= (userGoods.PveCalculationTime + pveTicketInterval) && userGoods.PveTicket < userLevel.maxPveTickets)
            {
                var totalGranted = (int)((timestamp - userGoods.PveCalculationTime) / pveTicketInterval);
                var totalCount = Math.Min(userGoods.PveTicket + totalGranted, userLevel.maxPveTickets);
                var newInterval = userGoods.PveCalculationTime + (pveTicketInterval * totalGranted);
                await provider.ExecuteQueryNoResult($"UPDATE goods SET pve_ticket = {provider.Parameter}, pve_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", totalCount, newInterval, userID);
                userGoods.PveTicket = totalCount;
            }

            if (userGoods.PveTicket >= userLevel.maxPveTickets && userGoods.PveCalculationTime != 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET pve_calculation_time = 0 WHERE user_id = {provider.Parameter}", userID);
            }

            if (userGoods.PveTicket < userLevel.maxPveTickets && userGoods.PveCalculationTime == 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET pve_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", timestamp, userID);
            }

            // check PvP tickets
            if (userGoods.PvpCalculationTime != 0 && timestamp >= (userGoods.PvpCalculationTime + pvpTicketInterval) && userGoods.PvpTicket < userLevel.maxPvpTickets)
            {
                var totalGranted = (int)((timestamp - userGoods.PvpCalculationTime) / pvpTicketInterval);
                var totalCount = Math.Min(userGoods.PvpTicket + totalGranted, userLevel.maxPvpTickets);
                var newInterval = userGoods.PvpCalculationTime + (pvpTicketInterval * totalGranted);
                await provider.ExecuteQueryNoResult($"UPDATE goods SET pvp_ticket = {provider.Parameter}, pvp_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", totalCount, newInterval, userID);
                userGoods.PvpTicket = totalCount;
            }

            if (userGoods.PvpTicket >= userLevel.maxPvpTickets && userGoods.PvpCalculationTime != 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET pvp_calculation_time = 0 WHERE user_id = {provider.Parameter}", userID);
            }

            if (userGoods.PvpTicket < userLevel.maxPvpTickets && userGoods.PvpCalculationTime == 0)
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET pvp_calculation_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", timestamp, userID);
            }

            // tickets for High dungeons
            if (userGoods.MysteryKey < ItemConstants.MAX_MYSTERY_KEY && userGoods.UpdateTime < CSPSUtil.GetMidnightTimestamp())
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET mystery_key = {ItemConstants.MAX_MYSTERY_KEY}, update_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", CSPSUtil.GetTimestamp(), userID);
            }

            // World Boss tickets
            if (userGoods.EnergyOfDimension < ItemConstants.MAX_ENERGY_DIMENSION && userGoods.UpdateTime < CSPSUtil.GetMidnightTimestamp())
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET energy_of_dimension = {ItemConstants.MAX_ENERGY_DIMENSION}, update_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", CSPSUtil.GetTimestamp(), userID);
            }

            if (userGoods.DimensionEnergyAttack < ItemConstants.MAX_ENERGY_DIMENSION_ATTACK && userGoods.UpdateTime < CSPSUtil.GetMidnightTimestamp())
            {
                await provider.ExecuteQueryNoResult($"UPDATE goods SET dimension_energy_attack = {ItemConstants.MAX_ENERGY_DIMENSION_ATTACK}, update_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", CSPSUtil.GetTimestamp(), userID);
            }

            await provider.ExecuteQueryNoResult($"UPDATE goods SET update_time = {provider.Parameter} WHERE user_id = {provider.Parameter}", CSPSUtil.GetTimestamp(), userID);
            await provider.Commit();
        }
    }
}