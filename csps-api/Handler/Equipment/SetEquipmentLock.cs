using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentLock : GenericHandler<SetEquipmentLockRequest, SetEquipmentLockResponse>
    {
        public override async Task<AbstractResponse<SetEquipmentLockResponse>> HandleRequest(AbstractRequest<SetEquipmentLockRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentLockResponse();

            var equipmentDetail = await EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            if (equipmentDetail.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {equipmentDetail.UID} is not owned by current player."
                };
            }

            var locked = 1 - equipmentDetail.Locked;
            await EquipmentManager.LockEquipment(request.Data.Params.EquipmentUid, locked, provider);

            var equipmentData = await EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            equipmentData.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(request.Data.Params.EquipmentUid, provider));
            result.Equipment = equipmentData;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}