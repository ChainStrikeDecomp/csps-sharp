using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetChangeCharRangeStat : GenericHandler<SetChangeCharRangeStatRequest, SetChangeCharRangeStatResponse>
    {
        public override async Task<AbstractResponse<SetChangeCharRangeStatResponse>> HandleRequest(AbstractRequest<SetChangeCharRangeStatRequest> request, AbstractDataProvider provider)
        {
            var result = new SetChangeCharRangeStatResponse();

            var character = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
            if (character == null || character.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "Current player does not own the selected character."
                };
            }

            if (character.StatType != 0)
            {
                var cost = CSVManager.GameData[(GameConstants.GAME_DATA_CHANGE_STAT_COST, 0)].value01;
                var moonstoneCount = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                if (moonstoneCount < cost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Not enough moonstones to change character stats ({moonstoneCount} / {cost})."
                    };
                }

                await ItemManager.SubtractTotalElyon(request.Token.User_Id, cost, provider);
            }

            await CharacterManager.SetCharacterStatType(request.Data.Params.CharUid, request.Data.Params.ChangeStatId, provider);
            character.StatType = request.Data.Params.ChangeStatId;
            result.CharObj = RequestExtension.CharacterObjFromCharacterInfo(character);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}