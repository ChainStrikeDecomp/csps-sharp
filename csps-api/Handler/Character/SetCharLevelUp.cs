using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Security.Cryptography;

namespace CSPS.Handler
{
    public class SetCharLevelUp : GenericHandler<SetCharLevelUpRequest, SetCharLevelUpResponse>
    {
        public override async Task<AbstractResponse<SetCharLevelUpResponse>> HandleRequest(AbstractRequest<SetCharLevelUpRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharLevelUpResponse();

            // aggregate the input items, because for some reason it sends 1 ID for each count?
            var itemCounts = request.Data.Params.ItemList.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());

            // check the character is owned
            var character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            var totalGold = 0;
            var totalExp = 0;
            foreach(var item in itemCounts)
            {
                var ownedCount = items.Find(x => x.ItemId == item.Key);
                if (ownedCount == null || ownedCount.Count < item.Value)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to level up this character ({(ownedCount != null ? ownedCount.Count : 0)} / {item.Value})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, item.Key, -item.Value, provider);

                if (!CSVManager.LevelUpItems.TryGetValue(item.Key, out var itemData))
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Server does not have a definition for experience-granting item with ID {item.Key}."
                    };
                }

                totalGold += itemData.goldCost * item.Value;
                totalExp += itemData.expGained * item.Value;
            }

            // claim gold
            var goldOwned = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < totalGold)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this character ({goldOwned} / {totalGold})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, totalGold, provider);

            // grant experience/levels
            result.Char = await CSPSUtil.GrantCharacterExperience(request.Data.Params.Uid, totalExp, false, provider);

            await QuestManager.AddQuestProgressWithType(
                request.Token.User_Id, itemCounts.Sum(x => x.Value), provider,
                conditionMode: QuestConstants.QUEST_CONDITION_GUARDIAN_EXP_POTION_LEVEL_UP, includeEmptyType: true
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}