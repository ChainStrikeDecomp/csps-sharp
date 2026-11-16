using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventCraftingClaim : GenericHandler<GetEventCraftingClaimRequest, GetEventCraftingClaimResponse>
    {
        public override async Task<AbstractResponse<GetEventCraftingClaimResponse>> HandleRequest(AbstractRequest<GetEventCraftingClaimRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventCraftingClaimResponse();

            // need to identify all CHARACTER_SUMMON sections with a matching data ID.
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
            var pointCost = sectionData[0].sectionParameters[4];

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

            if(await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_claimed", provider) != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You already claimed this equipment!"
                };
            }

            // parameters
            var craftID = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_id", provider);
            var craftPrefix = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_prefix", provider);
            var craftStat1 = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_stat1", provider);
            var craftStat2 = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_stat2", provider);
            var craftStat3 = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_stat3", provider);
            var craftStat4 = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_stat4", provider);

            if (craftID == null || craftStat1 == null || craftStat2 == null || craftStat3 == null || craftStat4 == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Server-side data is missing for equipment crafting."
                };
            }

            // create the equipment
            var equipmentTemplate = new EquipmentInfo()
            {
                ID = int.Parse(craftID.DataValue),
                PrefixOptType = craftPrefix != null ? GetStatType(craftPrefix) : 0,
                PrefixOptValue = craftPrefix != null ? GetStatValue(craftPrefix) : 0,
                SubOptTypeList = new()
                {
                    GetStatType(craftStat1), GetStatType(craftStat2), GetStatType(craftStat3), GetStatType(craftStat4)
                },
                SubOptValueList = new()
                {
                    GetStatValue(craftStat1), GetStatValue(craftStat2), GetStatValue(craftStat3), GetStatValue(craftStat4)
                }
            };
            var equipmentID = await EquipmentManager.CreateEquipment(request.Token.User_Id, equipmentTemplate, provider);
            var equipmentData = await EquipmentManager.GetEquipmentByID(equipmentID, provider);
            equipmentData.SetSubProperties(await EquipmentManager.GetEquipmentSubPropertiesByEquipmentUID(equipmentData.UID, provider));
            result.Equipment = equipmentData.ConvertToObj();

            await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "craft_gear_claimed", 1, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }

        private int GetStatType(EventExtraDataInfo data)
        {
            return int.Parse(data.DataValue.Split(";")[0]);
        }

        private int GetStatValue(EventExtraDataInfo data)
        {
            return int.Parse(data.DataValue.Split(";")[1]);
        }
    }
}