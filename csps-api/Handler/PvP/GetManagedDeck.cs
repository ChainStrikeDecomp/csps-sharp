using CSPS.Data.DBO;
using CSPS.Data.Game;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class GetManagedDeck : GenericHandler<GetManagedDeckRequest, GetManagedDeckResponse>
    {
        public override async Task<AbstractResponse<GetManagedDeckResponse>> HandleRequest(AbstractRequest<GetManagedDeckRequest> request, AbstractDataProvider provider)
        {
            var result = new GetManagedDeckResponse();

            var decks = await BattleManager.GetChapterBattleDeck(request.Token.User_Id, request.Data.Params.ChapterID, provider);
            result.DeckList = new();

            foreach(var deck in decks)
            {
                var placements = await BattleManager.GetBattlePlacements(request.Token.User_Id, deck.DeckID, provider);
                result.DeckList.Add(BattleDeckObj.FromInfo(placements));
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}