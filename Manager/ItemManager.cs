using CSPS.Data.DBO;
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
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            provider.Insert("goods", new GoodsInfo() { UserID = userID, UpdateTime = timestamp });
        }

        public static void UpdateGoods(int userID, int itemID, int count, AbstractDataProvider provider)
        {
            var itemName = CSVManager.Goods[itemID].name;
            provider.ExecuteQueryNoResult($"UPDATE goods SET {itemName} = {itemName} + {provider.Parameter} WHERE user_id = {provider.Parameter}", count, userID);
        }
    }
}