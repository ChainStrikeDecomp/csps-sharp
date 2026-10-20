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
        public override AbstractResponse<GetBattleDeckResponse> HandleRequest(AbstractRequest<GetBattleDeckRequest> request, AbstractDataProvider provider)
        {
            var targetUser = request.Data.Params.UserID == 0 ? request.Token.User_Id : request.Data.Params.UserID;
            var decks = BattleManager.GetBattleDecks(targetUser, provider);
            var placements = BattleManager.GetBattlePlacements(targetUser, provider);

            return new()
            {
                ErrorCode = (int)ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = new()
                {
                    DeckList = BattleDeckObj.FromInfo(decks, placements)
                }
            };
        }
    }
}