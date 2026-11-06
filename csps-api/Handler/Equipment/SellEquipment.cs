using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SellEquipment : GenericHandler<SellEquipmentRequest, SellEquipmentResponse>
    {
        public override async Task<AbstractResponse<SellEquipmentResponse>> HandleRequest(AbstractRequest<SellEquipmentRequest> request, AbstractDataProvider provider)
        {
            var result = new SellEquipmentResponse();

            var equipmentData = await EquipmentManager.GetEquipmentByUserID(request.Token.User_Id, provider);

            var totalGold = 0;
            foreach(var equipment in request.Data.Params.EquipmentUidList)
            {
                // check ownership
                var equipmentDetail = equipmentData.FirstOrDefault(x => x.UID == equipment);
                if (equipmentDetail == null || equipmentDetail.OwnerID != request.Token.User_Id)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Equipment with ID {equipment} is not owned by current player."
                    };
                }

                equipmentDetail.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipmentDetail.UID, provider));

                if (equipmentDetail.Locked != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Equipment with ID {equipment} is locked."
                    };
                }

                var equipmentSet = CSVManager.Equipment[equipmentDetail.ID].set;

                float basePrice = CSVManager.EquipmentGrades[(equipmentDetail.Grade, equipmentDetail.Level)].sellValue;
                float substatBonus = CSVManager.EquipmentOptionRates.First(x => x.id == 300000 && x.count == equipmentDetail.SubOptTypeList.Count).sellValue / 100.0f;
                float setBonus = CSVManager.EquipmentSets.Values.First(x => x.set == equipmentSet).sellValues[equipmentDetail.SubOptTypeList.Count] / 100.0f;

                float prefixBonus = equipmentDetail.PrefixOptType != 0 ? 0.15f : 0;

                totalGold += (int)Math.Floor(((1.0f + prefixBonus + setBonus + substatBonus) * basePrice / 10.0f) * 10.0f);

                if (equipmentDetail.UseCharUID != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Equipment with ID {equipment} is equipped and cannot be sold."
                    };
                }

                await EquipmentManager.DeleteEquipment(equipment, provider);
            }

            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_GOLD, totalGold, provider);

            var equipmentList = await EquipmentManager.GetEquipmentByUserID(request.Token.User_Id, provider);
            foreach (var equipment in equipmentList)
            {
                equipment.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }
            result.EquipmentList = equipmentList;

            // quest update
            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, request.Data.Params.EquipmentUidList.Count, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_SELL_EQUIPMENT, includeEmptyType: true
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}