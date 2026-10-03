using CSPS.Data.DBO;
using CSPS.Data.Request;
using CSPS.Data.Response;
using CSPS.Manager;
using CSPS.Shared;

namespace CSPS.Handler
{
    public class SetLobbyChar : GenericHandler<SetLobbyCharRequest, SetLobbyCharResponse>
    {
        public override AbstractResponse<SetLobbyCharResponse> HandleRequest(AbstractRequest<SetLobbyCharRequest> request, AbstractDataProvider provider)
        {
            var result = new SetLobbyCharResponse();
            result.LobbyCharUidList = new();

            CharacterManager.RemoveLobbyCharacters(request.Token.User_Id, provider);

            var index = 1;
            var allCharacters = CharacterManager.GetCharacters(request.Token.User_Id, provider);
            foreach (var uid in request.Data.Params.CharUidList)
            {
                if (uid != 0)
                {
                    var targetCharacter = allCharacters.FirstOrDefault(x => x.UID == uid);
                    if (targetCharacter == null)
                    {
                        return new()
                        {
                            ErrorCode = ResultConstants.RESULT_ERROR,
                            ErrorMessage = $"Character with ID {uid} is not owned by current player."
                        };
                    }

                    CharacterManager.SetLobbyCharNum(request.Token.User_Id, uid, index, provider);
                    result.LobbyCharUidList.Add(uid);
                }
                else
                {
                    result.LobbyCharUidList.Add(0);
                }
                index++;
            }

            // grant quest progress
            var questUpdate = QuestManager.SetQuestProgressWithType(
                request.Token.User_Id, 1, provider,
                conditionMode: QuestConstants.QUEST_CONDITION_PLACE_GUARDIANS_IN_LOBBY, conditionType: request.Data.Params.CharUidList.Count
            );

            return new()
            {
                ErrorCode = (int) ESERVER_ERROR_CUSTOM_MESSAGE.RESULT_OK,
                Result = result,
                QuestAchievementUpdateList = questUpdate
            };
        }
    }
}