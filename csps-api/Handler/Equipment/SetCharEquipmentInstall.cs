using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetCharEquipmentInstall : GenericHandler<SetCharEquipmentInstallRequest, SetCharEquipmentInstallResponse>
    {
        public override async Task<AbstractResponse<SetCharEquipmentInstallResponse>> HandleRequest(AbstractRequest<SetCharEquipmentInstallRequest> request, AbstractDataProvider provider)
        {
            var result = new SetCharEquipmentInstallResponse();

            var characterData = await CharacterManager.GetCharacterByID(request.Data.Params.CharUid, provider);
            if (characterData == null || characterData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Character with ID {request.Data.Params.CharUid} is not owned by current player."
                };
            }

            var equipmentData = await EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            if (equipmentData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.EquipmentUid} is not owned by current player."
                };
            }

            // determine slot for equipment. most equips have slot (type) - 1 as the target slots.
            // relics have Type == 1 and slot is determined by the input data.
            var targetSlot = equipmentData.Type - 1;
            if (targetSlot == 0)
            {
                targetSlot = request.Data.Params.RelicLocation - 1;
            }

            if (targetSlot < 1 || targetSlot > 8)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to assign equipment to an invalid slot {targetSlot}."
                };
            }

            // check for existing equipment; must be removed first.
            if (await EquipmentManager.GetEquipmentInSlot(request.Data.Params.CharUid, targetSlot, provider) != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to assign equipment to a slot {targetSlot} which is already in use."
                };
            }

            if (await EquipmentManager.GetEquipmentAssignmentInfo(request.Data.Params.EquipmentUid, provider) != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Tried to assign equipment which is in use by another character."
                };
            }

            await EquipmentManager.InstallCharacterEquipment(request.Data.Params.CharUid, request.Data.Params.EquipmentUid, targetSlot, provider);

            result.CharEquipment = await CharacterEquipmentObj.FromEquipmentList(request.Data.Params.CharUid, provider);

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_EQUIP_EQUIPMENT
            );

            var equipmentSet = CSVManager.Equipment[equipmentData.ID].set;
            var equipmentCount = (await EquipmentManager.GetEquipmentByCharacterID(request.Data.Params.CharUid, provider)).Where(x => CSVManager.Equipment[x.ID].set == equipmentSet).Count();
            if (CSVManager.EquipmentSets.ContainsKey((equipmentSet, equipmentCount)))
            {
                await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_EQUIPMENT_SET_EFFECT, conditionType: equipmentSet
                );
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}