using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCostumeVisible : GenericHandler<SetCostumeVisibleRequest, SetCostumeVisibleResponse>
    {
        public override async Task<AbstractResponse<SetCostumeVisibleResponse>> HandleRequest(AbstractRequest<SetCostumeVisibleRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCostumeVisibleResponse();

            var costumeData = await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider);
            if (costumeData == null || costumeData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume with ID {request.Data.Params.CostumeUid} is not owned by current player."
                };
            }

            if (request.Data.Params.VisibleType < 0 || request.Data.Params.VisibleType > 2)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume visibility can only be set to 0, 1, or 2."
                };
            }

            await EquipmentManager.SetCostumeVisibleStatus(request.Data.Params.CostumeUid, request.Data.Params.VisibleType, provider);
            costumeData.Visible = request.Data.Params.VisibleType;
            result.CostumeObj = CharacterCostumeObj.FromCostumeInfo(costumeData);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}