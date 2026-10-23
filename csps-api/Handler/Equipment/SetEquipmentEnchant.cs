using CSPS.Chat;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentEnchant : GenericHandler<SetEquipmentEnchantRequest, SetEquipmentEnchantResponse>
    {
        public override AbstractResponse<SetEquipmentEnchantResponse> HandleRequest(AbstractRequest<SetEquipmentEnchantRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentEnchantResponse();

            var equipmentData = EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            var equipmentProperties = EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(request.Data.Params.EquipmentUid, provider);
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
            if (equipmentGradeData.enchantLevel >= equipmentGradeData.maxLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.EquipmentUid} is already at maximum enchant level."
                };
            }

            var ownedGold = ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (ownedGold < equipmentGradeData.enchantCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to power-up this equipment ({ownedGold} / {equipmentGradeData.enchantCost})."
                };
            }
            ItemManager.SubtractTotalGold(request.Token.User_Id, equipmentGradeData.enchantCost, provider);

            // check if upgrade is successful.
            var upgradeChance = equipmentGradeData.upgradeChance + equipmentData.EnchantCorrection;
            if (Random.Shared.Next(10000) < upgradeChance)
            {
                var targetLevel = equipmentData.Level + 1;
                var mainStatBoost = equipmentDetail.EnchantOptions.FirstOrDefault(x => x.target == equipmentData.MainOptType);
                EquipmentManager.SetEquipmentLevel(request.Data.Params.EquipmentUid, targetLevel, mainStatBoost.max, provider);

                // either boost an existing stat or add a new one.
                if (new int[] { 3, 6, 9, 12 }.Contains(targetLevel))
                {
                    var targetSlot = (targetLevel / 3) - 1;
                    if (equipmentProperties.Any(x => x.Slot == targetSlot))
                    {
                        EquipmentManager.BoostEquipmentSubProperty(request.Data.Params.EquipmentUid, Random.Shared.Next(0, targetSlot), equipmentDetail.PropertyOptions, provider);
                    }
                    else
                    {
                        EquipmentManager.CreateEquipmentSubProperty(request.Data.Params.EquipmentUid, targetSlot, equipmentDetail.PropertyOptions, provider);
                    }
                }
                else if (targetLevel == 15)
                {
                    EquipmentManager.BoostEquipmentSubProperty(request.Data.Params.EquipmentUid, Random.Shared.Next(0, 4), equipmentDetail.PropertyOptions, provider);
                }

                QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_ENCHANT_EQUIPMENT
                );

                QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_ENCHANT_EQUIPMENT_TARGET, conditionType: targetLevel
                );
            }
            else
            {
                EquipmentManager.AddUpgradeBoostChance(request.Data.Params.EquipmentUid, equipmentGradeData.upgradeBoost, provider);
                QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                    conditionMode: QuestConstants.QUEST_CONDITION_FAIL_ENCHANT_EQUIPMENT
                );
            }

            equipmentData = EquipmentManager.GetEquipmentByID(request.Data.Params.EquipmentUid, provider);
            equipmentData.SetSubProperties(EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(request.Data.Params.EquipmentUid, provider));
            result.Equipment = equipmentData;

            if (result.Equipment.Level == 15)
            {
                CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.EquipEnchant, result.Equipment);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}