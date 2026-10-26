using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;
using System.Linq;

namespace CSPS.Handler
{
    public class GetBattleDeck : GenericHandler<GetBattleDeckRequest, GetBattleDeckResponse>
    {
        public override async Task<AbstractResponse<GetBattleDeckResponse>> HandleRequest(AbstractRequest<GetBattleDeckRequest> request, AbstractDataProvider provider)
        {
            var result = new GetBattleDeckResponse();

            var targetUser = request.Data.Params.UserID == 0 ? request.Token.User_Id : request.Data.Params.UserID;
            var decks = await BattleManager.GetDefenseBattleDeck(targetUser, provider);
            result.DeckList = new();

            if (decks != null)
            {
                var placements = await BattleManager.GetBattlePlacements(targetUser, decks.DeckID, provider);
                result.DeckList = BattleDeckObj.FromInfo(placements);
            }

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}