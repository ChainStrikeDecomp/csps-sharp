using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class NexusStatLevelUp : GenericHandler<NexusStatLevelUpRequest, NexusStatLevelUpResponse>
    {
        public override async Task<AbstractResponse<NexusStatLevelUpResponse>> HandleRequest(AbstractRequest<NexusStatLevelUpRequest> request, AbstractDataProvider provider)
        {
            var result = new NexusStatLevelUpResponse();

            var nexus = await NexusManager.GetNexusInfoByUserID(request.Token.User_Id, provider);
            if (nexus.UID != request.Data.Params.NexusUID)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Nexus is not owned by this user."
                };
            }

            var targetStatLevel = nexus.GetStatLevel(request.Data.Params.StatType);

            var statUpgrade = CSVManager.NexusLevels.FirstOrDefault(x => x.nexusID == nexus.ID && x.currentLevel == targetStatLevel && x.statType == request.Data.Params.StatType);
            if (statUpgrade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Requested stat upgrade is not valid."
                };
            }

            if (targetStatLevel == statUpgrade.maxLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Stat has already reached the max level for this evolution ({statUpgrade.maxLevel})."
                };
            }

            // claim honor points
            var pointsOwned = await ItemManager.GetGoodsCountByType(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, provider);
            if (pointsOwned < statUpgrade.levelPrice)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this stat ({pointsOwned} / {statUpgrade.levelPrice})."
                };
            }
            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, -(statUpgrade.levelPrice), provider);

            // update buff
            await NexusManager.UpdateStatLevel(nexus.UID, request.Data.Params.StatType, provider);

            // re-fetch nexus after leveling
            nexus = await NexusManager.GetNexusInfoByUserID(request.Token.User_Id, provider);
            result.Nexus = new CombinedNexusInfo(nexus, await NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}