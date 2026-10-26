using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCostumeLock : GenericHandler<SetCostumeLockRequest, SetCostumeLockResponse>
    {
        public override async Task<AbstractResponse<SetCostumeLockResponse>> HandleRequest(AbstractRequest<SetCostumeLockRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCostumeLockResponse();

            var costumeData = await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider);
            if (costumeData == null || costumeData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume with ID {request.Data.Params.CostumeUid} is not owned by current player."
                };
            }

            var targetLock = !costumeData.Locked;
            await EquipmentManager.SetCostumeLockStatus(request.Data.Params.CostumeUid, targetLock, provider);
            costumeData.Locked = targetLock;
            result.CostumeObj = CharacterCostumeObj.FromCostumeInfo(costumeData);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}