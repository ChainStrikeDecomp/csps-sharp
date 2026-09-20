using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SellCharacter : GenericHandler<SellCharacterRequest, SellCharacterResponse>
    {
        public override AbstractResponse<SellCharacterResponse> HandleRequest(AbstractRequest<SellCharacterRequest> request, AbstractDataProvider provider)
        {
            var result = new SellCharacterResponse();

            var playerData = UserManager.GetGameUserByUserID(request.Token.User_Id, provider);
            var allCharacters = CharacterManager.GetCharacters(request.Token.User_Id, provider);

            var totalGold = 0;
            foreach (var uid in request.Data.Params.CharUidList)
            {
                var targetCharacter = allCharacters.FirstOrDefault(x => x.UID == uid);
                if (targetCharacter == null)
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                    };
                }

                if (targetCharacter.LobbyCharNum != 0)
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                    };
                }

                if (targetCharacter.UID == playerData.Representative)
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                    };
                }

                if (targetCharacter.IsLock != 0)
                {
                    return new()
                    {
                        ErrorCode = (int)ESERVER_ERROR_CUSTOM_ACTION_AND_RESTART.GAME_DATA_NOT_EXIST
                    };
                }

                EquipmentManager.UnequipEquipment(request.Token.User_Id, targetCharacter.UID, provider);
                CharacterManager.UnequipCostume(request.Token.User_Id, targetCharacter.UID, provider);

                var characterData = CSVManager.Characters[targetCharacter.ID];
                var characterGradeData = CSVManager.CharacterGrades.First(x => x.NaturalGrade == characterData.naturalGrade && x.CurrentGrade == characterData.currentGrade && x.AttackRange == characterData.attackRange);
                totalGold += characterGradeData.sellValue;

                CharacterManager.RemoveCharacter(request.Token.User_Id, targetCharacter.UID, provider);
            }

            ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_GOLD, totalGold, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}