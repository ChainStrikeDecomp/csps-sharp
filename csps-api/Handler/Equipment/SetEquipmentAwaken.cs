using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentAwaken : GenericHandler<SetEquipmentAwakenRequest, SetEquipmentAwakenResponse>
    {
        public override async Task<AbstractResponse<SetEquipmentAwakenResponse>> HandleRequest(AbstractRequest<SetEquipmentAwakenRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentAwakenResponse();

            var equipmentData = await EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            var equipmentDetail = CSVManager.Equipment[equipmentData.ID];
            if (equipmentData.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.EquipmentUid} is not owned by current player."
                };
            }

            var equipmentGradeData = CSVManager.EquipmentGrades[(equipmentData.Grade, equipmentData.Level)];
            if (equipmentGradeData.enchantLevel != equipmentGradeData.maxLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.EquipmentUid} is not at maximum enchant level."
                };
            }

            var ownedGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (ownedGold < equipmentGradeData.awakenCost.materialValue)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to awaken this equipment ({ownedGold} / {equipmentGradeData.awakenCost.materialValue})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, equipmentGradeData.awakenCost.materialValue, provider);

            // check if upgrade is successful.
            var upgradeChance = equipmentGradeData.upgradeChance + equipmentData.EnchantCorrection;
            if (Random.Shared.Next(10000) < upgradeChance)
            {
                var targetLevel = equipmentData.Level + 1;
                var mainStatBoost = equipmentDetail.AwakenOptions.FirstOrDefault(x => x.target == equipmentData.MainOptType);
                await EquipmentManager.SetEquipmentLevel(request.Data.Params.EquipmentUid, targetLevel, mainStatBoost.max, provider);
            }
            else
            {
                await EquipmentManager.AddUpgradeBoostChance(request.Data.Params.EquipmentUid, equipmentGradeData.upgradeBoost, provider);
            }

            equipmentData = await EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            equipmentData.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(request.Data.Params.EquipmentUid, provider));
            result.Equipment = equipmentData;

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_ACQUIRE_ULTIMATE_EQUIPMENT
            );

            if (result.Equipment.Level == 16)
            {
                await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.EquipAwaken, result.Equipment);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}