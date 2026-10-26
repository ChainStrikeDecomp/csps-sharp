using CSPS.Data.CSV;
using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class NexusBuffLevelUp : GenericHandler<NexusBuffLevelUpRequest, NexusBuffLevelUpResponse>
    {
        public override async Task<AbstractResponse<NexusBuffLevelUpResponse>> HandleRequest(AbstractRequest<NexusBuffLevelUpRequest> request, AbstractDataProvider provider)
        {
            var result = new NexusBuffLevelUpResponse();

            var nexus = await NexusManager.GetNexusInfoByUserID(request.Token.User_Id, provider);
            if (nexus.UID != request.Data.Params.NexusUID)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Nexus is not owned by this user."
                };
            }

            var buff = await NexusManager.GetBuffInfo(nexus.UID, request.Data.Params.BuffID, provider);
            if (buff == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Requested buff type is not created."
                };
            }

            var buffUpgrade = CSVManager.ObjectBuffs.FirstOrDefault(x => x.id == request.Data.Params.BuffID && x.level == buff.Level);
            if (buffUpgrade == null)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Requested buff type is not created."
                };
            }

            if (buff.Level == buffUpgrade.maxLevel)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"Buff has already reached the max level ({buffUpgrade.maxLevel})."
                };
            }

            // claim honor points
            var pointsOwned = await ItemManager.GetGoodsCountByType(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, provider);
            if (pointsOwned < buffUpgrade.price)
            {
                return new()
                {
                    ErrorCode = ResultConstants.RESULT_ERROR,
                    ErrorMessage = $"You do not own enough gold to level up this buff ({pointsOwned} / {buffUpgrade.price})."
                };
            }
            await ItemManager.UpdateGoods(request.Token.User_Id, ItemConstants.GOODS_HONOR_POINT, -(buffUpgrade.price), provider);

            // update buff
            await NexusManager.UpdateNexusBuff(nexus.UID, request.Data.Params.BuffID, provider);

            // re-fetch buffs
            result.Nexus = new CombinedNexusInfo(nexus, await NexusManager.GetNexusBuffsByNexusUID(nexus.UID, provider));

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}