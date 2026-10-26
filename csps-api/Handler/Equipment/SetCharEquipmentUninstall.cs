using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Security.Cryptography;

namespace CSPS.Handler
{
    public class SetCharEquipmentUninstall : GenericHandler<SetCharEquipmentUninstallRequest, SetCharEquipmentUninstallResponse>
    {
        public override async Task<AbstractResponse<SetCharEquipmentUninstallResponse>> HandleRequest(AbstractRequest<SetCharEquipmentUninstallRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharEquipmentUninstallResponse();

            var characterData = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
            if (characterData == null || characterData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character with ID {request.Data.Params.CharUid} is not owned by current player."
                };
            }

            var equipmentDetail = await EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            var equipmentGradeData = CSVManager.EquipmentGrades[(equipmentDetail.Grade, equipmentDetail.Level)];

            var ownedGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (ownedGold < equipmentGradeData.uninstallCost[0])
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to power-up this character ({ownedGold} / {equipmentGradeData.uninstallCost[0]})."
                };
            }

            await ItemManager.SubtractTotalGold(request.Token.User_Id, equipmentGradeData.uninstallCost[0], provider);

            await EquipmentManager.UninstallCharacterEquipment(request.Data.Params.CharUid, request.Data.Params.EquipmentUid, provider);

            result.CharEquipment = await CharacterEquipmentObj.FromEquipmentList(request.Data.Params.CharUid, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}