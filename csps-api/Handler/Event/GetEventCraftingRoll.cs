using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventCraftingRoll : GenericHandler<GetEventCraftingRollRequest, GetEventCraftingRollResponse>
    {
        public override async Task<AbstractResponse<GetEventCraftingRollResponse>> HandleRequest(AbstractRequest<GetEventCraftingRollRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventCraftingRollResponse();

            // need to identify all CHARACTER_SKILLUP sections with a matching data ID.
            // if everything is set up properly, there must be exactly 1.
            var sectionData = CSVManager.EventSections.Where(x => x.eventID == request.Data.Params.EventID && x.sectionType == EventSectionType.CRAFT_GEAR && x.sectionParameters[0] == request.Data.Params.DataID).ToList();
            if (sectionData.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no event craft with ID {request.Data.Params.DataID}."
                };
            }
            if (sectionData.Count > 1)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Multiple event crafts exist with ID {request.Data.Params.DataID} (this is a server configuration issue)."
                };
            }

            var pointID = sectionData[0].sectionParameters[1];
            var initialCost = sectionData[0].sectionParameters[2];
            var rerollCost = sectionData[0].sectionParameters[3];
            var maxLocks = sectionData[0].sectionParameters[5];

            if (request.Data.Params.LockedStats.Count > maxLocks)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You can only lock up to {maxLocks} stats for this craft."
                };
            }

            var equipmentDetail = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_id", provider);
            var pointCost = equipmentDetail == null ? initialCost : rerollCost;

            var pointProgress = await EventManager.GetEventPointProgress(request.Token.User_Id, request.Data.Params.EventID, pointID, provider);
            if (pointProgress == null || pointProgress.PointCount < pointCost)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You have not earned enough points ({pointProgress?.PointCount} / {pointCost})."
                };
            }

            await EventManager.SubtractEventPoints(request.Token.User_Id, request.Data.Params.EventID, pointID, pointCost, provider);

            // we must populate a lot of data:
            // craft_gear_id, craft_gear_prefix, craft_gear_stat1, craft_gear_stat2, craft_gear_stat3, craft_gear_stat4
            // craft_gear_prefix needs to be removed also on each craft.
            await EventManager.DeleteEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_prefix", provider);

            if (equipmentDetail == null)
            {
                // only set the selected equipment ID on initial roll.
                var matchingEquip = CSVManager.Equipment.Values.First(x => x.slot == request.Data.Params.SlotID && x.set == request.Data.Params.SetID && x.grade == 6 && x.mainStat == request.Data.Params.MainStatID);
                await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_id", matchingEquip.id, provider);
                equipmentDetail = new() { DataKey = "craft_gear_id", DataValue = matchingEquip.id.ToString() };
            }

            var equipmentData = CSVManager.Equipment[int.Parse(equipmentDetail.DataValue)];
            var existingOptions = new List<int>();

            foreach (var stat in request.Data.Params.LockedStats)
            {
                var statDetail = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, $"craft_gear_stat{stat}", provider);
                if (statDetail == null)
                {
                    request.Data.Params.LockedStats.Remove(stat);
                    continue;
                }
                existingOptions.Add(int.Parse(statDetail.DataValue.Split(";")[0]));
            }

            if (CSPSUtil.RandomChoice(equipmentData.prefixRate))
            {
                var prefixOption = CSPSUtil.GetRandomItem(equipmentData.PropertyOptions, x => 1);
                var prefixValue = Random.Shared.Next(prefixOption.min, prefixOption.max + 1);
                await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_prefix", $"{prefixOption.target};{prefixValue}", provider);
                existingOptions.Add(prefixOption.target);
            }

            for(var index = 1; index < 5; index++)
            {
                if (request.Data.Params.LockedStats.Contains(index)) continue;
                var filteredOptions = equipmentData.PropertyOptions.Where(x => !existingOptions.Contains(x.target));
                var statOption = CSPSUtil.GetRandomItem(filteredOptions, x => 1);
                var statValue = Random.Shared.Next(statOption.min, statOption.max + 1);
                await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, $"craft_gear_stat{index}", $"{statOption.target};{statValue}", provider);
                existingOptions.Add(statOption.target);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}