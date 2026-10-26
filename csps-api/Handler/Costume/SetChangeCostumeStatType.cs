using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetChangeCostumeStatType : GenericHandler<SetChangeCostumeStatTypeRequest, SetChangeCostumeStatTypeResponse>
    {
        public override async Task<AbstractResponse<SetChangeCostumeStatTypeResponse>> HandleRequest(AbstractRequest<SetChangeCostumeStatTypeRequest> request, AbstractDataProvider provider)
        {
            var result = new SetChangeCostumeStatTypeResponse();

            var costumeData = await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider);
            if (costumeData == null || costumeData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume with ID {request.Data.Params.CostumeUid} is not owned by current player."
                };
            }

            if (!new int[] { 2, 4, 6, 8 }.Contains(request.Data.Params.ChangeStatType))
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume visibility can only be set to 2, 4, 6, or 8."
                };
            }

            if (costumeData.ChangeCount != 0)
            {
                var cost = CSVManager.GameData[(GameConstants.GAME_DATA_COSTUME_CHANGE_STAT_COST, 0)].value01;
                var moonstoneCount = await ItemManager.GetTotalElyonCount(request.Token.User_Id, provider);
                if (moonstoneCount < cost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Not enough moonstones to change costume stats ({moonstoneCount} / {cost})."
                    };
                }

                await ItemManager.SubtractTotalElyon(request.Token.User_Id, cost, provider);
            }

            await EquipmentManager.SetCostumeStatType(request.Data.Params.CostumeUid, request.Data.Params.ChangeStatType, provider);
            costumeData.StatType = request.Data.Params.ChangeStatType;
            result.CostumeObj = CharacterCostumeObj.FromCostumeInfo(costumeData);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}