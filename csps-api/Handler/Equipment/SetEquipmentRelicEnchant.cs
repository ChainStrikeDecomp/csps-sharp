using CSPS.Chat;
using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentRelicEnchant : GenericHandler<SetEquipmentRelicEnchantRequest, SetEquipmentRelicEnchantResponse>
    {
        public override async Task<AbstractResponse<SetEquipmentRelicEnchantResponse>> HandleRequest(AbstractRequest<SetEquipmentRelicEnchantRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentRelicEnchantResponse();

            var relicDetail = await EquipmentManager.GetEquipmentByID(request.Data.Params.RelicUid, provider);
            var relicProperties = await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(request.Data.Params.RelicUid, provider);
            if (relicDetail.OwnerID != request.Token.User_Id)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.RelicUid} is not owned by current player."
                };
            }

            if (relicDetail.Level >= 3)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Equipment with ID {request.Data.Params.RelicUid} is already at max upgrade level."
                };
            }

            var relicData = CSVManager.Relics[(relicDetail.ID, relicDetail.Level)];
            var equipmentData = CSVManager.Equipment[relicDetail.ID];
            var equipmentGradeData = CSVManager.EquipmentGrades[(relicDetail.Grade, relicDetail.Level)];

            // claim input items
            var items = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);

            if (relicData.coreMaterial.materialType != 0)
            {
                var ownedCount = items.Find(x => x.ItemId == relicData.coreMaterial.materialType);
                var materialCost = relicData.coreMaterial.materialValue;
                if (ownedCount == null || ownedCount.Count < materialCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to craft this item ({(ownedCount != null ? ownedCount.Count : 0)} / {materialCost})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, relicData.coreMaterial.materialType, -materialCost, provider);
            }

            if (relicData.additionalMaterial.materialType != 0)
            {
                var ownedCount = items.Find(x => x.ItemId == relicData.additionalMaterial.materialType);
                var materialCost = relicData.additionalMaterial.materialValue;
                if (ownedCount == null || ownedCount.Count < materialCost)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"You do not own enough items to craft this item ({(ownedCount != null ? ownedCount.Count : 0)} / {materialCost})."
                    };
                }
                await ItemManager.UpdateItem(request.Token.User_Id, relicData.additionalMaterial.materialType, -materialCost, provider);
            }

            var ownedGold = await ItemManager.GetTotalGoldCount(request.Token.User_Id, provider);
            if (ownedGold < equipmentGradeData.enchantCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to power-up this relic ({ownedGold} / {equipmentGradeData.enchantCost})."
                };
            }
            await ItemManager.SubtractTotalGold(request.Token.User_Id, equipmentGradeData.enchantCost, provider);

            // add or powerup substat
            if (relicProperties.Count > (relicDetail.Level + 1))
            {
                await EquipmentManager.BoostEquipmentSubProperty(request.Data.Params.RelicUid, Random.Shared.Next(0, relicDetail.Level + 2), equipmentData.PropertyOptions, provider);
            }
            else
            {
                await EquipmentManager.CreateEquipmentSubProperty(request.Data.Params.RelicUid, relicDetail.Level + 2, equipmentData.PropertyOptions, provider);
            }

            await EquipmentManager.SetEquipmentLevel(request.Data.Params.RelicUid, relicDetail.Level + 1, 0, provider);

            relicDetail = await EquipmentManager.GetEquipmentByID(request.Data.Params.RelicUid, provider);
            relicDetail.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(request.Data.Params.RelicUid, provider));
            result.EquipmentObj = relicDetail;

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_TRANSCEND_RELIC
            );

            if (result.EquipmentObj.Level == 3)
                await CSPSUtil.MakeAcquire(request.Token.User_Id, CHAT_ACQUIRE_TYPE.RelicTranscend, result.EquipmentObj);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}