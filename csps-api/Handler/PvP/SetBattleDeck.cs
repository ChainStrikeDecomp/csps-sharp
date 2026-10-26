using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetBattleDeck : GenericHandler<SetBattleDeckRequest, SetBattleDeckResponse>
    {
        public override async Task<AbstractResponse<SetBattleDeckResponse>> HandleRequest(AbstractRequest<SetBattleDeckRequest> request, AbstractDataProvider provider)
        {
            var result = new SetBattleDeckResponse();

            // this is specifically for PvP DEFENSE.
            await BattleManager.ResetDefenseBattleDeck(request.Token.User_Id, provider);

            foreach(var placement in request.Data.Params.DeckList)
            {
                await BattleManager.AddDefensePlacement(request.Token.User_Id, new BattleDeckPlacementInfo()
                {
                    CharacterID = placement.UID,
                    CharacterType = (EPvPCharacterType)placement.Type,
                    IsLeader = placement.IsLeader == 1,
                    xLocation = placement.XLocation,
                    yLocation = placement.YLocation
                }, provider);
            }

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result
            };
        }
    }
}