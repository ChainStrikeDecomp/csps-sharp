using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetEventSummonClaim : GenericHandler<GetEventSummonClaimRequest, GetEventSummonClaimResponse>
    {
        public override async Task<AbstractResponse<GetEventSummonClaimResponse>> HandleRequest(AbstractRequest<GetEventSummonClaimRequest> request, AbstractDataProvider provider)
        {
            var result = new GetEventSummonClaimResponse();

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

            // check if the input slot is valid.
            var targetSummonData = await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, $"summon_slot_{request.Data.Params.Slot}", provider);
            if (targetSummonData == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "There is no character summoned in the selected slot."
                };
            }

            if (await EventManager.GetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "summon_claimed_id", provider) != null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = "A character has already been claimed for this event."
                };
            }

            // summon the character
            var addedCharacter = await CharacterManager.CreateCharacter(request.Token.User_Id, int.Parse(targetSummonData.DataValue), provider);
            result.Character = RequestExtension.CharacterObjFromCharacterInfo(await CharacterManager.GetCharacterByID(addedCharacter, provider));

            var collection = await CharacterManager.GetCollectionInfo(request.Token.User_Id, provider);
            var collectionRange = new Dictionary<int, List<int>>();
            foreach (var coll in collection)
            {
                var characterDetail = CSVManager.Characters[coll.ID];
                collectionRange.TryAdd(characterDetail.groupId, new());
                if (!collectionRange[characterDetail.groupId].Contains(characterDetail.baseCharacterId))
                    collectionRange[characterDetail.groupId].Add(characterDetail.baseCharacterId);
            }

            result.CharCollectionRangeList = new();
            foreach (var group in collectionRange)
            {
                result.CharCollectionRangeList.Add(new()
                {
                    CharGroupId = group.Key,
                    CollectionRange = group.Value,
                    UserId = request.Token.User_Id
                });
            }

            await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "summon_claimed_id", result.Character.UID, provider);
            await EventManager.SetEventExtraData(request.Token.User_Id, request.Data.Params.EventID, request.Data.Params.DataID, "summon_claimed_slot", request.Data.Params.Slot, provider);

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}