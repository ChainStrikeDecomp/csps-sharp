using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SellCharacter : GenericHandler<SellCharacterRequest, SellCharacterResponse>
    {
        public override async Task<AbstractResponse<SellCharacterResponse>> HandleRequest(AbstractRequest<SellCharacterRequest> request, AbstractDataProvider provider)
        {
            var result = new SellCharacterResponse();

            var playerData = await UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var allCharacters = await CharacterManager.GetCharacters(request.Token.User_Id, provider);

            var totalGold = 0;
            foreach (var uid in request.Data.Params.CharUidList)
            {
                var targetCharacter = allCharacters.FirstOrDefault(x => x.UID == uid);
                if (targetCharacter == null)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Character with ID {uid} is not owned by current player."
                    };
                }

                if (targetCharacter.LobbyAssignment != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Character with ID {uid} is assigned to lobby and must be removed first."
                    };
                }

                if (targetCharacter.UID == playerData.Representative)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Character with ID {uid} is assigned as representative and must be removed first."
                    };
                }

                if (targetCharacter.Locked)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Character with ID {uid} is locked and must be unlocked first."
                    };
                }

                await EquipmentManager.UnequipEquipment(request.Token.User_Id, targetCharacter.UID, provider);
                await CharacterManager.UnequipCharacterCostumes(request.Token.User_Id, targetCharacter.UID, provider);

                var characterData = CSVManager.Characters[targetCharacter.ID];
                var characterGradeData = CSVManager.CharacterGrades
                    .First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange && x.IsLegend == (characterData.legendType != 0));
                totalGold += characterGradeData.sellValue;

                await CharacterManager.RemoveCharacter(request.Token.User_Id, targetCharacter.UID, provider);
            }

            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_GOLD, totalGold, provider);

            return new()
            {
                ErrorCode = ResultConstants.RESULT_SUCCESS,
                Result = result
            };
        }
    }
}