using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetFloraAwaken : GenericHandler<SetFloraAwakenRequest, SetFloraAwakenResponse>
    {
        public override async Task<AbstractResponse<SetFloraAwakenResponse>> HandleRequest(AbstractRequest<SetFloraAwakenRequest> request, AbstractDataProvider provider)
        {
            var result = new SetFloraAwakenResponse();
            result.CharArray = new();

            // iterate through each character provided as input.
            var totalGoldRequired = 0;
            var totalMaterialsRequired = new Dictionary<int, int>();
            var characters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);
            foreach (var characterID in request.Data.Params.UidArray)
            {
                var character = characters.First(x => x.UID == characterID);
                if (character.OwnerID != request.Token.User_Id)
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
                if (characterData.groupId != GameConstants.FLORA_GROUP_ID)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Bulk awaken can only be used for Flora."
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
                foreach (var material in gradeData.awakenCost)
                {
                    totalMaterialsRequired.TryAdd(material.materialType, 0);
                    totalMaterialsRequired[material.materialType] += material.materialValue;
                }

                // claim gold
                totalGoldRequired += gradeData.awakenGoldCost;

                // update character awakening state
                var nextTable = characterData.upgradeId;
                await CharacterManager.SetCharacterAwakened(characterID, nextTable, provider);

                character = await CharacterManager.GetCharacterByID(characterID, provider);
                if (character == null || character.OwnerID != request.Token.User_Id)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = "Current player does not own the selected character."
                    };
                }

                result.CharArray.Add(RequestExtension.CharacterObjFromCharacterInfo(character));
            }

            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            foreach (var material in totalMaterialsRequired)
            {
                var ownedCount = items.Find(x => x.ItemId == material.Key);
                if (ownedCount == null || ownedCount.Count < material.Value)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to awaken this character ({(ownedCount != null ? ownedCount.Count : 0)} / {material.Value})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, material.Key, -material.Value, provider);
            }

            var goldOwned = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (goldOwned < totalGoldRequired)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to awaken this character ({goldOwned} / {totalGoldRequired})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, totalGoldRequired, provider);

            var gameUser = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            result.UserInfo = new CombinedUserInfo(await UserManager.GetHiveUser(gameUser.HiveID, provider), gameUser);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}