using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventSummon : GenericHandler<GetEventSummonRequest, GetEventSummonResponse>
    {
        public override async Task<AbstractResponse<GetEventSummonResponse>> HandleRequest(AbstractRequest<GetEventSummonRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventSummonResponse();

            // need to identify all CHARACTER_SUMMON sections with a matching data ID.
            // if everything is set up properly, there must be exactly 1.
            var sectionData = CSVManager.EventSections.Where(x => x.eventID == request.Data.Params.EventID && x.sectionType == EventSectionType.CHARACTER_SUMMON && x.sectionParameters[5] == request.Data.Params.DataID).ToList();
            if (sectionData.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"There is no event summon with ID {request.Data.Params.DataID}."
                };
            }
            if (sectionData.Count > 1)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Multiple event summons exist with ID {request.Data.Params.DataID} (this is a server configuration issue)."
                };
            }

            var pointID = sectionData[0].sectionParameters[2];
            var pointCost = sectionData[0].sectionParameters[3];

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

            // now need to fetch extra data to determine the slot to summon into.
            var maxSlots = sectionData[0].sectionParameters[1];
            var nextSummonData = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "summon_slot_next", provider);
            var nextSlot = int.Parse(nextSummonData?.DataValue ?? "0");

            if (nextSlot >= maxSlots)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You've reached the maximum number of summons for this event."
                };
            }

            var summonID = sectionData[0].sectionParameters[6];
            var summonData = CSVManager.Rewards.Where(x => x.id == summonID).ToList();
            if (summonData.Count == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_RESTART,
                    ErrorMessage = $"No summon data exists for summon with ID {summonID}."
                };
            }
            var selectedReward = CSPSUtil.GetRandomItem(summonData, x => x.weight);
            var characterID = selectedReward.output;

            await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, $"summon_slot_{nextSlot}", characterID, provider);
            await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, $"summon_slot_next", nextSlot + 1, provider);

            result.CharacterID = characterID;
            result.SummonSlot = nextSlot;

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}