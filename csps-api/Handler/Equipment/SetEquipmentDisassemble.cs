using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetEquipmentDisassemble : GenericHandler<SetEquipmentDisassembleRequest, SetEquipmentDisassembleResponse>
    {
        public override async Task<AbstractResponse<SetEquipmentDisassembleResponse>> HandleRequest(AbstractRequest<SetEquipmentDisassembleRequest> request, AbstractDataProvider provider)
        {
            var result = new SetEquipmentDisassembleResponse();

            var equipmentData = await EquipmentManager.GetEquipmentByUserID(request.Token.User_Id, provider);
            var rewardAmounts = new Dictionary<int, int>();

            var totalGold = 0;
            foreach (var equipment in request.Data.Params.EquipmentUidList)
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

                if (equipmentDetail.UseCharUID != 0)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Equipment with ID {equipment} is equipped and cannot be disassembled."
                    };
                }

                var disassembleType = CSVManager.Equipment[equipmentDetail.ID].disassemble;
                var gradeData = CSVManager.EquipmentGrades[(equipmentDetail.Grade, equipmentDetail.Level)];

                var substatCount = (await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipmentDetail.UID, provider)).Count;
                totalGold += gradeData.disassembleCost[substatCount];

                rewardAmounts.TryAdd(disassembleType, 0);
                rewardAmounts[disassembleType] += gradeData.disassembleValue[substatCount];

                await EquipmentManager.DeleteEquipment(equipment, provider);
            }

            await ItemManager.SubtractTotalGold(request.Token.User_Id, totalGold, provider);

            var equipmentList = await EquipmentManager.GetEquipmentByUserID(request.Token.User_Id, provider);
            foreach (var equipment in equipmentList)
            {
                equipment.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipment.UID, provider));
            }
            result.EquipmentList = equipmentList;

            var playerItems = await ItemManager.GetItemsByUserID(request.Token.User_Id, provider);
            result.RewardItem = new();
            foreach(var disassembleType in rewardAmounts.Keys)
            {
                var reward = await UserManager.GrantReward(request.Token.User_Id, new() { type = ItemConstants.GOODS_ITEM, output = disassembleType, value = rewardAmounts[disassembleType] }, provider);
                if (reward != null)
                {
                    var original = playerItems.FirstOrDefault(x => x.ItemId == disassembleType)?.Count ?? 0;
                    result.RewardItem.Add(new() { ItemId = disassembleType, Count = original + rewardAmounts[disassembleType] });
                }
            }

            await QuestManager.AddQuestProgressWithType(request.Token.User_Id, request.Data.Params.EquipmentUidList.Count, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_DISASSEMBLE_EQUIPMENT
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}