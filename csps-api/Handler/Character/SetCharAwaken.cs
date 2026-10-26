using CSPS.Chat;
using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharAwaken : GenericHandler<SetCharAwakenRequest, SetCharAwakenResponse>
    {
        public override async Task<AbstractResponse<SetCharAwakenResponse>> HandleRequest(AbstractRequest<SetCharAwakenRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharAwakenResponse();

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

            // determine the awakening items required
            var characterData = CSVManager.Characters[character.ID];
            var gradeData = CSVManager.CharacterGrades
                .First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange && x.IsLegend == (characterData.legendType != 0));

            // check grade requirements before awakening.
            // Flora is permitted to awaken at all times.
            if (characterData.currentGrade < 6 && characterData.groupId != GameConstants.FLORA_GROUP_ID)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character must reach 6 star rank before awakening can proceed."
                };
            }

            if (characterData.awakened != 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character has already been awakened."
                };
            }

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            foreach (var material in gradeData.awakenCost)
            {
                var ownedCount = items.Find(x => x.ItemId == material.materialType);
                if (ownedCount == null || ownedCount.Count < material.materialValue)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to awaken this character ({(ownedCount != null ? ownedCount.Count : 0)} / {material.materialValue})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, material.materialType, -material.materialValue, provider);
            }

            // set legend awaken cost
            if (characterData.legendType != 0 && gradeData.legendAwakenSoulCost != 0)
            {
                var ownedCount = await ItemManager.GetGoodsCountByType(request.Token.User_Id, ItemConstants.GOODS_SOUL_STONE, provider);
                if (ownedCount < gradeData.legendAwakenSoulCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to awaken this character ({ownedCount} / {gradeData.legendAwakenSoulCost})."
                    };
                }
                await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_SOUL_STONE, -1 * gradeData.legendAwakenSoulCost, provider);
            }

            // claim gold
            var goldOwned = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < gradeData.awakenGoldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this character ({goldOwned} / {gradeData.awakenGoldCost})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, gradeData.awakenGoldCost, provider);

            // update character awakening state
            var nextTable = characterData.upgradeId;
            await CharacterManager.SetCharacterAwakened(request.Data.Params.Uid, nextTable, provider);

            character = await CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            result.Char = RequestExtension.CharacterObjFromCharacterInfo(character);

            var gameUser = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            result.UserInfo = new CombinedUserInfo(await UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_AWAKEN_GUARDIAN
            );

            await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.CharAwaken, result.Char);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}