using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class NexusEvolution : GenericHandler<NexusEvolutionRequest, NexusEvolutionResponse>
    {
        public override async Task<AbstractResponse<NexusEvolutionResponse>> HandleRequest(AbstractRequest<NexusEvolutionRequest> request, AbstractDataProvider provider)
        {
            var result = new NexusEvolutionResponse();

            var nexus = await NexusManager.GetNexusInfoByUserID(request.Token.User_Id, provider);
            if (nexus.UID != request.Data.Params.NexusUID)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Nexus is not owned by this user."
                };
            }

            var statUpgrade = CSVManager.NexusLevels.FirstOrDefault(x => x.nexusID == nexus.ID);
            if (statUpgrade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Requested stat upgrade is not valid."
                };
            }

            foreach(var statType in GameConstants.NEXUS_STAT_TYPES)
            {
                var targetStatLevel = nexus.GetStatLevel(statType);
                if (targetStatLevel != statUpgrade.maxLevel)
                {
                    return new()
                    {
                        ErrorCode = ResultConstants.RESULT_ERROR,
                        ErrorMessage = $"Stat {statType} is not yet at the max level for this evolution ({statUpgrade.maxLevel})."
                    };
                }
            }

            // get the upgrade table
            var targetUpgrade = CSVManager.Characters[nexus.ID].upgradeId;
            if (targetUpgrade == 0)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Nexus has already reached the maximum evolution."
                };
            }

            // claim honor points
            var pointsOwned = await ItemManager.GetGoodsCountByType(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, provider);
            if (pointsOwned < statUpgrade.evolvePrice)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this stat ({pointsOwned} / {statUpgrade.evolvePrice})."
                };
            }
            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, -(statUpgrade.evolvePrice), provider);

            // update buff
            await NexusManager.EvolveNexus(nexus.UID, targetUpgrade, provider);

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