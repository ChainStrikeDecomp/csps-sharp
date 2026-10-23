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
        public override AbstractResponse<SetCharAwakenResponse> HandleRequest(AbstractRequest<SetCharAwakenRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharAwakenResponse();

            // check the character is owned
            var character = CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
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
            var gradeData = CSVManager.CharacterGrades.First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange);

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
            var items = ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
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
                ItemManager.UpdateItem(request.Token.User_Id, material.materialType, -material.materialValue, provider);
            }

            // claim gold
            var goldOwned = ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < gradeData.awakenGoldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this character ({goldOwned} / {gradeData.awakenGoldCost})."
                };
            }
            ItemManager.SubtractTotalGold(request.Token.User_Id, gradeData.awakenGoldCost, provider);

            // update character awakening state
            var nextTable = characterData.upgradeId;
            CharacterManager.SetCharacterAwakened(request.Data.Params.Uid, nextTable, provider);

            character = CharacterManager.GetCharacterByID(request.Data.Params.Uid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            result.Char = CharacterObj.FromCharacterInfo(character);

            var gameUser = UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            result.UserInfo = new CombinedUserInfo(UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);

            QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_AWAKEN_GUARDIAN
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}