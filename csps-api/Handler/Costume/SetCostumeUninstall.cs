using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCostumeUninstall : GenericHandler<SetCostumeUninstallRequest, SetCostumeUninstallResponse>
    {
        public override async Task<AbstractResponse<SetCostumeUninstallResponse>> HandleRequest(AbstractRequest<SetCostumeUninstallRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCostumeUninstallResponse();

            var costumeData = await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider);
            if (costumeData == null || costumeData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Costume with ID {request.Data.Params.CostumeUid} is not owned by current player."
                };
            }

            if (EquipmentManager.GetCostumeAssignmentInfo(request.Data.Params.CostumeUid, provider) == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to unassign costume which is not in use."
                };
            }

            var goldCost = CSVManager.Costumes[costumeData.ID].unequipCost;
            if (await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider) < goldCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Not enough gold to unequip costume."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, goldCost, provider);

            await EquipmentManager.UninstallCharacterCostume(request.Data.Params.CostumeUid, provider);
            result.CostumeObj = CharacterCostumeObj.FromCostumeInfo(await EquipmentManager.GetCostumeByID(request.Data.Params.CostumeUid, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}