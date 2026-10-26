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

                if (equipmentDetail.Locked != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Equipment with ID {equipment} is locked."
                    };
                }

                float gold = CSVManager.EquipmentGrades[(equipmentDetail.Grade, equipmentDetail.Level)].sellValue;
                // there are more rules than this for gold received, needs some review.
                if (equipmentDetail.PrefixOptType != 0)
                {
                    gold *= 1.15f;
                }

                totalGold += (int)Math.Floor(gold);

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

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}