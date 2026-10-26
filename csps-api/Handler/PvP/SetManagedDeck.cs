using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetManagedDeck : GenericHandler<SetManagedDeckRequest, SetManagedDeckResponse>
    {
        public override async Task<AbstractResponse<SetManagedDeckResponse>> HandleRequest(AbstractRequest<SetManagedDeckRequest> request, AbstractDataProvider provider)
        {
            var result = new SetManagedDeckResponse();

            await BattleManager.ResetChapterBattleDeck(request.Token.User_Id, request.Data.Params.ChapterID, provider);

            foreach(var deck in request.Data.Params.DeckList)
            {
                var deckID = await BattleManager.AddChapterBattleDeck(request.Token.User_Id, request.Data.Params.ChapterID, provider);
                foreach (var placement in deck)
                {
                    await BattleManager.AddDeckPlacement(request.Token.User_Id, new BattleDeckPlacementInfo()
                    {
                        DeckID = deckID,
                        CharacterID = placement.UID,
                        CharacterType = (EPvPCharacterType)placement.Type,
                        IsLeader = placement.IsLeader == 1,
                        xLocation = placement.XLocation,
                        yLocation = placement.YLocation
                    }, provider);
                }
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}