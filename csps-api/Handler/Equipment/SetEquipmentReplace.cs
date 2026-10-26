using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentReplace : GenericHandler<SetEquipmentReplaceRequest, SetEquipmentReplaceResponse>
    {
        public override async Task<AbstractResponse<SetEquipmentReplaceResponse>> HandleRequest(AbstractRequest<SetEquipmentReplaceRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentReplaceResponse();

            var characterData = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
            if (characterData == null || characterData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character with ID {request.Data.Params.CharUid} is not owned by current player."
                };
            }

            var equipmentData = await EquipmentManager.GetEquipmentByID(request.Data.Params.ReplaceEquipmentUid, provider);
            if (equipmentData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.ReplaceEquipmentUid} is not owned by current player."
                };
            }

            var characterEquipment = (await CharacterManager.GetCharacterEquipment(request.Data.Params.CharUid, provider)).FirstOrDefault(x => x.EquipmentId == request.Data.Params.InstalledEquipmentUid);
            if (characterEquipment == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.InstalledEquipmentUid} is not installed on the target character."
                };
            }

            var targetSlot = characterEquipment.Slot;
            if (targetSlot < 1 || targetSlot > 8)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to assign equipment to an invalid slot {targetSlot}."
                };
            }

            var equipmentDetail = await EquipmentManager.GetEquipmentByID(request.Data.Params.InstalledEquipmentUid, provider);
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

            await EquipmentManager.InstallCharacterEquipment(request.Data.Params.CharUid, request.Data.Params.ReplaceEquipmentUid, targetSlot, provider);

            result.CharEquipment = await CharacterEquipmentObj.FromEquipmentList(request.Data.Params.CharUid, provider);

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_EQUIP_EQUIPMENT
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}